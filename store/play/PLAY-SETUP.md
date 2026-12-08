# Josh's Chess Trainer on Google Play: setup checklist

Prepared by Claude on 8 Dec 2026, on branch `android-play`. **Nothing has been done in Play Console**; every step below is for Mike to do there.

- **Developer account:** WSL Web Limited (organisation account)
- **Package name:** `uk.co.wslweb.joshschess`. This is permanent once the first bundle is uploaded.
- **Version:** 1.0, versionCode 1

## 1. What's in this folder
| File | What it's for |
|---|---|
| `listing.md` | Every store-listing field, the in-app product settings, and the graphics and screenshot table |
| `short-description.txt` / `full-description.txt` | Ready-to-paste text (74 and 2,484 characters) |
| `graphics/icon-512.png` | 512×512 32-bit PNG app icon |
| `graphics/feature-graphic-1024x500.png` (+ `-alt-queen`) | Feature graphic |
| `screenshots/phone/` | 6 × 1920×1080 |
| `screenshots/tablet-7in/` | 6 × 1920×1080 |
| `screenshots/tablet-10in/` | 2560×1440 |
| `content-rating.md` | IARC questionnaire answers |
| `data-safety.md` | Data safety form answers, checked against the code |
| `target-audience.md` | 13+ vs including under-13s (Families policy): **Mike decides** |

## 2. The build
- **Build command:** `./build-android.sh`, which runs batch mode with `-nographics`. It regenerates assets, then builds `Build/Android/JoshsChessTrainer.aab`.
- **For each new upload:** run `ANDROID_VERSION_CODE=2 ./build-android.sh` (3, 4 …). Change `ANDROID_VERSION_NAME` only for a new public version.
- **Settings** (all in `Editor/KingsfallBuilder.cs → BuildAndroid`):
  - IL2CPP, ARM64 only. ARMv7 isn't needed: Play only requires 64-bit, and 32-bit-only phones are a negligible share in 2026.
  - minSdk 26 (Android 8.0), **targetSdk 36** (Android 16). Play has required 36 for new apps and updates since 31 Aug 2026.
  - Vulkan + OpenGL ES 3.
  - Landscape only, either way up, like iOS. Fullscreen.
  - Unity hardware statistics off; `DISABLE_RUNTIME_IAP_ANALYTICS`.
- **Gradle post-process:** `Editor/AndroidPostBuild.cs` adds a `<queries>` entry for `android.intent.action.TTS_SERVICE` so text-to-speech works on Android 11+.
- **AAB check results:** see section 6.

## 3. Upload key (signing): keep it safe
- **Where:** `~/.config/josh-chess-secrets/` (folder 0700, files 0600, **not in git and not in the shared folder**):
  - `upload-keystore.jks`: PKCS12, alias `upload`, RSA 4096, valid until 2054
  - `android-upload.env`: the keystore path, password and alias, read by `build-android.sh`
  - `upload-certificate.pem`: the public upload certificate, in case Play asks for it
- **Upload certificate SHA-256:** `57:01:BD:9C:90:F6:9B:8B:B4:69:5B:11:2C:A7:C1:2A:DE:2A:31:BE:3B:1F:7C:53:F4:52:2F:14:32:3D:BA:71`
- **Use Play App Signing** (the default for new apps). Google holds the real app-signing key and this file is only the *upload* key. If it's lost, Google can reset it after a support request, but avoid that.
- **Back up the folder offline,** for example to an encrypted USB stick or password manager.
- `build-android.sh` scrubs the password out of Unity's generated Gradle files and logs after each build.

## 4. How the purchase works on Android
- **Code:** `Scripts/Unlock.cs` has a new `#elif UNITY_ANDROID` branch and a `GooglePlayUnlock` class. The iOS branch and `KfStore.swift` are unchanged.
- **Unity IAP 4.15.0** (already in the manifest) uses **Google Play Billing Library 8.3.0**. It sells one non-consumable: `uk.co.wslweb.joshschess.fullgame`.
- **Restore on every launch:**
  - When the store starts, Play returns the account's owned purchases, so the unlock comes back after a reinstall or on a new phone with the same Google account.
  - The "Restore purchase" button also calls Play's `RestoreTransactions`.
  - A local flag only covers starting offline. When Play answers, its answer wins, so a refunded purchase re-locks.
- **Acknowledgement:** `ProcessPurchase` returns `Complete`, and Unity IAP then acknowledges the purchase. Google refunds unacknowledged purchases after 3 days.
- **Pending payments** (for example cash at a shop): the app shows "Waiting for the payment to go through…" and unlocks when Play confirms.
- **Price:** only Play's own localised price is shown. There's no made-up fallback.
- **UI:** the grown-ups' check before buying is the same as on iOS. The wording says "Google Play payment".

## 5. Other Android differences (all guarded with `#if UNITY_ANDROID`, iOS untouched)
- **Grandmaster's voice:** `Scripts/AndroidSpeech.cs` uses the phone's text-to-speech engine through `android.speech.tts`, with the same calls as the iOS plugin. If there's no voice, the subtitles still show.
- **Name entry:** the leaderboard name box opens the Android keyboard (`TouchScreenKeyboard`), as on iOS.
- **Privacy link wording:** "in your web browser" instead of "in Safari".

