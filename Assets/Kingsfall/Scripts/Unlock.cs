using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

namespace Kingsfall
{
    /// <summary>
    /// The iPhone and Android "Full Game" unlock (Knight and Warlord opponents + the grandmaster's review).
    /// Squire is always free. Other platforms (desktop, browser) are always unlocked.
    /// iPhone: StoreKit 2 (Plugins/iOS/KfStore.swift). Android: Google Play Billing through Unity IAP (GooglePlayUnlock below).
    /// </summary>
    public static class Unlock
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void KfStoreStart();
        [DllImport("__Internal")] static extern int KfStoreState();
        [DllImport("__Internal")] static extern string KfStorePrice();
        [DllImport("__Internal")] static extern string KfStoreMessage();
        [DllImport("__Internal")] static extern void KfStoreBuy();
        [DllImport("__Internal")] static extern void KfStoreRestore();
        static bool started;
        static void Go() { if (!started) { started = true; KfStoreStart(); } }
        /// <summary>0 still checking, 1 locked (known), 2 unlocked, 3 buying or waiting for Ask to Buy.</summary>
        public static int State { get { Go(); return KfStoreState(); } }
        public static bool Owned => State == 2;
        /// <summary>Definitely not bought. Never true while StoreKit is still checking.</summary>
        public static bool Locked => State == 1;
        public static bool Busy { get { int s = State; return s == 0 || s == 3; } }
        /// <summary>The App Store's own price for this account's storefront, or "" until StoreKit has answered (never a made-up price).</summary>
        public static string Price { get { Go(); return KfStorePrice() ?? ""; } }
        public static string Message { get { Go(); return KfStoreMessage(); } }
        public static void Buy() { Go(); KfStoreBuy(); }
        public static void Restore() { Go(); KfStoreRestore(); }
        public static bool Applies => true;
        /// <summary>Desktop QA flag only; always off on the iPhone.</summary>
        public static bool Preview { get => false; set { } }
#elif UNITY_ANDROID && !UNITY_EDITOR
        static GooglePlayUnlock store;
        static void Go() { if (store == null) { store = new GooglePlayUnlock(); store.Start(); } }
        /// <summary>0 still checking, 1 locked (known), 2 unlocked, 3 buying or payment pending.</summary>
        public static int State { get { Go(); return store.State; } }
        public static bool Owned => State == 2;
        /// <summary>Definitely not bought. Never true while Google Play is still checking.</summary>
        public static bool Locked => State == 1;
        public static bool Busy { get { int s = State; return s == 0 || s == 3; } }
        /// <summary>Google Play's own price for this account, or "" until Play has answered (never a made-up price).</summary>
        public static string Price { get { Go(); return store.Price; } }
        public static string Message { get { Go(); return store.Message; } }
        public static void Buy() { Go(); store.Buy(); }
        public static void Restore() { Go(); store.Restore(); }
        public static bool Applies => true;
        /// <summary>Desktop QA flag only; always off on Android.</summary>
        public static bool Preview { get => false; set { } }
#else
        /// <summary>Desktop QA only (--unlock-preview): draw the iPhone's locked state with a sample price, for the App Store review screenshot.</summary>
        public static bool Preview;
        public static int State => Preview ? 1 : 2;
        public static bool Owned => !Preview;
        public static bool Locked => Preview;
        public static bool Busy => false;
        public static string Price => Preview ? "£2.99" : "";
        public static string Message => "";
        public static void Buy() { }
        public static void Restore() { }
        public static bool Applies => Preview;
#endif
    }
}

#if UNITY_ANDROID && !UNITY_EDITOR
namespace Kingsfall
{
    /// <summary>
    /// Google Play Billing (Unity IAP) for the one non-consumable. Play returns owned purchases every time the
    /// store starts, so the unlock comes back after a reinstall or on a new phone with the same Google account.
    /// A local flag only covers starting offline; whenever Play answers, its answer wins (so a refund re-locks).
    /// Unity IAP calls all of these on the main thread.
    /// </summary>
    sealed class GooglePlayUnlock : IDetailedStoreListener
    {
        public const string ProductId = "uk.co.wslweb.joshschess.fullgame";
        const string OwnedKey = "kfFullGameOwned";

