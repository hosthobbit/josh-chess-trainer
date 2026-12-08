#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.Android;

namespace Kingsfall
{
    /// <summary>
    /// Android: the grandmaster speaks through the phone's own text-to-speech engine (android.speech.tts),
    /// with the same small API as the iOS KfSpeech plugin so Speech.cs treats both alike.
    /// State: 0 waiting, 1 speaking, 2 finished. Any Java failure just means subtitles only.
    /// </summary>
    static class AndroidSpeech
    {
        static AndroidJavaObject tts;
        static volatile int initStatus = -2; // -2 not started, -1 waiting for the engine, 0 ready, 1 failed
        static bool configured;
        static int state = 2, heard;
        static float queuedAt, startedAt;
        static int utterance;

        class InitListener : AndroidJavaProxy
        {
            public InitListener() : base("android.speech.tts.TextToSpeech$OnInitListener") { }
            // called on the Java main thread: only set the flag here
            void onInit(int status) { initStatus = status == 0 ? 0 : 1; }
        }

        static void Start()
        {
            if (initStatus != -2) return;
            initStatus = -1;
            try { tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", AndroidApplication.currentActivity, new InitListener()); }
            catch (Exception e) { initStatus = 1; Debug.LogWarning("AndroidSpeech: " + e.Message); }
        }

        static bool Ready()
        {
            Start();
            if (initStatus != 0 || tts == null) return false;
            if (!configured)
            {
                configured = true;
                try
                {
                    using (var locale = new AndroidJavaClass("java.util.Locale"))
                    using (var uk = locale.GetStatic<AndroidJavaObject>("UK"))
                        tts.Call<int>("setLanguage", uk); // falls back to the engine's default English if no UK voice
                    tts.Call<int>("setPitch", 0.85f);
                    tts.Call<int>("setSpeechRate", 0.92f);
                }
                catch (Exception e) { Debug.LogWarning("AndroidSpeech setup: " + e.Message); }
            }
            return true;
        }

        public static int Available() { Start(); return initStatus == 1 ? 0 : 1; }

        public static void Prepare(string text) { Start(); }

        public static int Speak(string text, float volume)
        {
            if (string.IsNullOrEmpty(text) || !Ready()) { state = 2; return 0; }
            try
            {
                using (var bundle = new AndroidJavaObject("android.os.Bundle"))
                {
                    bundle.Call("putFloat", "volume", Mathf.Clamp01(volume));
                    // QUEUE_FLUSH (0): replaces anything still being said
                    int ok = tts.Call<int>("speak", text, 0, bundle, "kf" + (++utterance));
                    if (ok != 0) { state = 2; return 0; }
                }
                state = 0; heard = 0; queuedAt = Time.unscaledTime;
                return 1;
            }
            catch (Exception e) { Debug.LogWarning("AndroidSpeech speak: " + e.Message); state = 2; return 0; }
        }

        static bool Speaking()
        {
            try { return tts != null && tts.Call<bool>("isSpeaking"); }
            catch { return false; }
        }

        public static int State()
        {
            if (state == 0)
            {
                if (Speaking()) { state = 1; heard = 1; startedAt = Time.unscaledTime; }
                // no start after 4 s (no voice data installed, audio refused): give up so the subtitles carry on
                else if (Time.unscaledTime - queuedAt > 4f) state = 2;
            }
            else if (state == 1 && !Speaking()) state = 2;
            return state;
        }

        public static float Level()
        {
            if (state != 1) return 0f;
            float t = Time.unscaledTime - startedAt;
            return 0.35f + 0.3f * Mathf.Abs(Mathf.Sin(t * 9f)) + 0.15f * Mathf.Abs(Mathf.Sin(t * 23f)); // a talking-mouth wobble
        }

        public static int Heard() => heard;

        public static void Stop()
        {
            try { if (tts != null && initStatus == 0) tts.Call<int>("stop"); } catch { }
            state = 2;
        }
    }
}
#endif
