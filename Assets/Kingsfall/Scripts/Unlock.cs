using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Kingsfall
{
    /// <summary>
    /// The iPhone "Full Game" unlock (Knight and Warlord opponents + the grandmaster's review).
    /// Squire is always free. Other platforms (desktop, browser) are always unlocked.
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
