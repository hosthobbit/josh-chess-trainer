# Google Play store listing: Josh's Chess Trainer

Draft by Claude, 8 Dec 2026. Nothing has been entered in Play Console. Lengths were measured with Python `len()`.

| Field | Limit | Text | Length |
|---|---|---|---|
| App name | 30 | `Josh's Chess Trainer` | 20 |
| Short description | 80 | see `short-description.txt` | 74 |
| Full description | 4000 | see `full-description.txt` | 2,484 |

**Short description:**
> Battle chess with a wizard coach. Every capture is a fight. Free to start.

The full description is in `full-description.txt`, ready to paste. It's plain British English, mentions the free Squire level and the single £2.99 Full Game unlock, and makes no claim the Android build doesn't support. It says the grandmaster uses the phone's own text-to-speech voice and always shows his words on screen. It avoids "kids" wording; see `target-audience.md`.

## Store settings
- **App or game:** Game. **Category:** Board. **Tags** (up to 5): Chess, Board, Strategy, Offline, Single player.
- **Free or paid:** Free, with one in-app product (below). Once an app is published as free, it can't be changed to paid.
- **Contains ads:** No.
- **Developer name:** WSL Web Limited (the Play account). The privacy policy names WSL Web Limited as developer and data controller for the Android app (live since 8 Dec).
- **Target audience:** 13+ (decided by Mike). Keep the listing general-audience, with no "kids" wording.
- **Contact email:** info@hosthobbit.com. No phone (same as iOS). **Website:** https://hosthobbit.github.io/josh-chess-trainer/support.html (optional).
- **Privacy policy:** https://hosthobbit.github.io/josh-chess-trainer/privacy.html (Android / Google Play wording live since 8 Dec, gh-pages commit 340e54f).

## In-app product (Monetise → Products → In-app products)
- **Product ID:** `uk.co.wslweb.joshschess.fullgame`. It must match exactly, because the code asks for this ID. Product IDs can't be reused or changed after creation.
- **Type:** one-time product (non-consumable). The app never consumes it.
- **Name:** Full Game
- **Description:** Unlocks the Knight and Warlord opponents and Master Aldric's grandmaster review of every game.
- **Price:** £2.99 GBP. Let Play convert it for other countries, as on iOS.
- **Status:** Active.

## Graphics (`graphics/`)
| File | Play slot | Spec |
|---|---|---|
| `icon-512.png` | App icon | 512×512, 32-bit PNG. Made from the iOS icon with the rounded corners cropped off; Play adds its own mask. |
| `feature-graphic-1024x500.png` | Feature graphic | 1024×500, no alpha. Bishop lightning battle + title. The alternative is `feature-graphic-alt-queen-1024x500.png`. |

## Screenshots (`screenshots/`)
All are taken from the Linux build with GPU-free `qa.sh` (Xvfb + llvmpipe, audio muted), using the touch/compact layout (`TABLET_LOOK=1`: no notch inset). They are 16:9 landscape, with no alpha.

| Folder | Play slot | Size |
|---|---|---|
| `screenshots/phone/` | Phone screenshots (2–8) | 1920×1080 |
| `screenshots/tablet-7in/` | 7-inch tablet | 1920×1080 |
| `screenshots/tablet-10in/` | 10-inch tablet | 2560×1440 |

Caveats, as with the App Store set:
- The desktop build has the Full Game unlocked, so the menu shows Knight without a lock and the review is available. That's fine because the purchase is listed.
- The leaderboard shot uses made-up sample nicknames; the real leaderboard isn't shown.
- Android renders a little softer than these frames (mobile quality settings). Before launch, compare with a screenshot from a real phone running the internal-testing build.
