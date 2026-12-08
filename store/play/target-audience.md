# Target audience and content

**DECIDED by Mike (8 Dec 2026): 13+ only (13–15, 16–17, 18+), general-audience listing, not in the Families programme.** The notes below are kept for reference.

Play Console → App content → **Target audience and content** asks which age groups the app targets (5 and under, 6–8, 9–12, 13–15, 16–17, 18+). If any group under 13 is picked, the app falls under Google Play's **Families policy**.

The app is named after a child, has cartoon battles and talking pieces, and the iOS keywords include "kids" and "family". Google may therefore decide the app *appeals* to children even if Mike only ticks 13+. In that case Play shows an "unintended appeal to children" warning and may ask for changes.

## Option A: 13+ only (13–15, 16–17, 18+): CHOSEN
- No Families policy review. The store listing must not market to children: no "kids" wording or child-focused graphics. The listing text in `full-description.txt` doesn't mention kids; it says "For beginners and anyone who'd like to get better at chess".
- Answer "No" to "Could your store listing unintentionally appeal to children?" only if that's honest. With the name "Josh's", Google may still flag it. If so, add the explanation that it's a general-audience chess trainer named after the developer's family member, or move to option B.
- Nothing in the app needs to change.

## Option B: include under-13s (for example 9–12 plus 13+): the right choice if Josh-aged players are the real audience
Families policy requirements, checked against this app:

| Requirement | Status |
|---|---|
| Privacy policy that covers children | Done: the live page covers Android (8 Dec). |
| No ads, or only Families-certified ad SDKs with no personalised ads | OK: no ads at all. |
| Don't send the advertising ID, IMEI, MAC, Android ID, SIM or build serial from children or users of unknown age; no AD_ID permission (API 33+) | OK as far as the app's code goes: there's no AD_ID permission and no identifiers are read. Check the bundle's permission list (PLAY-SETUP.md) after every build. **Check:** Unity hardware statistics are switched off in the Android build. If Mike's Unity licence doesn't allow that, Unity may send device stats; confirm in the build log. |
| SDKs must be suitable for child-directed use | Unity engine + Unity IAP (Google Play Billing only). Neither is an ad SDK. |
| Content suitable for children; IARC rating consistent | OK: mild fantasy violence, about PEGI 7. |
| In-app purchases clearly presented and not deceptive | OK: one clearly-priced unlock behind a grown-ups' maths check. |
| **User-generated content shown to others** (leaderboard nicknames) | **Main risk.** Under COPPA / UK Children's Code, a child posting a free-text nickname publicly can count as sharing personal information. There's a filter (app + server), a report button and deletion on request. To be safer, put "Add to leaderboard" behind the existing grown-ups' check, or offer picked names. That's a small code change; ask Claude if wanted. |
| Teacher Approved | Optional; not needed. |
| Declares the app as **Designed for Families** / complies with Families policy | Mike ticks the declarations in Play Console. |

Also in option B: Play asks if the app is for children only or for a mixed audience. "Mixed (children and older users)" fits best.

## Recommendation
Launch with **option A (13+)** and a general-audience listing, unless Mike wants to market it to under-13s. In that case, take **option B** after the leaderboard tweak. Either way, keep the grown-ups' check on the purchase.

Sources: Google Play Families policy https://support.google.com/googleplay/android-developer/answer/9893335 ; target audience help https://support.google.com/googleplay/android-developer/answer/9867159
