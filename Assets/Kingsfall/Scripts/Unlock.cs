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
        public static bool Owned { get { Go(); return KfStoreState() == 2; } }
        public static bool Busy { get { Go(); int s = KfStoreState(); return s == 0 || s == 3; } }
        public static string Price { get { Go(); var p = KfStorePrice(); return string.IsNullOrEmpty(p) ? "£2.99" : p; } }
        public static string Message { get { Go(); return KfStoreMessage(); } }
        public static void Buy() { Go(); KfStoreBuy(); }
        public static void Restore() { Go(); KfStoreRestore(); }
        public static bool Applies => true;
#else
        public static bool Owned => true;
        public static bool Busy => false;
        public static string Price => "";
        public static string Message => "";
        public static void Buy() { }
        public static void Restore() { }
        public static bool Applies => false;
#endif
    }
}