        public int State;
        public string Price = "", Message = "";
        IStoreController controller;
        IGooglePlayStoreExtensions google;
        bool starting;

        public void Start()
        {
            State = PlayerPrefs.GetInt(OwnedKey, 0) == 1 ? 2 : 0;
            Init();
        }

        void Init()
        {
            if (starting || controller != null) return;
            starting = true;
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance(AppStore.GooglePlay));
            builder.AddProduct(ProductId, ProductType.NonConsumable);
            UnityPurchasing.Initialize(this, builder);
        }

        void SetOwned(bool owned)
        {
            State = owned ? 2 : 1;
            if (owned) PlayerPrefs.SetInt(OwnedKey, 1); else PlayerPrefs.DeleteKey(OwnedKey);
            PlayerPrefs.Save();
        }

        Product Product => controller?.products.WithID(ProductId);

        /// <summary>Reads Play's answer for the product: owned, pending, or not bought.</summary>
        void Refresh()
        {
            var p = Product;
            if (p == null) { if (State != 2) State = 1; Message = "The Full Game isn't available from Google Play right now."; return; }
            if (p.availableToPurchase && !string.IsNullOrEmpty(p.metadata?.localizedPriceString)) Price = p.metadata.localizedPriceString;
            if (p.hasReceipt && google != null && google.IsPurchasedProductDeferred(p)) { State = 3; Message = "Waiting for the payment to go through. The Full Game unlocks as soon as it does."; }
            else SetOwned(p.hasReceipt);
        }

        public void OnInitialized(IStoreController c, IExtensionProvider e)
        {
            starting = false;
            controller = c;
            google = e.GetExtension<IGooglePlayStoreExtensions>();
            Message = "";
            Refresh();
        }

        public void OnInitializeFailed(InitializationFailureReason error) => OnInitializeFailed(error, null);

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            starting = false;
            Debug.LogWarning($"Unlock: Google Play unavailable: {error} {message}");
            if (State != 2) State = 1; // a purchase seen before stays unlocked offline
            Message = error == InitializationFailureReason.PurchasingUnavailable
                ? "Google Play purchases aren't available on this device."
                : "Couldn't reach Google Play. Check the internet connection, then tap Restore purchase.";
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            var p = args.purchasedProduct;
            if (p == null || p.definition.id != ProductId) return PurchaseProcessingResult.Complete;
            // a pending payment (cash, some cards): keep waiting, Play calls this again when it completes
            if (google != null && google.IsPurchasedProductDeferred(p))
            {
                State = 3;
                Message = "Waiting for the payment to go through. The Full Game unlocks as soon as it does.";
                return PurchaseProcessingResult.Pending;
            }
            SetOwned(true);
            Message = "";
            return PurchaseProcessingResult.Complete; // Unity IAP acknowledges the purchase with Google
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failure) => Failed(failure.reason);

        public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) => Failed(reason);

        void Failed(PurchaseFailureReason reason)
        {
            if (reason == PurchaseFailureReason.DuplicateTransaction) { Restore(); return; } // already owned on this account
            if (State == 3) State = 1;
            Message = reason == PurchaseFailureReason.UserCancelled ? "" : "The purchase didn't go through. You can try again.";
        }

        public void Buy()
        {
            if (controller == null) { Message = "Connecting to Google Play…"; Init(); return; }
            var p = Product;
            if (p == null || !p.availableToPurchase) { Message = "The Full Game isn't available from Google Play right now."; return; }
            State = 3;
            Message = "";
            controller.InitiatePurchase(p);
        }

        public void Restore()
        {
            if (controller == null) { Message = "Connecting to Google Play…"; Init(); return; }
            Message = "Checking Google Play…";
            google.RestoreTransactions((ok, error) =>
            {
                if (!ok) { Message = "Couldn't reach Google Play. Check the internet connection and try again."; return; }
                Refresh();
                Message = State == 2 ? "" : State == 3 ? Message : "No Full Game purchase found for this Google account.";
            });
        }
    }
}
#endif
