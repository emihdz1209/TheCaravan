# Ten-day campaign rehearsal

**The demo still ends at the first newspaper.** This production pass is a separate Editor playthrough with draft writing, customer letters and trial orders. The Windows player cannot launch it.

## Run a journey

1. Open `Assets/_TheCaravan/Scenes/DayOne.unity` in Edit Mode. Stop an existing Play session first.
2. Select **The Caravan → Play ten-day rehearsal**. Look for **Campaign rehearsal • 10 days** on the title.
3. Choose **New Game** or **Continue**. Open the next day from each morning paper. The Day 10 ledger leads to the bank.
4. To return to the demo, exit Play Mode and press Play normally. The rehearsal reads and writes `Library/CaravanRehearsal/journey.json`. This local test save can disappear when Library is regenerated. It is separate from both the demo and the future release.

## What is playable

- The original Day 1 plus 60 scheduled positions across Days 2–9 and both Day 10 variants. Each journey uses one finale. Return restrictions, prerequisite contacts and the early arrest can shorten a route. The first day retains its random guests. Later days follow the planned slots with no extra draws.
- The [calendar](../Assets/_TheCaravan/Data/CaravanTenDays.json) and staged day files under `Assets/_TheCaravan/Data` drive the sequence. The newspaper is selected after the day that generated it. The Queen and Mermaid share an edition, as do the Toad and Wizard, Red and the Wolf, and the Godmother and Sea Witch. The last morning combines the prince’s fate with the three Oz companions.
- The Queen gives the apprentice one chance to reconsider her final request. The Prince’s first refusal invokes a visible decree. Completing it pays zero, including tips. Earlier acceptance retains the ordinary terms. A second request creates a checkpoint and never counts as another visit. A timeout is still Poor service.
- The Dark Magician route requires five currently loyal villains and enough gold. The upper bound before the last day is six. Each candidate has three opportunities, so only the Incredible path can establish that loyalty in time. The ethical route can pay the debt even if the player refuses every villain.

## Content for review

The [main document](<../DesignReferences/The caravan MAIN DOC (1).pdf>) provides story beats on pages 8–47 and the refund breakdown on page 65. These are short adaptations for the scroll. The later roster, eligibility rules, service grades and ending requirements supersede older alternatives. Orders marked TBD for regulars reuse the four existing traveller requests with the speaker adjusted. New return slots reuse an earlier premise and fee. All future writing needs team review.

The [rehearsal overlay](../Assets/_TheCaravan/Data/CaravanRehearsal.json) is Editor-only. A blank effect and a price of `-1` in a draft mark unresolved choices. The overlay fills those fields in memory by stable visit ID. Approved values in a day file take precedence. Eleven returns use trial fees. Do not move these files into Resources as release content until the fields, text and portraits are approved.

- **Art** — 21 identities have no portrait set. They send orders using the original hanging board, feather and scroll. New art profiles replace the postal presentation automatically. The puppet and donkey need distinct appearances under Pinocchio’s one ID. Newspaper illustrations use existing symbolic objects.
- **Recipe decisions** — The Lion tests Wisdom and Dorothy tests Storm. Neither changes the workbook. The Tin Man’s keepsake and Huntsman’s evidence use an appearance disguise. The puppet changes form without a new life-creation recipe. The corset tests reshaping rather than introducing a new curse. See the full list below.
- **Economy** — Each scheduled regular pays 25. Lore orders use the documented 50–125 range, with a provisional 5-gold speed tip. Wrong or failed deliveries refund the original payment and charge only the surcharge, respectively 10, 25, 50, 100 or 150 for prices 25, 50, 75, 100 or 125. Refusal costs no coins. No unapproved ingredient gifts or additional insolvency ending are introduced. The existing Day 1 terms are preserved.
- **Release checks** — Run **The Caravan → Check ten-day content** to list outstanding portraits and trial bindings. **Verify staged campaign** earns the four endings through the model. **Campaign workshop** runs the seven strategies on the drafts. Its estimate price slider applies only to whole missing days.

## Order review sheet

The table contains spoilers. The row IDs refer to the current potion catalog. An order may occur in both finales. Formula and return trials are rehearsal choices. A draft is a proposed adaptation of the source writing.

