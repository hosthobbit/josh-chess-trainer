// Josh's Chess Trainer on iPhone: the one-off "Full Game" unlock with StoreKit 2 (checked on the phone).
import Foundation
import StoreKit

private let productId = "uk.co.wslweb.joshschess.fullgame"

@available(iOS 15.0, *)
private final class KfStore {
  static let shared = KfStore()
  var state: Int32 = 0          // 0 checking, 1 locked, 2 unlocked, 3 buying
  var price = ""
  var message = ""
  var product: Product?
  var listener: Task<Void, Never>?

  func start() {
    if listener != nil { return }
    listener = Task.detached {
      for await r in Transaction.updates { if case .verified(let t) = r { await t.finish() }; await self.refresh() }
    }
    Task { await load(); await refresh() }
  }
  func load() async {
    do { product = try await Product.products(for: [productId]).first; price = product?.displayPrice ?? "" }
    catch { message = "The App Store isn't answering. Check the internet and try again." }
  }
  func refresh() async {
    var owned = false
    for await r in Transaction.currentEntitlements {
      if case .verified(let t) = r, t.productID == productId, t.revocationDate == nil { owned = true }
    }
    if state != 3 || owned { state = owned ? 2 : 1 }
  }
  func buy() {
    Task {
      if product == nil { await load() }
      guard let p = product else { message = "The unlock isn't available right now. Please try later."; return }
      state = 3; message = ""
      do {
        switch try await p.purchase() {
        case .success(let v):
          if case .verified(let t) = v { await t.finish(); state = 2; message = "Unlocked. Enjoy every level!" } else { state = 1; message = "The purchase couldn't be checked." }
        case .pending: state = 1; message = "Waiting for approval (Ask to Buy)."
        case .userCancelled: state = 1
        @unknown default: state = 1
        }
      } catch { state = 1; message = "That didn't go through. Nothing was charged." }
    }
  }
  func restore() {
    Task {
      message = ""
      do { try await AppStore.sync() } catch { message = "Couldn't reach the App Store." }
      await refresh()
      if state != 2 && message.isEmpty { message = "No earlier unlock found for this Apple account." }
    }
  }
}

private func cstr(_ s: String) -> UnsafeMutablePointer<CChar> { strdup(s)! }  // Unity frees returned strings

@_cdecl("KfStoreStart") public func KfStoreStart() { if #available(iOS 15.0, *) { KfStore.shared.start() } }
@_cdecl("KfStoreState") public func KfStoreState() -> Int32 { if #available(iOS 15.0, *) { return KfStore.shared.state }; return 1 }
@_cdecl("KfStorePrice") public func KfStorePrice() -> UnsafeMutablePointer<CChar> { if #available(iOS 15.0, *) { return cstr(KfStore.shared.price) }; return cstr("") }
@_cdecl("KfStoreMessage") public func KfStoreMessage() -> UnsafeMutablePointer<CChar> { if #available(iOS 15.0, *) { return cstr(KfStore.shared.message) }; return cstr("") }
@_cdecl("KfStoreBuy") public func KfStoreBuy() { if #available(iOS 15.0, *) { KfStore.shared.buy() } }
@_cdecl("KfStoreRestore") public func KfStoreRestore() { if #available(iOS 15.0, *) { KfStore.shared.restore() } }