## 6. Bundle checks (bundletool 1.18.3, 8 Dec 2026, build of versionCode 1)
**File:** `Build/Android/JoshsChessTrainer.aab`, 66.6 MB. `bundletool get-size total` gives a download size of about 63 MB.

| Check | Result |
|---|---|
| `bundletool validate` | OK |
| package | `uk.co.wslweb.joshschess` |
| versionCode / versionName | 1 / 1.0 |
| minSdk / **targetSdk** | 26 / **36** |
| ABIs | arm64-v8a only (IL2CPP: libil2cpp.so, libunity.so, libgame.so …) |
| 16 KB page alignment (required for targetSdk 35+) | All `.so` LOAD segments are aligned to 0x4000 |
| Orientation | `screenOrientation=11` (userLandscape) |
| debuggable | not set (release) |
| Signature | `jarsigner -verify` OK. Signed by the upload key CN=WSL Web Limited (SHA-256 57:01:BD:…:BA:71) |
| Billing Library | `com.android.billingclient:billing:8.3.0` (from Unity IAP 4.15.0) |
| `<queries>` | TTS_SERVICE (ours), InAppBillingService.BIND, billingtestcompanion (Billing Library's) |

**Permissions (all of them):**
- `android.permission.INTERNET`: leaderboard.
- `android.permission.ACCESS_NETWORK_STATE`: added by Unity/Billing.
- `com.android.vending.BILLING`: expected.
- `uk.co.wslweb.joshschess.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`: AndroidX's own app-private signature permission, not a user-facing permission.
- **Not present:** AD_ID, location, contacts, camera, microphone, storage, phone state.

To re-check after a build:
```
java -jar ~/.local/opt/bundletool/bundletool.jar dump manifest --bundle=Build/Android/JoshsChessTrainer.aab | grep -E 'package=|versionCode|targetSdk|uses-permission'
```

## 7. Play Console steps for Mike (in order)
1. **Create app:**
   - Name "Josh's Chess Trainer", default language English (United Kingdom), Game, Free.
   - Tick the declarations (Developer Programme Policies, US export laws).
2. **App content** (Policy → App content):
   - **Privacy policy:** the URL from `listing.md`. Publish the Android paragraph first (section 8).
   - **App access:** "All functionality is available without special access". The free part needs no login. Reviewers can buy the unlock with a test card, or add them as licence testers.
   - **Ads:** No.
   - **Content rating:** see `content-rating.md`.
   - **Target audience:** see `target-audience.md`. **Mike decides.**
   - **Data safety:** see `data-safety.md`.
   - **Government apps:** No. **Financial features:** none. **Health:** none.
   - **News app:** No.
3. **Store listing:** paste the text and upload the graphics and screenshots (`listing.md`). Contact email info@hosthobbit.com.
4. **Monetise → In-app products:**
   - Create `uk.co.wslweb.joshschess.fullgame`, priced at £2.99, and make it **Active**.
   - Play only allows creating in-app products **after a bundle with the BILLING permission has been uploaded** to any track. Upload to internal testing first (step 5), then create the product.
5. **Testing → Internal testing:**
   - Create a release, upload `Build/Android/JoshsChessTrainer.aab`, and accept Play App Signing.
   - Add testers (Mike's Google account) and install from the opt-in link.
   - **Licence testing** (Settings → Licence testing): add Mike's account so test purchases aren't charged.
   - Test on a real phone:
     - buy the unlock
     - reinstall and check that the unlock comes back
     - check the grandmaster's voice
     - add a score
6. **Closed testing requirement:** new *personal* developer accounts must run a 12-tester, 14-day closed test before production. WSL Web Limited is an **organisation** account, so this shouldn't apply. If Play Console still shows the requirement, it does.
7. **Production:** create a release from the tested bundle, choose countries (UK at least), then send for review.

## 8. Privacy policy: Android paragraph (needs Mike's OK; this is a live-site change on gh-pages)
The live page says "iPhone" and "Apple" only. Suggested additions:
- Under **Purchases**: "On Android, the Full Game is bought through Google Play. Google handles the payment, and we never see your card or Google account details. Google's privacy policy covers that part: policies.google.com/privacy."
- Under **What stays on your iPhone**: change the heading to "What stays on your device", and change "your iPhone" to "your phone or tablet".
- Add: "On Android, Master Aldric speaks using your device's own text-to-speech service. The text he speaks is passed to that service on your device."
- **Who we are:** the iOS app is sold by DMK Media & Photography Ltd, but the Play developer is **WSL Web Limited**. Mike should decide whether the policy names WSL Web Limited as the controller for the Android app, or names both companies.

## 9. Decisions for Mike
1. **Target audience:** 13+ (simplest) or including under-13s (Families policy, plus a leaderboard tweak). See `target-audience.md`.
2. **Data controller / developer name** on the policy and listing: WSL Web Limited (the Play account) vs DMK Media (iOS).
3. **Publishing the privacy page update** (live gh-pages change).
4. **Which feature graphic:** bishop (default) or queen.
5. **Whether to declare "Name"** in Data safety (recommended: yes, because nicknames may be real first names).
