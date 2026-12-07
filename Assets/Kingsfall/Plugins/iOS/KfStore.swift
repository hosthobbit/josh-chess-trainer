// Josh's Chess Trainer on iPhone: the one-off "Full Game" unlock with StoreKit 2 (checked on the phone).
//
// Threading: all StoreKit work runs on the main actor. Unity polls state/price/message every frame through the
// @_cdecl getters, which read a copy (KfSnapshot) under a lock, so a string is never read while it is being written.
import Foundation
import StoreKit

private let productId = "uk.co.wslweb.joshschess.fullgame"

/// What Unity reads. 0 checking, 1 locked (known), 2 unlocked, 3 buying or waiting for Ask to Buy.
private struct KfSnapshot { var state: Int32 = 0; var price = ""; var message = "" }
private let snapLock = NSLock()
nonisolated(unsafe) private var snap = KfSnapshot()   // only touched while holding snapLock
private func readSnap() -> KfSnapshot { snapLock.lock(); defer { snapLock.unlock() }; return snap }
private func writeSnap(_ change: (inout KfSnapshot) -> Void) { snapLock.lock(); change(&snap); snapLock.unlock() }

private let msgNotAnswering = "The App Store isn't answering. Check the internet and try again."
private let msgUnavailable = "The unlock isn't available right now. Please try later."

@available(iOS 15.0, *)
@MainActor
private final class KfStore {
  static let shared = KfStore()
  private var product: Product?
  private var listener: Task<Void, Never>?
  private var waitingForApproval = false   // Ask to Buy: stay busy until the parent decides (arrives via Transaction.updates)

  private var state: Int32 = 0 { didSet { let v = state; writeSnap { $0.state = v } } }
  private var price = "" { didSet { let v = price; writeSnap { $0.price = v } } }
  private var message = "" { didSet { let v = message; writeSnap { $0.message = v } } }

  func start() {
    if listener != nil { return }
    listener = Task {
      for await r in Transaction.updates {
        // finish only our own product; anything else is not ours to close
        if case .verified(let t) = r, t.productID == productId { await t.finish() }
        await self.refresh()
      }
    }
    Task { await self.load(); await self.refresh() }
  }

  func load() async {
    do {
      product = try await Product.products(for: [productId]).first
      price = product?.displayPrice ?? ""
      if product == nil { message = msgUnavailable }
      else if message == msgNotAnswering || message == msgUnavailable { message = "" }
    } catch {
      message = msgNotAnswering
    }
  }

  /// Works out locked/unlocked. Never leaves the state at 0 ("checking") once it has run, even if StoreKit fails.
  func refresh() async {
    var owned = false
    var failed = false
    do {
      for try await r in Transaction.currentEntitlements {
        if case .verified(let t) = r, t.productID == productId, t.revocationDate == nil { owned = true }
      }
    } catch {
      failed = true
    }
    if owned {
      waitingForApproval = false
      state = 2
    } else if state != 3 {
      state = 1
      if failed && message.isEmpty { message = "Couldn't check the unlock. Tap Restore purchase to try again." }
    }
  }

  func buy() {
    if waitingForApproval || state == 3 { return }
    Task {
      if product == nil { await load() }
      guard let p = product else { message = msgUnavailable; return }
      state = 3; message = ""
      do {
        switch try await p.purchase() {
        case .success(let v):
          if case .verified(let t) = v { await t.finish(); state = 2; message = "Unlocked. Enjoy every level!" }
          else { state = 1; message = "The purchase couldn't be checked." }
        case .pending:
          waitingForApproval = true   // stays 3 (busy); Transaction.updates will bring the answer
          message = "Waiting for a grown-up to approve (Ask to Buy)."
        case .userCancelled:
          state = 1
        @unknown default:
          state = 1
        }
      } catch {
        state = 1; message = "That didn't go through. Nothing was charged."
      }
    }
  }

  func restore() {
    Task {
      message = ""
      if product == nil { await load() }   // also the retry when the price never arrived (the Unlock button waits for it)
      do { try await AppStore.sync() } catch { message = "Couldn't reach the App Store." }
      await refresh()
      if state != 2 {
        // a restore is also the way out of a stuck Ask to Buy wait
        if waitingForApproval { waitingForApproval = false; state = 1 }
        if message.isEmpty { message = "No earlier unlock found for this Apple account." }
      }
    }
  }
}

private func cstr(_ s: String) -> UnsafeMutablePointer<CChar> { strdup(s)! }  // Unity frees returned strings

@_cdecl("KfStoreStart") public func KfStoreStart() {
  if #available(iOS 15.0, *) { Task { @MainActor in KfStore.shared.start() } }
}
@_cdecl("KfStoreState") public func KfStoreState() -> Int32 {
  if #available(iOS 15.0, *) { return readSnap().state }
  return 1
}
@_cdecl("KfStorePrice") public func KfStorePrice() -> UnsafeMutablePointer<CChar> { cstr(readSnap().price) }
@_cdecl("KfStoreMessage") public func KfStoreMessage() -> UnsafeMutablePointer<CChar> { cstr(readSnap().message) }
@_cdecl("KfStoreBuy") public func KfStoreBuy() {
  if #available(iOS 15.0, *) { Task { @MainActor in KfStore.shared.buy() } }
}
@_cdecl("KfStoreRestore") public func KfStoreRestore() {
  if #available(iOS 15.0, *) { Task { @MainActor in KfStore.shared.restore() } }
}
