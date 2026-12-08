# Data safety form: suggested answers

Play Console → Policy and programmes → App content → Data safety. Draft only: Mike fills in the real form. This was checked against the code on branch `android-play`: `Scripts/Leaderboard.cs` and the live `games-api/chess-scores.php`.

## What the Android app sends off the device
1. **The leaderboard, only when the player taps "Add to leaderboard"** after beating or drawing with the computer. The app does an HTTPS POST to `https://hosthobbit.com/games-api/chess-scores.php` with:
   - `name`: the nickname the player types (2–16 characters, filtered for rude words)
   - `score`, `difficulty`, `result` (win/draw), `moves`, `accuracy`, `captured`, `hints`, `undos`

   The server also stores the date and a salted SHA-256 hash of the IP address, used for rate-limiting. Since 7 Dec it blanks that hash on rows older than 24 hours. Nicknames, scores and dates are shown publicly on the leaderboard.
2. **Viewing the leaderboard**: an HTTPS GET of the top 20. The app sends nothing about the player; the server sees an IP address as any web request does.
3. **Google Play Billing** (Unity IAP 4.15 → Billing Library 8.3): the purchase goes between the device and Google Play. Nothing is sent to our server. Unity IAP's own purchase analytics are switched off in the Android build (`DISABLE_RUNTIME_IAP_ANALYTICS`).
4. **Not collected:** location, contacts, photos, files, microphone, camera, advertising ID, device IDs, analytics, crash reports. There's no account, no ads SDK and no analytics SDK. Unity hardware statistics are turned off in the Android build (`PlayerSettings.submitAnalytics = false`; see the note in PLAY-SETUP.md).
5. **The grandmaster's voice** uses Android's text-to-speech engine on the device. The text goes to the phone's TTS engine (usually Google's, offline), not to us.

## Form answers

**Does your app collect or share any of the required user data types?** → **Yes** (the optional leaderboard).

**Is all of the user data collected by your app encrypted in transit?** → **Yes** (HTTPS only).

**Which account creation methods does your app support?** → **None** ("My app does not allow users to create an account").

**Do you provide a way for users to request that their data be deleted?** → **Yes**: email info@hosthobbit.com with the nickname. Play also asks for a **delete-data URL**: use `https://hosthobbit.github.io/josh-chess-trainer/privacy.html` (its "Your rights" section explains how).

### Data types

| Play data type | Collected | Shared | Optional? | Purposes | Notes |
|---|---|---|---|---|---|
| **Personal info → Name** | Yes (cautious) | No | Optional | App functionality | The nickname is free text and a child may type a real first name. Declaring it is the safe choice. |
| **App activity → Other user-generated content** | Yes | No | Optional | App functionality | The nickname shown publicly on the leaderboard. |
| **App activity → Other actions** (game results: score, level, moves, accuracy, captures, hints, undos) | Yes | No | Optional | App functionality | Used to check the score and rank the leaderboard. |
| Location, Financial info (incl. purchase history), Contacts, Messages, Photos/videos, Audio, Files, Calendar, Health, Web browsing, App info and performance (crash logs, diagnostics), Device or other IDs | **No** | No | | | Google Play handles the payment; the app doesn't send purchase data anywhere. |

- "Shared" means passed to a third party. The leaderboard data stays on our server (20i hosting acts as processor), so **Shared: No**.
- **Processed ephemerally?** No: leaderboard rows are kept.
- **Is collection required?** No: the user chooses to post a score.

## Privacy policy URL
Required. The live page `https://hosthobbit.github.io/josh-chess-trainer/privacy.html` currently talks about the iPhone and Apple only. Before submitting, it needs an Android paragraph (proposed text in PLAY-SETUP.md). That is a live-site change, so it needs Mike's OK.