| Day | Visit ID | Request | Workbook row | Gold | Status |
|---|---|---|---|---:|---|
| 2 | `huntsman-proof` | Disguise an object as a heart | Cloak Object (16) | 50 | Formula trial |
| 3 | `pinocchio-puppet` | Change a wooden body into a boy’s | Shapeshifting (2) | 50 | Formula trial |
| 3 | `queen-laces` | Reshape a corset so it closes tight | Morph Object (4) | 50 | Formula trial |
| 4 | `toad-suitor` | Make a handsome suitor of me | Beauty (86) | 50 | Draft |
| 4 | `oz-wizard` | Strengthen a magician’s powers | Stronger Magic (110) | 125 | Draft |
| 5 | `red-basket` | Help my sick grandmother recover | Healing (146) | 50 | Draft |
| 5 | `wolf-granny` | Give me a grandmother’s shape | Shapeshifting (2) | 100 | Draft |
| 5 | `queen-sleep` | Steep a gift in a deep sleep | Sleeping Potion (32) | 75 | Draft |
| 5 | `casket-return` | Hide the likeness of another object | Cloak Object (16) | 50 | Return trial |
| 6 | `sea-shore` | Give me a human shape on land | Shapeshifting (2) | 100 | Formula trial |
| 6 | `pumpkin-coach` | Turn a pumpkin into a carriage | Morph Object (4) | 100 | Formula trial |
| 6 | `wolf-return` | Renew my grandmother disguise | Shapeshifting (2) | 100 | Return trial |
| 6 | `toad-return` | Restore my handsome appearance | Beauty (86) | 50 | Return trial |
| 7 | `mermaid-song` | Restore a stolen voice | Restore lost voice (194) | 50 | Draft |
| 7 | `queen-apple` | Send the princess into a deep sleep | Sleeping Potion (32) | 100 | Draft |
| 7 | `wolf-final` | One more change into a grandmother | Shapeshifting (2) | 100 | Return trial |
| 7 | `shore-return` | Let me walk ashore in human form again | Shapeshifting (2) | 100 | Return trial |
| 7 | `rose-test` | Give a rose the power to induce sleep | Sleeping Potion (32) | 100 | Return trial |
| 8 | `spindle-sleep` | Put a century of sleep on a spindle | Sleeping Potion (32) | 100 | Draft |
| 8 | `shore-third` | Take a human shape for the wedding | Shapeshifting (2) | 100 | Return trial |
| 8 | `toad-final` | Look my best for one last proposal | Beauty (86) | 50 | Return trial |
| 8 | `casket-final` | Conceal what is inside the casket | Cloak Object (16) | 50 | Return trial |
| 9 | `oz-lion` | Help me find the courage to act | Wisdom (107) | 50 | Formula trial |
| 9 | `oz-straw` | Give my straw head a keener mind | Intelligence (98) | 75 | Draft |
| 9 | `oz-tin` | Disguise a keepsake as a heart | Cloak Object (16) | 100 | Formula trial |
| 9 | `rose-prince` | Wake the sleeping princess | Waking potion (35) | 100 | Draft |
| 9 | `rose-final` | Keep the palace in deep sleep | Sleeping Potion (32) | 100 | Return trial |
| 10 | `pinocchio-donkey` | Change me from a donkey back into a boy | Shapeshifting (2) | 50 | Formula trial |
| 10 | `glass-slipper` | Make me beautiful for the fitting | Beauty (86) | 50 | Draft |
| 10 | `thumbelina-flight` | Grow wings so I can fly beside my love | Wings (6) | 100 | Draft |
| 10 | `oz-home` | Call a twister to carry us home | Storm (282) | 125 | Formula trial |
| 10 | `shore-last` | One final walk on human feet | Shapeshifting (2) | 100 | Return trial |

## Balance findings

The [seeded reports](evidence/rehearsal-samples.txt) cover 1,000 runs per strategy with infinite stock, seed 42 and provisional content. The beginner policy intentionally gets 35% of orders wrong. After separating the refund and surcharge, it paid the debt in 20% of runs, compared with 2.8% before that correction. The ethical policy averaged 1,710.05 gold before the bank. Perfect fast service averaged 3,325.05 and always led to Dark Magician. These are outcomes of specified policies, not predictions for human players.

**Design question for playtesting** — Fast service to everyone currently guarantees the dark ending. Test whether players understand that consequence before their fifth villain becomes loyal. Keep the agreed thresholds until feedback supports a change.
