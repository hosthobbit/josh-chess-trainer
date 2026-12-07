# App Store listing kit: Josh's Chess Trainer (iPhone, landscape)

Draft by team Claude, 7 Dec 2026. Nothing has been sent to App Store Connect, and every answer still needs Mike's check there. The character counts were measured with a script (see the end of this file).

- **Seller:** DMK Media & Photography Ltd
- **Support email:** info@hosthobbit.com
- **Price:** free download. The Full Game is a one-off **£2.99** in-app purchase (non-consumable, with a restore button).

---

## Name (30 max)
`Josh's Chess Trainer` (20)

## Subtitle (30 max)
`Battle chess with a coach` (25)

Alternatives:
- `Learn chess, one battle at a time` (33): too long
- `3D chess with a wizard coach` (28)

## Promotional text (170 max, can be changed without a review)
`Every capture is a battle! Knights stomp, bishops call down lightning, queens blast. Then Master Aldric talks you through your game so you win the next one.` (156)

## Description (4000 max)

```
Chess where every capture is a fight, plus a wise old wizard who teaches you to play better.

EVERY CAPTURE IS A BATTLE
Pieces don't just disappear in Josh's Chess Trainer. They battle:
• Pawns headbutt
• Knights leap and stomp
• Bishops call down lightning
• Rooks charge like a battering ram
• Queens fire an arcane barrage
• Kings bring the hammer down
The captured pieces even plead, grumble and crack jokes before they shatter. Checkmate topples the losing king, and a promoted pawn rises in a pillar of light.

A COACH IN YOUR POCKET
• Hint button: the engine suggests your best move whenever you're stuck.
• The Grandmaster's Review: when the game ends, Master Aldric the wizard appears beside the board and talks you through it out loud. He replays the turning points with glowing arrows, shows the better move, praises your best moves and gives you tips for next time.
• Undo, a move list and a tray of captured pieces with the material count.

PLAY YOUR WAY
• Three computer opponents: Squire, Knight and Warlord
• Play as White or Black, or two players on one phone
• Battle Showcase: watch all six battles back to back
• Turn the board with two fingers and pinch to zoom
• Full chess rules: castling, en passant, promotion, stalemate, and draws by repetition, the fifty-move rule and insufficient material
• You can play without an internet connection. Only the leaderboard needs one.

LEADERBOARD
Beat or draw with the computer to score points. Harder opponents, accurate play and quick wins score more, and hints and undos cost a little. You can add your score to the shared online leaderboard under a nickname you choose. There's no account and no sign-in, and you never have to post a score.

FREE TO START, ONE PRICE TO OWN IT
• Squire is free to play forever, with all the battles, hints and two-player mode.
• The Full Game is one payment of £2.99. It unlocks the Knight and Warlord opponents and Master Aldric's grandmaster review of every game.
• No adverts, no subscriptions, no chat, no tracking and nothing else to buy. Purchases are behind a grown-ups' check.

For beginners and anyone who'd like to get better at chess while having fun.
```
(2,162 characters)

## Keywords (100 max, comma-separated, no spaces after commas)
`learn,beginner,coach,tutor,3d,battle,kids,family,board,strategy,wizard,checkmate,offline,teach,hint` (99)

- The name and subtitle already cover "chess", "trainer", "battle" and "coach". Apple indexes those for search, so repeating them in keywords wastes space.
- If you want more room, swap the duplicates `battle` and `coach` for `puzzle` and `lesson`.

## Categories
- **Primary: Games → Board.**
- **Secondary: Games → Strategy**, or **Education** if Mike wants the "trainer" angle in search.
- **Don't choose the Kids category.** It would bring in Apple's stricter Kids rules (guideline 1.3): no external links, and parental gates on every link. The app has a leaderboard, a "Report a name" email link and network calls.

## Age rating questionnaire (my suggested answers; Apple's 2025 system uses 4+ / 9+ / 13+ / 16+ / 18+)

| Question | Answer | Why |
|---|---|---|
| Cartoon or fantasy violence | **Infrequent / mild** | Stylised chess pieces headbutt, stomp and shatter into glowing fragments. There's no blood, and no people or animals are hurt. |
| Realistic violence | None | |
| Violent themes (new 2025 question) | None, or mild if the form insists on counting the battles | Captured pieces "scream", but in a comic way |
| Profanity or crude humour | None | Checked against the pieces' voice lines in `Tools/make_voices.py`; re-check before submitting |
| Sexual content, nudity, horror, drugs, alcohol, tobacco, gambling, simulated gambling, contests | None | The leaderboard is a score table with no prizes, so it isn't a "contest" |
| Medical or wellness topics | None | |
| Unrestricted web access | No | |
| User-generated content | **Yes (minimal)** | Nicknames show on the public leaderboard. They're filtered by a word list in the app and on the server, there's a "Report a name" button, and Mike can delete entries on the server. |
| Messaging or chat | **No** | The arcade chat is only in the browser version (`Assets/WebGLTemplates`) and isn't in the iPhone build |
| Advertising | No | |
| In-app purchases | Yes, one non-consumable | Shown automatically on the listing |
| Parental controls / age assurance (new 2025 questions) | The purchase is behind a grown-ups' maths gate. There's no age check. | |

- **Expected result: 9+**, because of the mild fantasy violence.
- If Apple's form treats the frequent capture battles as "frequent" cartoon violence, it may come out at 13+. Answer honestly and keep whatever it gives.

## App Privacy ("nutrition label") answers

**Do you or your third-party partners collect data from this app?** **Yes.** This only covers the leaderboard, and only if the player chooses to add a score.

| Data type (Apple's list) | Collected? | Linked to the user? | Tracking? | Purpose |
|---|---|---|---|---|
| User Content → **Gameplay Content** (nickname, score, level, win/draw, moves, accuracy) | Yes, only when the player taps "Add to leaderboard" | **No.** There's no account and no device ID, and the nickname is free text. | No | App Functionality |
| Contact Info → Name | **Consider declaring it** (not linked, App Functionality) | No | No | Children may type their real first name as their nickname. Declaring it is the cautious choice. |
| Identifiers, Location, Usage Data, Diagnostics, Purchases, Contacts, Health, Financial | No | | | |

- **Tracking: No.** There's no advertising SDK, no analytics and no IDFA, so the app needs no App Tracking Transparency prompt.
- **Purchases:** Apple handles the payment. The app only checks the StoreKit 2 entitlement on the device and sends nothing to our server, so "Purchases" is not collected.
- **Server detail to be honest about:**
  - `games-api/chess-scores.php` also stores a SHA-256 hash of the sender's IP address, used to rate-limit scores to 20 an hour.
  - Apple's form has no "IP address" type, so this doesn't change the answers. The privacy page does mention it, though.
  - The hash uses a fixed salt, so an IPv4 address could be worked out from it by trying every address. It should be treated as personal data.
  - **Suggestion (live server change, needs Mike's OK):** blank the `ip` column on rows older than a day, because the rate limit only looks back one hour.
- **Privacy policy URL:** `store/site/docs/privacy.html` once it's hosted, e.g. `https://hosthobbit.com/josh-chess-trainer/privacy.html`. Where to host it is Mike's choice.
- **Support URL:** `store/site/docs/support.html`, hosted the same way.

## Screenshots (in `screenshots/`)
Five landscape PNGs at 2796 × 1290, RGB with no alpha, accepted for the 6.9-inch iPhone slot:

| # | File | Shows | Caption |
|---|---|---|---|
| 1 | `01-menu.png` | Main menu over the board | Battle chess with a coach |
| 2 | `02-battle.png` | A capture battle mid-fight | Every capture is a battle |
| 3 | `03-check.png` | A king in check, with the red CHECK! banner | Learn to spot the danger |
| 4 | `04-grandmaster-review.png` | Master Aldric's review with arrows | A wizard reviews every game |
| 5 | `05-leaderboard.png` | The leaderboard | Climb the leaderboard |

- The `raw/` folder has the same five without captions, in case Mike prefers no text.
- **The leaderboard screenshot uses made-up nicknames**: it's sample data, and the real leaderboard isn't shown.
- **The screenshots come from the Linux build in the iPhone layout** (`--phone-look`: compact layout, touch wording and the landscape side inset). They're not from a real iPhone.
  - The Linux build has the Full Game unlocked, so Knight and Warlord show without a lock and the review is available.
  - That's fine to show because the purchase is listed, but it's still worth comparing against a TestFlight screenshot before submitting.

## Length check
Measured with Python `len()` on the exact strings above:
- name 20
- subtitle 25
- promo 156
- keywords 99
- description 2,162
