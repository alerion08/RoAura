# Project state

## Current published baseline — RoAura 3.8.1

- [v3.8.1](https://github.com/alerion08/RoAura/releases/tag/v3.8.1) was published from main commit `00e3a9a8a5780ef560a054e5f2815bf2112e0ac0` through PR #31. The latest release provides the Windows Setup, portable ZIP and SHA-256 checksums.
- This hotfix keeps confirmed Ragnarok+ effects and their original timer deadlines when packet capture skips data within the same TCP connection. Full stream resets still invalidate the previous source. The hotfix is isolated in commit `a68a4da09c02d0231ecbd5b0e5828663dd0e9bb9`.
- [Windows publication](https://github.com/alerion08/RoAura/actions/runs/47182831448) passed 497 tests, startup and input checks, both package builds and silent installation verification.
- Live verification of the originally reported Priest scenario is pending. The automated regression covers source and player identity continuity across a capture gap and invalidation on a full reset.

## Previous published baseline — RoAura 3.8.0

- [v3.8.0](https://github.com/alerion08/RoAura/releases/tag/v3.8.0) was published from main commit `b312a0f6f307709fe750c91e180e5ed96d073071` through PR #29. The released integration branch is historical.
- This release includes Ragnarok+ Storage Analysis and Crafting Assistant, the redesigned database and barter tools, timer tabs and per-timer restart, configurable effect panels, and optional BETA hover shortcuts. See [release notes](releases/3.8.0.md).
- [Windows publication](https://github.com/alerion08/RoAura/actions/runs/46643123338) passed 496 tests, startup/input checks, package verification and silent installation. Setup, portable ZIP and SHA-256 checksums are available.
- The Ragnarok+ catalog updater serves the 2026-12-01 archive with combat stats for 478 monsters and restored spawn links.
- Live acceptance remains open for an expired Ragnarok+ WebView session, full inventories in both modes, and in-game timer and effect panel interactions.

## Previous published baseline — RoAura 3.7.1

- [v3.7.1](https://github.com/alerion08/RoAura/releases/tag/v3.7.1) was published from main commit `59fb53eda45f2961ab02c9156945805be1caaa16` after PR #27. Start subsequent work from current `main`.
- Ragnarok+ skips post-cast delay status 46 during automatic effect and reminder learning. Existing status IDs continue to be used for live tracking. The owner confirmed the fix in the development build.
- [Windows publication run](https://github.com/alerion08/RoAura/actions/runs/45878759571) passed 464 tests, startup/input checks, portable and installer builds, and clean installation verification. The release includes the Windows installer, portable archive and checksum manifest.
- Manual regression checks on the published package include party-member casts on the recipient's client and existing manually configured status IDs.

## Ragnarok+ storage analysis in 3.8.0

- Storage Analysis reads the storage API on demand in the shared Ragnarok+ WebView2 session. Item history displays saved snapshots. Softcore and Hardcore are analyzed separately across their three slots.
- Vending prices use cached listings per mode. Value is the higher of NPC unit price and lowest cached sell listing times quantity. Crafting readiness measures material quantities, excludes recipes under 60%, and shows barter Zeny fees separately.
- Live authentication and a full account inventory have not been verified in Windows.

## Database redesign in development

- Branch `integration/database-redesign` uses the 3.7.1 published baseline rooted at main `2a10854` with the tested barter integration `7cf6750` as its implementation parent.
- Visual reference: the 27 November database HTML prototype with SHA-256 `b92319a2d3476a1a356c3835639e590ed10b12152a9cdc121d3ee74158d45e83`. The redesign stays within the database windows and uses the existing search, market, farming, favorites and barter command paths.
- Manual acceptance includes the narrow and high-DPI client sizes in the design specification, theme changes with a live card, cross-card and quest return, and live market actions.

## Loot tracker toggle fixes in development

- Tracker checkboxes immediately refresh the overlay. Inactive loot-list rows stop counting pickups. A pickup is also skipped in session statistics when the item belongs only to inactive rows on the current server.

## Ragnarok+ barter catalog in development

- The offline Barter tab uses the supplied collector snapshot with 541 exchange offers across 88 shops. Keep exchange variants separate so their material quantities are preserved. Missing item IDs may resolve by an exact unique name in the installed item catalog.
- Barter materials with known IDs join the craft material index used by loot statistics and the [C] notification prefix. The loot-list table supports removing an item by its trash button or Delete key.

## Previous published baseline — RoAura 3.7.0

- [v3.7.0](https://github.com/alerion08/RoAura/releases/tag/v3.7.0) was published from main commit `032eda29fe092addb55b5c5d8138d5e67970b71f` after PR #25. Start subsequent work from current `main`.
- Shipped Gold Goblin loot lists and their tracker, Ragnarok+ quest guides and Hunting Quest filters, the offline skill icon picker, overlay import/export and layout controls, and database favorites changes.
- [Windows publication run](https://github.com/alerion08/RoAura/actions/runs/45871745080) passed logic and ToC tests, native startup and input checks, portable and installer builds, silent install and package verification. The release contains the portable ZIP, Setup EXE and SHA256SUMS.txt.
- Manual gameplay checks remain for simultaneous loot tracker cards, live visibility and completion color, quest-to-database navigation and Ragnarok+ Steal capture.

## Previous published baseline — RoAura 3.6.0

- [v3.6.0](https://github.com/alerion08/RoAura/releases/tag/v3.6.0) was published from main commit `8849c4e2ca9be45c332ee327131e6b2c88f00075` after PRs #20–#23. Start subsequent work from current `main`.
- Shipped Ragnarok+ catalog downloads, market search and watches, farming tools, Gold Goblin history improvements, and countdown and overlay controls.
- [Windows publication run](https://github.com/alerion08/RoAura/actions/runs/45060245412) passed 433 tests, eight ToC checks, native startup and input checks, portable and installer builds, installation verification and package validation. The public release has the portable ZIP, Setup EXE and checksum manifest.
- The owner confirmed Ragnarok+ catalog download in the Windows test build. Live market authentication, character and EXP tracking, and in-game overlay behavior remain manual regression checks on the released package.

## Ragnarok+ loot-source diagnostics

- Branch `integration/ragnarokplus-loot-diagnostics` adds a DEV-only, opt-in trace for manual Steal, auto-Steal and ground pickup. Launch with `--diagnose-loot-source` and select Ragnarok+.
- Search the DEV debug log for `LOOT SOURCE DIAG`. The trace records bounded packet-candidate metadata around inventory additions. A guessed boundary can be a false match. The trace does not classify loot or change Gold Goblin totals.
- Live validation: isolate auto-Steal, manual Steal and ground pickup, then acquire the same item via Steal and pickup in quick succession.

## Ragnarok+ Steal tracking

- The loot-source development branch matches a successful Steal result, skill 50, immediately after the inventory add and status update on the same Ragnarok+ stream. Manual and automatic Steal shared this sequence in six observed samples. The setting in Statistics → Appearance → General settings is off by default.
- Confirmed Steal rewards display `[S]`. Gold Goblin shows distinct quantities and accounted loot value in the details of saved sessions with stolen loot. Old or unclassified loot contributes to regular loot.
- Manual acceptance on Ragnarok+ is pending. Test manual and automatic Steal, an ordinary pickup of the same item, changing prices, and reopening both current and saved sessions.

## Selected RoAura ideas

- RA-103 compares best market prices by item variant, mode and offer side. RA-156 shows the value and share of stolen loot in saved sessions.
- Layout mode gets a per-panel visibility toggle, movement lock and front/back actions (RA-309, RA-311). Quest overlay ordering uses its own window above or below the ordinary overlay surface.
- The Gold Goblin session, rules and history tables retain manually resized columns and freeze their first identity column (RA-485, RA-487).

## Equipment, effects and timer presentation

- Equipment group numbers can opt into a shared icon size, gap and horizontal or vertical layout. Existing individual layouts remain in use until a shared layout is saved. Group 0 is ungrouped.
- Effect groups can configure the icon panel and notification directions independently. Cooldown layout applies on a changed direction when the selector closes or from the Apply button.
- Timer rows and minimap headings have separate icon, monster name and map controls. The countdown and map marker remain visible with their respective surfaces.

## Overlay import and export

- Cooldowns, Effects, Equipment and Reminders can export their configured entries and group settings to a versioned JSON package. Import appends copies with new overlay IDs and remaps conflicting group numbers. Embedded images travel with the package. Local sound paths still refer to local files.
## Timer, Gold Goblin and equipment layout polish

- Timer rows start with their ordinal number even when the icon, monster name or map is hidden.
- Gold Goblin uses compact session controls in the upper-right corner and compact totals. Add sits at the bottom left of the loot editor and Delete sits at the bottom right. Drag the divider on the editor’s left edge to resize it.
- Equipment can place its text over the icon with an independently adjustable dark fill. It can also show an icon from the active local catalog by Item ID. When a catalog sprite is unavailable, the manually selected icon is used if present.
- Pending Windows validation of the divider, timer display combinations and catalog images in the equipment list, preview and overlay.

## Offline skill icon picker and equipment alignment

- The bundled iRO Wiki catalog supplies 1,126 icons and 80 job trees. Cooldowns, effects and reminders can search the catalog by English name, code or exact catalog ID. The search opens empty. Job name search and independent Rebirth and Renewal filters apply to the catalog and profession list. The chosen icon is stored with the overlay entry.
- Horizontal equipment groups top-align their items so an icon with overlay text stops at the icon's edge beside an item with a caption underneath.

## Gold Goblin and database controls

- Gold Goblin matches Statistics session controls and supports excluding the selected item without replacing its price source.
- Database search modes use section tabs. The star inside the card’s top-right corner opens a themed, color-coded checklist contained in the card window. Create new opens a themed dialog and bookmarks the current card in the new list. List management remains available from Favorites.
- The icon picker opens profession choices from the whole field and filters them without rewriting the editable query.
- The original 2026-11-22 Ragnarok+ archive had 478 monsters with no HP or attack values. The current collector takes identity and experience from the index and exports drops and spawns from each card, but only uses Combat Stats as a page readiness signal. The UI marks missing combat data. The 2026-12-01 collector snapshot resolved that gap in the downloadable catalog.

## Refreshed quest snapshot and equipment icon picker

- The Windows validation and release workflows pin both quest SQLite files to research commit `e4e6b8ac21c92bc86017ac8385d8b22d200a3f88`. It contains 216 quests (100 fully localized semantic guides). Pending entries remain subject to the existing reader rules. Fact notes without a reviewed Russian translation use their original text.
- Equipment offers item icons from the active local item database and skill icons from the offline skill catalog. Picking an icon stores it on the entry and preserves the configured equipment Item ID. Existing database-linked icon settings remain readable.

## Ragnarok+ quests and tracker background

- The bundled Ragnarok+ snapshot was exported from the supplied SQLite and contains 122 regular quests and 178 Hunting Quests. Quest keys are namespaced by source. The catalog hides Hunting Quests until their checkbox is selected, and supports faction (including All Clan) and listed base reputation filters. Hunting instructions display only kill objectives. Explicit final reward-only summaries are shown in the rewards tab.
- Required-item links use only explicit collector `bring` records. Item and monster links from Ragnarok+ guides use explicit source IDs and resolve against the active Ragnarok+ item and monster databases.
- The tracker preview and overlay have padded, rounded backgrounds with independent color, opacity and common/per-card mode. Database and quest links preserve the origin view and reading position when returning. The separate weekly snapshot and offline image blobs are outside this package.

## Quest materials, map pins and pickup colors

- ROQuestie shows a quest-wide materials summary that preserves alternatives and known counts by stage. Exact IDs and uniquely matching names link to the database using text links.
- Ragnarok+ minimaps use the collector's original pin positions. Hunting reputation choices reflect the current faction, title search and level.
- Statistics assigns quest-required Ragnarok+ pickups a configurable notification color. Manually wanted items keep their higher-priority color.
- The tracker skips redundant native geometry and clip changes, rebuilds for actual tracker changes, and insets the action buttons.

## Loot lists and tracker

- Gold Goblin has server-scoped loot lists. Pickups advance each active matching row from the time the row is added, independently of farming-session resets or pause. Goal, progress and tracker visibility persist. Legacy wanted-item settings remain readable without generating a loot list.
- Database cards add/remove items through a checklist and can create a list. Gold Goblin remembers both workspace splitters and table column widths. The tracker has its own geometry, text and background options, participates in the overlay layout editor, and renders separate rounded cards for visible lists. The loot-list table supports manual progress edits and a per-item tracker checkbox and a live completion color. The overlay wraps separate titled cards within the game client. ROQuestie imports all identifiable materials into a persistent list for the selected quest and enables its tracker card.
- Quest-loot notifications can show the optional `[Q]` prefix. With Hunting Quests checked, the quest catalog shows only hunts even when Ragnarok+ is also checked.

## Previous published baseline — RoAura 3.5.0

- [v3.5.0](https://github.com/alerion08/RoAura/releases/tag/v3.5.0) was published on 2026-11-08 from main commit `32af7d606459039ad105bbbd5bcb5c6bd518cf36` through PR #17. The owner accepted combined development commit `ddcf2b56` before authorizing publication.
- Shipped: regular monster and MVP timers, up to 12 restart hotkeys, Base/Job EXP bars, the MuhRO packet profile, five offline video guides, effect-panel selection, concise capture status, CID recovery and legacy EXP support.
- [Windows publication run 42468295372](https://github.com/alerion08/RoAura/actions/runs/42468295372) passed 420 tests, eight ToC checks, native startup/input, portable and installer builds, silent installation, installed data/guide/sprite hash comparison, and clean package validation.
- Verified GitHub release asset digests:
  - [RoAura-3.5.0-portable.zip](https://github.com/alerion08/RoAura/releases/download/v3.5.0/RoAura-3.5.0-portable.zip): `b0f4982ccb9b4636e1805775c89988f35a0b1393f07734f1b49dfd865d77c72d`
  - [RoAura-3.5.0-Setup.exe](https://github.com/alerion08/RoAura/releases/download/v3.5.0/RoAura-3.5.0-Setup.exe): `388b5eb534fe52050a49113924baebccc5326d954fd1fa89e158f6f4bf717938`
  - [SHA256SUMS.txt](https://github.com/alerion08/RoAura/releases/download/v3.5.0/SHA256SUMS.txt): `89ecd82775ea9b7ad94c7694e7d633077680aae6510ca3e9be9a6c60379bfa47`
- Start subsequent development from current `main`. The combined development and release branches are historical sources for PR #17.
- Live acceptance covers the owner's tested setup. Unverified server/client variants, mixed DPI, fullscreen and multiple simultaneous clients remain manual checks. Release settings use RoAura and development settings use RoAura-Dev.

## Ragnarok+ integration development

- Roadmap 201 adds an item-card quantity field and total weight for items with catalogued unit weight. The calculation uses the selected server’s item data. Windows interaction checks remain pending.
- Roadmap 211 adds optional, inclusive monster-level bounds to map search. A map matches when at least one catalogued spawn is in range. Windows interaction checks remain pending.
- Roadmap 221–222 adds market quantity by price and best-price quantity for sale and buy orders. Offers for different item variants and game modes are shown separately. Windows interaction checks remain pending.
- Roadmap 251, 252, 259 and 260 add Gold Goblin history filters by local start date and loot, visible-session totals and a best session by net income or Base/Job EXP per active hour. Windows interaction checks remain pending.
- Roadmap 255 and 257 add a zero-value filter to current and saved loot, and a read-only comparison of saved and current pricing sources and manual prices.
- Roadmap 263 adds an optional effect countdown color and threshold independent of the expiration glow.
- Roadmap 303–306, 308, 311 and 314 expand database queries, recent cards and estimated drop value. Roadmap 331, 335 and 348 add market lot totals, optional compact prices and weekly observation medians. Roadmap 381, 393, 395–398 and 400 expand session valuation, comparison, tags and filters. Roadmap 427, 428, 430 and 481 add cooldown display controls, effect recovery and wanted loot from active quests.

- Branch: `feature/ragnarok-plus`, based on the 3.5.0 main baseline. The profile uses standard packet tracking and recognizes the `RagnarokPlus` executable.
- Ragnarok+ can display live rewards after observing the player AID on the map connection. Per-character statistics require a CID from the map login. Unrecognized-login diagnostics record the opcode, first TCP payload length and ports once per flow so they can be compared with the AID observation. Validate CID, Base/Job EXP and session isolation with two characters before accepting a new login layout.
- The `feature/catalog-download` branch adds on-demand Ragnarok+ catalog installation from a GitHub manifest and release asset. The bundled catalog is a starter snapshot. Targeted market refresh for watch rules and Gold Goblin uses its existing login flow. The catalog asset and manifest are published. The owner confirmed download in RoAura on Windows. See [Ragnarok+ data integration](RAGNAROK_PLUS_DATA.md).

- The catalog development workspace also includes manual consumable expenses and comparison of two Gold Goblin sessions, and five-minute EXP/Zeny charts (roadmap 76, 78 and 80). Windows interaction checks are pending.

- Ragnarok+ development adds independent buy and sell watches with separate thresholds, deduplication and history labels (roadmap 44). Live signed-in checks are pending.

- Appearance settings include live table density with Compact, Standard and Spacious options (roadmap 90). Windows layout checks are pending.

- Interface layout development adds undo for overlay moves and quest panel scale changes (roadmap 89). In-game toolbar interaction remains a Windows check.

- The layout editor adds an optional 20-DIP grid, snapping and client-edge/center alignment (roadmap 84). Windows interaction checks are pending.

- Layout mode adds quick sizing for the selected overlay with live preview and undo (roadmap 88). In-game validation is pending.

- Map details include farm planning with expected drops and cached market/NPC valuation (roadmap 97). Windows interface validation is pending.

## Combined development feedback — 2026-11-08

- The Statistics and Gold Goblin tutorial buttons share “How does it work?”. Statistics session actions keep their regular height. Adding an effect by name assigns and enables it on the selected panel.
- Packet capture shows a concise status; the adapter and filter details remain in the debug log.
- Base/Job levels can be seeded from a supported character-selection roster on an owned connection, matched by process and CID when the map session starts. Subsequent level updates preserve or reset each observed level clock independently. Re-enter character selection for the initial snapshot. Live server/client coverage remains manual.

## Combined development baseline — 2026-11-08

- Continue combined development from `integration/current-dev`. It combines MuhRO packet support, mixed monster timers and numbered restart shortcuts, all five offline video guides, Base/Job EXP bars, and CID recovery with legacy EXP support. It retains the released quest database snapshots and the separate RoAura-Dev application data directory.
- Windows development CI exercises the combined source and produces a portable build. Live Ragnarok/Npcap relogs, timer interaction, and EXP display still require manual acceptance.

## Active development — three Effects video guides, 2026-11-05

- On `integration/effects-video-guides`, the Effects workspace bundles the updated add-effect video plus guides for effect settings and active effect panels. The same localized popup plays each offline. Build and installer rules include all three approved, silent MP4s.
- The Windows startup probe checks the expected video and playback for each help button. Manual Windows review covers layout, keyboard opening/closing, and playback at the user's DPI.

## Active development — effect tracking tutorial, 2026-11-05

- Continues `feature/muhro-packet-support`. The Effects list opens the approved six-step tutorial from a clickable hint. The window plays the bundled 12-second H.264 MP4 on a loop and releases it when closed. The MP4 is included in build, portable and installer payloads.
- [Windows development run 135, attempt 2](https://github.com/alerion08/RoAura/actions/runs/42042386365/attempts/2) passed 409 tests, startup/input and portable checks on `8dff7037`. The new startup probe verified that the Effects button opens the owned window and the bundled MP4 plays. Attempt 1 passed this probe and hit the previously recorded coordinate-toast expiry timeout in ROQuestie.
- Portable `RoAura-Dev-3.4.0-8dff7037-portable.zip`, SHA256 `935f744738ab9d2ca47901120e0036f28b5c58b6c242c59f7cd209d69043bc78`. The video inside the ZIP matches the approved clip byte for byte. The installer includes the same published file; the installer was not executed in this portable run.

## Active development — timer form usability and ROQuestie beta badge, 2026-11-05

- Continues `feature/muhro-packet-support`. Shared non-editable dropdowns open from the field body and arrow. The timer form uses one height-aware scrollbar for the form fields and location cards. The Quests navigation entry and ROQuestie settings header show BETA.
- [Windows development run 134](https://github.com/alerion08/RoAura/actions/runs/42000698787) passed all 409 tests, native startup and portable verification on `6919c1d7`. The probe opens the timer category with real mouse input, verifies the last location fits in the short viewport at the end of scrolling, exercises WPF wheel routing and verifies the scrollbar disappears when the taller window fits all cards. Real-client acceptance remains manual.
- Portable `RoAura-Dev-3.4.0-6919c1d7-portable.zip`, SHA256 `de6d47fa1d7f0c90ba89211e230e1a0213f29c2b093ac59fe638213f7bad9c40`.

## Active development — shared monster timers and panel appearance, 2026-11-05

- Continues the numbered timer work on `feature/muhro-packet-support`. The app and in-game creation use the same MVP/Monsters category and search. Category, monster ID and chosen location are saved per timer. Both categories share full list numbering and the existing 1–12 shortcuts.
- Timer entries use the existing SpringRO/ToC database snapshots. For RTM's MVP-only catalog, ordinary entries use SpringRO as a reference; generic profiles also identify reference locations in the form. No MuhRO-specific spawn table is included.
- The Windows package includes 1,437 local sprites and 352 catalog minimaps. A compact map-code badge replaces the magnifier; the whole row still opens the minimap and marker. The in-game panel and its settings preview share independent background (visibility/color/opacity) and border (visibility/color/thickness) settings.
- Tested source `694f57c7dd90b8bac759e3daf541787e809c6688`. [Windows development run 131](https://github.com/alerion08/RoAura/actions/runs/41993544078) passed all 409 tests, eight ToC importer checks, native startup/input, bundled art and portable validation. The native probe checks regular monster selection, local Poring art and `pay_fild04`, the saved category/map/number, passive map hover and live panel style. Real-client acceptance remains manual.
- Portable `RoAura-Dev-3.4.0-694f57c7-portable.zip`, SHA256 `b0b94c477234c4f9d62d7bec6001682d8045fe5e4054db6a6640c9668aad5880`.


## Active development — numbered MVP restart shortcuts and generic statistics, 2026-11-05

- Continuing `feature/muhro-packet-support` from `2fad8d2`; the owner confirmed the MuhRO packet candidate works. This accepted branch is retained so the new work includes those fixes. Stable main/version/release remain 3.4.0; no merge/tag/publication is part of this task.
- The previous Windows development run [124](https://github.com/alerion08/RoAura/actions/runs/41862181503) has now completed successfully, including full Windows tests, native startup/input, resources and isolated portable packaging. The earlier queued record below describes the handoff on November 4.
- Timers show one-based numbers in both application list and overlay. Numbers use complete current-profile list order, including stopped/disabled timers; completion/visibility never retargets a shortcut. Deleting/reordering rows updates numbers; timer count is not limited to twelve.
- Settings → Hotkeys → MVP Timers exposes twelve optional restart chords (all None by default). Existing actions keep priority; duplicated indexed chords are inactive and the common conflict warning includes them. Settings/presets retain the bindings without a schema/version bump.
- A numbered shortcut opens an independent restart draft with the same ID/name/MVP/interval/location/sound settings, a cleared marker and the complete keypress timestamp. Confirmation updates the same timer object; cancel/repeated shortcut does not commit. Midnight and time spent marking cannot shift the original timestamp. Different-slot presses switch drafts; server/client/preset changes close the form, and removed targets cannot be recreated by confirmation.
- Statistics navigation, reward notifications and rate HUD now depend on packet availability rather than server databases, including MuhRO and Other. Manual MVP timers likewise work without a server catalog gate; database/market availability remains server-specific. Existing selected reference catalogs and timer collections are retained; no MuhRO database or automatic data migration is introduced.
- Implementation: `c96f7f3`, layout-regression update `3309f16`, deferred selection fix/final tested source `4d15d2b007cf57bccf6efeff9f958933129bb8dc`. WPF's initial selection binding cannot overwrite a populated restart draft. [Windows development run 127](https://github.com/alerion08/RoAura/actions/runs/41964880912) succeeded: all 408 tests, ToC catalog/importer, 53 offline maps, native startup/input (including slots 1/12, modifiers, independent draft/cancel, marker/confirm, unchanged identity and keypress time), RU/EN/resources and isolated portable/package privacy checks. Local cross-compilation and XAML/localization checks also passed.
- Windows-built artifact: `RoAura-Dev-3.4.0-4d15d2b0-portable.zip`, SHA256 `df5d85b1782474dc634a190d95a1a29412156b3e0c37a6e5563ed2ebe45897db`. Uses existing isolated RoAura-Dev storage identity; stable release unchanged. Real Ragnarok hotkeys, fullscreen/mixed DPI and live MuhRO statistics remain manual acceptance.

## Active development — MuhRO packet support, 2026-11-04

- Branch `feature/muhro-packet-support`, based on current main `64f6b20`. Published 3.4.0, main, version metadata and released assets are unchanged. No merge/tag/release is authorized by this task.
- Explicit MuhRO server selection uses direct standard status packets; it never creates the SpringRO memory bridge or enables its skill-specific Hiding fallback. Selecting MuhRO appends `Muh` to allowed process names without replacing custom entries. Character keys are separated from SpringRO; historical mislabelled records are not migrated automatically. Server databases/market are not claimed or added in this packet-only iteration.
- Equipment cache and pending acknowledgements are scoped to one TCP lifetime and cleared on stream reset. UI/learning events retain source and receipt time. Missing Item ID reaches the learning status message without changing equipment; later inventory cannot teach a newly armed window from an older action. Index reuse cannot override a different full fingerprint.
- Automatic connection discovery excludes HTTP/HTTPS candidates and prefers the selected game-window PID while allowing loopback. Manual address/port settings remain available for routes using these ports. Learning emits at most 64 metadata-only records per 20-second window in both build identities.
- Evidence: private user log contains 16 consistent own Enchant Poison pairs (Status 6 / Skill 138 / 165000 ms), a 35-entry 68-byte inventory list, then unresolved equip ACKs after restart without a new inventory list. The analyzed Muh.exe has standard dispatch/layouts for the status, skill, cooldown and equipment families. No private log, EXE or actor identifiers are committed.
- Implementation commit: `9d3965b0380bddec9c6cb5aef594601461974930`. Local cross-compilation of Windows app/test projects passed (0 errors), along with eight Python catalog tests, XAML/XML, YAML and localization checks. Nine core checks executed successfully through a temporary net8 runner against the compiled assemblies (status timeline, skill/post-delay, missing inventory, connection/reset isolation, 35-item fragmentation, opaque attack body, discovery, bounded diagnostics and process aliases). WPF serialization/UI checks were excluded from this Linux runner, not claimed as passed.
- [Windows development run 124](https://github.com/alerion08/RoAura/actions/runs/41862181503) remains queued for a runner at handoff. Full `dotnet test` and native startup/build-script validation are blocked on that queue; no Windows/gameplay acceptance is claimed.
- A local isolated candidate was cross-published for win-x64 using the development publish flags. PE64/version 3.4.0.0, RoAura-Dev storage/mutex markers, ZIP integrity, absence of private data, both pinned quest DBs and all 53 maps were verified. Data payload was copied from the verified published 3.4.0 ZIP (SHA256 `5e8aa0bbbffeec1e9545cc6db202a893fd7a12f47bd4d2f4f15def0a66164663`), with no moving research snapshot. This fallback package has not executed Windows native smoke.
- Local candidate `RoAura-Dev-3.4.0-muhro-9d3965b-portable.zip`: SHA256 `587228ae71a48652e43bfd5ee1c1130570c6e03ecc3df907121e75ba94ca5681`. Separate Dev settings; no automatic stable-data import. See the MuhRO acceptance section in REGRESSION_CHECKLIST.md. Live status start/removal, damaging skills, relog and multiple clients remain manual acceptance.


## Historical published baseline — RoAura 3.4.0 (2026-11-04)

- Stable release: **RoAura 3.4.0**, [v3.4.0](https://github.com/alerion08/RoAura/releases/tag/v3.4.0), published after the owner's explicit “публикуй” approval. This current summary supersedes the dated development/preparation history below.
- Released/tagged application commit: `8bceb8c81c6530af4a634d09d53321b9b4953e22` on main, merged through PR #12. Annotated tag v3.4.0 resolves to that commit. Subsequent documentation-only commits do not change the released binaries.
- Shipped: shared character farming Start/Pause/complete Reset, optional Total B.XP/Total J.XP, sliding reward aggregation, Gold Goblin exclusions and local pickup-price session history, silent existing-market-offer baseline/all-item history, offline MVP maps/kill markers/in-game add form, full-row minimap hover, arbitrary/unassigned hotkeys, group/section interface layout mode, character-manager removal and theme/table/layout refinements. The pinned quest/data snapshots are unchanged by release preparation.
- [Main publication workflow 41827714651](https://github.com/alerion08/RoAura/actions/runs/41827714651) **SUCCESS**, attempt 1: 382 tests, zero failures/skips; eight ToC checks, RU/EN/version/resources, native input/startup, portable/installer, silent installation, installed database and clean-payload checks. Tag creation and GitHub Release publication succeeded.
- Public assets: [RoAura-3.4.0-portable.zip](https://github.com/alerion08/RoAura/releases/download/v3.4.0/RoAura-3.4.0-portable.zip), [RoAura-3.4.0-Setup.exe](https://github.com/alerion08/RoAura/releases/download/v3.4.0/RoAura-3.4.0-Setup.exe), [SHA256SUMS.txt](https://github.com/alerion08/RoAura/releases/download/v3.4.0/SHA256SUMS.txt). All are uploaded; public GitHub asset digests exactly match the audited workflow bytes and checksum manifest.
- Published portable SHA256: `5e8aa0bbbffeec1e9545cc6db202a893fd7a12f47bd4d2f4f15def0a66164663`; Setup SHA256: `79d6c356ccf76d5a1d3cf7441a285c26a373cb472520919a45f8cd4c72af3863`; checksum-manifest SHA256: `42f7829a7f726138da0f4a4c597b7a8dc851909c2710337688dec2155a1abb05`.
- Downloaded release-build audit: application and Setup primary PE FileVersion/ProductVersion 3.4.0.0; all five packaged Markdown headings at 3.4.0; 53 minimaps; no private settings, runtime histories, profiles/recovery or probe data in the portable. These are the published-asset hashes, not the earlier PR candidate hashes.
- The owner accepted development 121 in the tested scenario. Protected/fullscreen variations, physical mixed-monitor DPI changes, live client/character changes while dragging, multiple clients and long sessions remain environment-specific manual coverage; automation does not establish them.
- Stable release storage remains RoAura; development storage remains separate RoAura-Dev. No automatic development-data import occurs. Existing stable settings/presets/local histories are not included in or replaced by the packages.
- Next task starts from current main. PR #12 / feature/farming-sessions-mvp-tools is merged; research/quest-database remains independent and its moving head must not silently replace the released snapshots. This publication record is delivered to main through a docs-only PR/merge using [skip ci], without a version bump, new tag or asset replacement.

## Statistics EXP bars — development

- Branch `feature/statistics-exp-bars` adds an opt-in Base EXP overlay with a separate Job EXP switch and shared width, height and game-relative position. Level observations are kept per identified character. Live level updates and placement still require in-game verification.

## Character statistics capture recovery — development

- Branch `fix/character-statistics-capture` starts from stable 3.4.0 source. Automatic discovery can carry a fresh standard map login across an endpoint change when the first outbound TCP payload and current game process ownership agree. Ambiguous or closed flows are excluded. The reward parser also recognizes legacy signed 32-bit EXP packets.
- Statistics and Gold Goblin now have offline video guides in their section headers. The Gold Goblin guide uses the overview edit. Both videos use the existing WPF tutorial player and are included in portable and installer payloads.
- Live Windows/Npcap verification remains pending for real relogs with proxy/VPN endpoint changes and multiple clients. Clients with unknown login formats still need a targeted trace.

## Historical 3.4.0 release preparation — 2026-11-04

- Owner accepted development 121 with “всё работает” and requested a release version. Preparing 3.4.0 in `feature/farming-sessions-mvp-tools` / PR #12 from `8f41a12217624d13976a9ebc8b3dd35ce9014d70`; functional code matches accepted `ba6b96986eb4a2ab3d11ff36c2cd84dbcce3dba1`.
- Version/assembly/file metadata and `app.manifest` are synchronized to 3.4.0. Final RU/EN release notes, README, both language guides and the generic GUIDE.md index consolidate the accepted session/history/market/MVP/layout/hotkey behavior. No new gameplay functionality or research-data update is included in release preparation.
- At preparation time, stable was 3.3.0 on `57bfbdfad3e3b4dbb4d3ff6b6f4c86742b334b60`. The owner subsequently approved publication; PR #12 was merged and 3.4.0 was published. Current release evidence is recorded above.
- Release candidate `e1603d8bff4e29a361834ed8b9f778f50d88127d` passed [Windows release validation 41814328248](https://github.com/alerion08/RoAura/actions/runs/41814328248): 382 tests (zero failures/skips), eight ToC checks, RU/EN/version/resource validation, native input/startup, portable/installer, silent installation and installed payload/clean distribution checks. [Development validation 41814318070](https://github.com/alerion08/RoAura/actions/runs/41814318070) also passed. Installer attempt 2 passed after the previously recorded unrelated ROQuestie coordinate-toast expiry timeout on attempt 1; no code changed between attempts. Publication steps skipped.
- Release artifacts were built from synthetic PR merge `cd73e6af9735b50b62993f6f2b84bee797a63ae8`, whose parents are stable main `57bfbdfad3e3b4dbb4d3ff6b6f4c86742b334b60` and candidate `e1603d8bff4e29a361834ed8b9f778f50d88127d`; its tree exactly matches the candidate. This is a normal release build, not the isolated development identity.
- [3.4.0 portable candidate](https://github.com/alerion08/RoAura/actions/runs/41814328248/artifacts/13313793354), inner ZIP SHA256 `7b25000e5d4de5e25cb22fafa477ed01303ce4ac9ff59b7ffa30170f8aa378ed`; [3.4.0 installer candidate](https://github.com/alerion08/RoAura/actions/runs/41814328248/artifacts/13314356640), EXE SHA256 `c2a933577ab607ee34768e55d0ecc1f58a593dcdf45e71323c465f3564c5f4d2`. Both archives include matching SHA256SUMS.txt. Primary PE version resources in RoAura.exe and Setup confirm FileVersion/ProductVersion 3.4.0.0. Portable audit confirms all 53 maps, no private/runtime files, and matching 3.4.0 headings in all five packaged Markdown files, including GUIDE.md.
- This candidate was later published through PR #12 after owner approval. Candidate hashes below/above in this historical preparation block differ from the actual published-asset hashes in the current summary.
- Release and development storage are intentionally separate (`RoAura` / `RoAura-Dev`); there is no automatic development-data migration. Existing stable settings, presets and local histories are not shipped or replaced.
- Owner acceptance covers the tested scenario; physical mixed-DPI changes, protected/fullscreen variants, live client/character switching while dragging and prolonged/multiple-client sessions remain environment-specific manual coverage, not an automated or owner-confirmed claim.

Earlier dated sections below describe development history; their “not published”/prior-build statements apply to those snapshots.

## Interface layout mode and easier MVP hover — 2026-11-04

- Continuing draft PR #12 from `b1cb6cfc80dc9025c02ff84adc55c6705078c724`; stable main/version/public release are unchanged.
- MVP maps again open over the entire timer row (name, retained magnifier, countdown and spaces); leaving the row closes the passive preview. This supersedes the magnifier-only target in development 119.
- A new Interface layout mode hotkey defaults to None in Settings → Hotkeys → General. Existing bindings keep priority on conflicts. Repeated hotkey or the configured Finish movement key saves positions and exits without opening Settings. F8 exits and opens Settings; F9 exits and hides overlays.
- Small nonactivating grip windows move whole groups for cooldowns, effect notifications, buff panels, reminders, equipment, statistics and reward notifications; market notifications, MVP and ROQuestie use section targets. Passive labels identify section/group (including custom cooldown names). Ungrouped entries form one section bucket, never per-item grips. Disabled members in an enabled group retain their relative offsets; foreign character scopes do not move.
- Temporary previews expose inactive notifications and the MVP/quest panels. Existing visibility preferences, cooldown/status/session state and normal notification data are preserved; preview state is excluded from settings/presets. Opening the mode never rewrites coordinates. Group movement uses a common bounded delta in game DIPs; off-screen positions are recovered only on an actual drag.
- Labels and the ordinary overlay remain click-through; only the small grip HWNDs accept mouse input. Alt-Tab/minimize hides handles and releases capture. Client/character/server changes end editing; main-window/preset/shutdown paths dispose temporary surfaces and restore saved visibility preferences.
- Verified code `ba6b96986eb4a2ab3d11ff36c2cd84dbcce3dba1`: [Windows development 121](https://github.com/alerion08/RoAura/actions/runs/41809493268) passed 382 tests (zero failures/skips), eight ToC checks, RU/EN/resource/version validation, native input/startup and clean portable checks. Geometry tests cover common bounded movement at 100/125/150% scale, disabled members, packet/server/character scope filtering, no coordinate writes on entry, hotkey priority and transient preview serialization.
- Native cross-process validation passed full-row MVP hover (name, retained icon and time), map close/focus, exact layout hotkey modifiers, passive label click-through, whole-group drag including disabled members, independent groups, repeated-key and Finish-key exit, focus retention and preview cleanup. Actual layout-mode and map/marker rasters were inspected. Existing Print Screen and placement probes remain passing. The isolated probe enables packet-only UI controls with synthetic models while capture startup remains disabled.
- [Development portable 121](https://github.com/alerion08/RoAura/actions/runs/41809493268/artifacts/13311218964), inner ZIP SHA256 `ec6e240ecd35c4e480aac4de4c94463ca16bb87254089435547fba8d9ee250fc`; all 53 minimaps bundled and no private/runtime data in payload.
- [Installer validation](https://github.com/alerion08/RoAura/actions/runs/41809501092) passed on the same code, including silent installation, installed database and clean distribution checks. Tag/release steps skipped.
- Remaining manual acceptance: actual Ragnarok/protected/fullscreen clients, physical mixed-monitor DPI changes, real client/character switching while dragging and long sessions. Native probes and simulated geometry do not establish these results. Version 3.3.0, main and public release remain unchanged.

## Shared session controls and interface adjustments — 2026-11-04

- Continuing PR #12 from `80c3e77fd92a726985dc4eb91e070bf572da379f`.
- Statistics and Gold Goblin share Start/Reset handlers and a single session boundary: session EXP, loot/editable valuation rows, Zeny, active time, pause and transient reward notifications clear together. Completed receipt-price history, lifetime totals and character level progress are retained. Start runs the clock immediately; Reset waits for the next experience gain, as before.
- Start session has a configurable hotkey, initially None. Hotkeys are grouped into General, Statistics/Gold Goblin, MVP Timers, Database and ROQuestie; unassigned actions do not conflict or disable unrelated actions.
- Gold Goblin calculation settings can exclude direct positive Zeny balance changes from Zeny Total/h while retaining raw balance tracking/history and optional loot valuation. The application cannot distinguish trades from NPC sales in an absolute-balance packet; this option excludes all direct Zeny income.
- Shared table-cell content and headers center vertically without changing horizontal alignment. Settings opens Basic first, then Appearance. Only the magnifier immediately after an MVP name opens the passive minimap preview.
- Manual session boundaries retain the accepted live balance, so the next Zeny gain is counted; reconnect/suspend still establish a fresh baseline.
- Verified code `f680a488b7a6e6b9b7051c6cd6faf01937fc1c90`: [Windows development 119](https://github.com/alerion08/RoAura/actions/runs/41802211067) passed 376 tests (zero failures/skips), eight ToC checks, resource validation, offline map decoding, native input/startup and clean portable checks. Shared Start/Reset and balance continuity, direct-income combinations, hotkey conflicts/unassignment and single/wrapped table geometry are covered.
- Native cross-process checks passed: only magnifier hover opens the map, leaving the icon closes it, focus remains in the game; the Start chord requires exact modifiers and stops after None. The actual row/map rasters were inspected; the map and marker appear beside the timer panel. Existing native Print Screen and movement checks remain passing.
- [Portable development 119](https://github.com/alerion08/RoAura/actions/runs/41802211067/artifacts/13307874252), inner ZIP SHA256 `d050ec179d7cdf2f79673202961d80057ea23e8e6ecb89008fc8590955d4c745`.
- [Installer validation, attempt 2](https://github.com/alerion08/RoAura/actions/runs/41802217842/attempts/2) passed packaging, silent installation, installed database and clean-payload checks. Attempt 1 hit the previously recorded unrelated ROQuestie coordinate-toast expiry timeout; rerun passed without a code change. Tag/release steps skipped.
- Remaining manual acceptance: actual Ragnarok session Start/Reset across relog, trade/NPC income exclusion, protected/fullscreen clients, broad main-window resizing/clicks, mixed DPI and multiple clients. Automated native probes do not establish these gameplay results. Version 3.3.0, main and public assets remain unchanged.

## MVP location panel layout — 2026-11-04

- Continuing PR #12 from `017ef1089b27dac5d25a1d37ee23823ad16b5eb8`.
- The application's timer editor shows compact selectable location cards on the left and the marker minimap on the right in the same block. The image scales down with the available width; long card names wrap.
- Verified code `7be636a5ea1e9ac4cab38bee5be053da97cf2a2c`: [development run 41793270258](https://github.com/alerion08/RoAura/actions/runs/41793270258) passed 368 tests (zero failures/skips), eight ToC checks, resource validation, offline map decoding, native input/startup smoke and clean portable checks.
- Light/dark rasters of the actual Location block were inspected with a selected second location and a visible marker. CI requests normal/minimum window dimensions, but its 1024×720 work area constrains the resulting layout; captures therefore establish the compact layout in both themes. Location/marker selection in these captures is programmatic. Direct mouse clicks and broader resizing of the main window remain manual acceptance; existing in-game input checks still pass.
- [Portable development 116](https://github.com/alerion08/RoAura/actions/runs/41793270258/artifacts/13305255195), inner ZIP SHA256 `550ab9583a8983b0639d644a8485f210e4072198d200611e3407c334559ea8cc`.
- [PR installer run 41793277276, attempt 2](https://github.com/alerion08/RoAura/actions/runs/41793277276/attempts/2) passed packaging, silent installed payload and clean-distribution checks. Attempt 1 hit an unrelated ROQuestie coordinate-toast expiry timeout; rerun passed without a code change. Tag/release steps skipped.
- Version 3.3.0, main and the public release remain unchanged.


## MVP map/restart and tracking-history correction — 2026-11-03

- Continuing PR #12 from `30bec93c03b00c2e654cdbf614d898e434ca0c9b`.
- All supported catalog MVP minimaps are audited and bundled for offline first display. A shared async loader decodes complete frozen images, coalesces concurrent requests and retains a local cache for downloaded extras. Stale completions cannot replace a newly selected map; loading and unavailable states differ from the no-location hint, and failed loads can be retried.
- Catalog details select the first nonempty map code whenever an existing/new timer has no location. Explicit selections and markers remain intact.
- Restart always replaces the old countdown with a new interval from now; the saved kill-clock field cannot redirect Restart to the old kill. Editing a historical kill time uses its separate Apply time action.
- The Item column belongs to Database tracking history when showing all items (also with no selection); individual item history stays compact. The mistaken Gold Goblin session-summary Item column is removed; loot details retain names.
- Verified code `6e51e05e7588f42471913b8fb6c0b14fd486bbf1`: [development run 41662661959](https://github.com/alerion08/RoAura/actions/runs/41662661959) passed 368 tests (zero failures/skips), eight ToC checks, resource validation and native input/startup smoke. Native smoke decodes all 53 bundled maps with network access disabled in the loader, verifies the first map paints without clicking a location, and runs the actual Restart handler with an invalid old kill-clock draft.
- [PR build/installer 41662671848](https://github.com/alerion08/RoAura/actions/runs/41662671848) passed portable/installer packaging, installed database checks and clean-distribution checks. Tag and public release steps skipped.
- [Portable development 113](https://github.com/alerion08/RoAura/actions/runs/41662661959/artifacts/13241294494), inner ZIP SHA256 `e5307f98ab66a73398e2353cacf8a478ab46cc49409a393b36b12aa4538e86c5`. The downloaded portable was independently inspected: all 53 PNGs decode and match their per-file hashes; zero missing maps. Loaded MVP raster inspected. Map sources/provenance are included in Data/Minimaps/manifest.json and SOURCES.txt.
- Source builds can reproduce this payload with `python tools/prepare_mvp_minimaps.py` before `build-release.ps1`; both Windows workflows do this automatically.
- Real Ragnarok/fullscreen/mixed-DPI acceptance remains manual; version 3.3.0, main and public release unchanged.


## MVP form refinement — 2026-11-03

- Continuing PR #12 from `a7d7a559a938c8d5db7ac12f06ddfb58b866b0ba`; version/main/release unchanged.
- Rounded client form with a small drag grip. Explicit client-relative DIP position persists; follow no longer recenters a dragged form. Resize/DPI clamps display only.
- Search opens from its content area and focuses the text editor without automatic selection; typing keeps the whole draft/caret. An unconfirmed query cannot create the previously selected MVP.
- Selecting a new MVP chooses its first available map; explicit existing map choices and marks remain intact. The empty/loading/error map state is an inline bordered help card, with no permanent bottom hint or Clear marker button.
- Timer-panel placement retains topmost status while its own edit window has focus, exposes off-screen positions through a temporary render offset and changes saved coordinates only on explicit dragging.
- Every hotkey field has a visible clear button for None. Capture/clear preserve their two-way settings binding.
- Historical build 110 included a session-summary Item column; it is removed by the correction above.
- Verified code `cf4e87e145de8bb293ccd11dafc8938e86f50f82`: [development run 41636326233](https://github.com/alerion08/RoAura/actions/runs/41636326233) passed 364 tests (zero failures/skips), eight ToC checks, RU/EN resource checks, portable startup/native input smoke and clean-payload validation.
- Native input covers bound shortcut recording, visible unassign/reassign, content-click MVP dropdown opening, multi-character input without selection, automatic first-map choice, actual form drag with persistence beyond follow ticks, off-screen timer-panel preview/drag/finish, repeated-key close/create/cancel, exact-client focus restore and Print Screen passthrough. Rounded empty/loaded dark MVP rasters and the unassigned-hotkey raster were inspected.
- [PR build 41636334135](https://github.com/alerion08/RoAura/actions/runs/41636334135) also passed portable/installer, silent installed database payload and clean distribution checks; tag/release steps skipped.
- [Portable development 110](https://github.com/alerion08/RoAura/actions/runs/41636326233/artifacts/13229419937), inner portable SHA256 `e01a040701042dd5537152f2db1165a8c04707cd120a70e3d30738a53d46f2f2`.
- Actual Ragnarok, protected/fullscreen and mixed-DPI checks remain manual. Version 3.3.0, stable main and public release remain unchanged.

## Feedback iteration — interface and keyboard controls (2026-11-03)

- Continuing PR #12 on `feature/farming-sessions-mvp-tools`, based on `17afee228885c5b4564a3acb16eae6f2ac5f5738`. No version/main/release change.
- Respawn location cards are restored as selectable cards; in the compact MVP wizard they sit below Start immediately, with map editing on the right. The game form has no large header/native frame and its hotkey toggles it closed.
- Map hover placement uses the complete timer panel bounds and requires a disjoint position inside the client; it never cuts a hole in timer text.
- Market watch history has an explicit All history switch without changing the selected editor rule.
- Session History has one list. Open or row double-click opens a separate loot window, without receipt time columns. Character heading is localized correctly.
- Gold Goblin action row now contains exactly four controls after removing CSV; no child can flow under the dashboard.
- All nine hotkeys accept keyboard capture and modifier combinations. Shared chord parsing preserves legacy key strings; primary-key latches prevent repeat/foreground double toggles. Capture is suppressed until assignment keys are released. Screenshot/modifier forwarding remains in place.
- Character removal only removes manager metadata, preserves saved statistics/session history and remembers removal across discovery/presets. Existing character scopes never silently become all-character scopes.
- Reminder selection/progress colors use palette resources instead of hard-coded light fills.
- Verified code `88a43a460958d2b3769def8fd5b0ef355f485105`: [development run 41626955122](https://github.com/alerion08/RoAura/actions/runs/41626955122) passed 362 tests (zero failures/skips), eight ToC checks, portable/native input smoke, RU/EN resources and clean-payload checks. Native input verifies keyboard capture of Ctrl+Shift+F4, no activation during assignment, exact modifiers, repeated-key close, create/cancel and exact-client focus restore. Dark MVP/location-card and Reminder rasters were inspected.
- [Portable development 104](https://github.com/alerion08/RoAura/actions/runs/41626955122/artifacts/13226117992), SHA256 `182aafad42c223001518688246f1a7a912891ad51a80bc26885fb0df611c14ba`.
- [PR build/installer run 41626963224](https://github.com/alerion08/RoAura/actions/runs/41626963224) also passed tests, packaging and installed database verification; tag/publication are skipped. Documentation maintenance does not change these binaries.
- Real game, screenshots, keyboard layouts/system shortcuts, protected/fullscreen clients and mixed-DPI acceptance remain manual. No public release or main merge.

## Active development — farming sessions and MVP tools (2026-11-03)

- Branch: `feature/farming-sessions-mvp-tools`, based on main `57bfbdfad3e3b4dbb4d3ff6b6f4c86742b334b60`. Version remains 3.3.0; no release or merge.
- Scope: optional Total B.XP / Total J.XP; shared character-session pause and hotkey; Print Screen forwarding; group-wide sliding reward aggregation; excluded price rules; silent current-offer market baseline; local session history with acquisition-time prices; selectable MVP map/marker, passive hover preview and in-game creation hotkey.
- Shared clock semantics retained: login/loot/Zeny do not start elapsed time; first EXP or explicit Start does. History can record earlier loot with zero elapsed time. Pause persists per server/CID outside presets; balance baselines and live progress still observe packets.
- Long sessions group identical item/price/source buckets and coalesce disk writes for 500 ms; different pickup prices remain separate and are never repriced.
- History is prospective: pre-upgrade loot cannot acquire invented historical prices. LocalDirectory/GoldGoblinSessions stores one GUID-named file per session. Pickup lines retain price/source/known/excluded state. Deletion prevents queued recreation of that session.
- Market suppression seeds from the first successful complete live scan requested after adding the option. Baseline keys persist with the rule, even outside its price limit. Failed scans do not seed it.
- MVP markers use normalized image coordinates and the existing public minimap source. Missing/custom images remain unavailable rather than guessed.
- Validation SUCCESS on code commit `bf6f97113a7e2c14c3e531e21caa94ca9f4dfdcb`: [development run 41619866259](https://github.com/alerion08/RoAura/actions/runs/41619866259) — 352 tests, zero failures/skips, eight ToC checks, native startup/input including Print Screen, MVP hotkey/create/cancel/focus and HUD occlusion, resource/privacy checks and portable packaging. [PR build 41619876280](https://github.com/alerion08/RoAura/actions/runs/41619876280) also succeeded, including installer checks.
- Portable artifact: [development 102](https://github.com/alerion08/RoAura/actions/runs/41619866259/artifacts/13222807529). Portable SHA256: `a7c72258da3af9e9855923d8520878637c6aeecdee8439c574113892722eb368`.
- Native MVP form raster inspected after fixing tracker overlap; controls are unobstructed. Actual gameplay, Print Screen/Windows shortcut behavior, pause/relog, real minimap images/markers, mixed-DPI and protected-client hover acceptance remain manual. No public release or main merge.

## Historical 3.3.0 baseline — updated 2026-11-03

- Stable release: **3.3.0**, published 2026-11-02: https://github.com/alerion08/RoAura/releases/tag/v3.3.0
- Released application commit: `7d70b173b7c10cc4ab7ae3f268ff89cb9474e19e` on `main`, merged through PR #10. Subsequent documentation-only commits do not change the released binaries.
- New implementation tasks start from current `main` in a new task branch. The merged `feature/roquestie-mvp` work is part of the stable release; older branch/version statements below are historical.
- Shipped: ROQuestie browser and compact tracker, shared ready catalog (28 RU/EN quests, 420 steps in the pinned snapshot), structured requirements/rewards and localized comments, independent application/game-interface themes, centered footer controls.
- Release validation **SUCCESS**: https://github.com/alerion08/RoAura/actions/runs/41441524384 — Windows logic tests, eight ToC checks, portable/native input smoke, installer build, isolated silent installation and installed database hash verification, clean payload and checksums.
- Both portable ZIP and installer, plus SHA256SUMS.txt, are published. Quest databases and source/license notices are included.
- Open manual acceptance: actual SpringRO gameplay, protected/fullscreen behavior, mixed-monitor DPI, narrow layouts, multiple clients and long-session readability/focus. Automated/native probe checks do not establish these results.
- Quest data readiness is independent of server availability. Progress is manual and local to character/profile; missing screenshots/data must remain explicit.
- Research data continues independently in `research/quest-database`; the release uses pinned snapshots, not the moving research head.

The dated sections below preserve implementation history. Their “pending”, “no release”, old version and branch statements describe the time of that section, not the current baseline above.


## ROQuestie game-first windows (2026-10-30)

Owner explicitly superseded conflicting stage-2/original UX: all normal quest
work belongs in a large game window, plus an independently toggled edge tracker.
Main RoAura contains settings only. See `ROQUESTIE_PRODUCT_DIRECTION.md`.

Development remains `feature/roquestie-mvp`, stable main `10adb870` / 3.2.0,
based on stage-2 documentation `2fddd08`. Product version/manifest unchanged.

Implemented in this block:
- Large activating game browser, full-width walkthrough/current-step highlight,
  catalog/active/history and structured combined requirements/rewards with raw
  source retention. Main-app quest settings are separated from the browser.
- Independent F6/F5 hotkeys in the existing service/Settings UI, collision-safe
  new bindings, and a shared F9 mask that retains independent requested states.
  Legacy hotkey values remain intact; Windows modifiers join the existing bypass.
- Transparent text tracker and tiny nonactivating mouse-action surfaces, independent
  per-quest controls and drag handle. DPI/physical client positioning, game lifecycle,
  settings/browser occlusion and exact-client focus restoration. No cross-process
  owner or ordinary-overlay interactivity. Passive quest HWNDs are excluded from
  existing overlay control masks to preserve other overlays.
- Same-step wiki-only navigation with explicit multi-target choice and shared bounded
  clipboard behavior; no SendInput command path. Other stays reference-only.
- Settings schema 15 adds hotkeys/browser geometry; external progress schema stays 1.
  Client switches invalidate stale automatic CID display until a fresh revision;
  manual selection remains labeled. Capture/parser/market/ToC behavior unchanged.
- Focused source-format/navigation/hotkey/preset tests; optional portable startup
  launches a separate explicit fake-game probe and uses real OS mouse/keyboard input.
  Native captures supplement browser RU/EN snapshots. Probe/injected input is gated
  by --smoke-test/explicit probe flag and never used for normal game interaction.

Local validation: Windows-targeted app/test cross-build, XAML XML and RU/EN
key/reference checks. Exact implementation Windows CI result is the authority
for full tests, portable startup and cross-process input. Real SpringRO 2K,
protected/fullscreen, relog/multiple clients, long-session focus and actual mixed-DPI
acceptance remain unverified. This is a test branch, not a release candidate.
No main/research changes, merges, tags, product version bump or public release.

Game-first verification: [Actions #41056398770](https://github.com/alerion08/RoAura/actions/runs/41056398770)
SUCCESS on `87b3d5c84b183fae985e880d7793e2e5473e1277`: 290 tests passed,
zero skipped/failed, plus eight ToC checks. `build-release.ps1`, portable startup,
RU/EN resources and clean payload passed. The startup includes real cross-process
mouse/keyboard delivery: Next without activation/click leakage, transparent
margins/text, Shift/Ctrl/Alt and ordinary keys, independent F5/F6, browser typing
isolation/exact-client focus restore, F9, drag beyond the handle, production Escape
handler, settings occlusion, resize-coordinate retention and minimized-client hiding.
The fake game's native Alt system menu is suppressed in the probe only; all game
input assertions remain enabled. The probe begins with main settings hidden.

Artifact: [RoAura-development-70-87b3d5c](https://github.com/alerion08/RoAura/actions/runs/41056398770/artifacts/12977186474),
one portable archive and 15 UI PNGs. Portable SHA256:
`83b9517226ef42de3d482b4da1d3a44f989f5f0c614d78b75daa7a8a4b4afa4b`.
Native browser/facts/tracker and Russian walkthrough rasters were inspected:
full-width steps/current highlight, structured facts and compact multiple quest
rows are present. The CI fake client exceeds its desktop width/height, so native
captures clip the right/bottom desktop edge; these do not establish real screen-fit
or mixed-DPI acceptance. Offscreen scale variants are rendering checks only.
Real SpringRO checks listed above remain open; no release readiness is claimed.

## ROQuestie stage 2 — application UI and persistence lifecycle (2026-10-30)

Branch `feature/roquestie-mvp`, based on stage 1 / audit documentation `7f7c2ce`;
stable base remains `10adb870` / 3.2.0. No product version/release change.

- Added the supplied scroll icon and Quests after Database in Services. Shared
  sidebar spacing is slightly tighter. Explicit destination mapping preserves
  Settings index 9 and all prior feature IDs; Quests is appended as 10 and works
  without packets on every server, including reference-only Other.
- Added four theme-consistent RU/EN tabs: local catalog search/provisional filters,
  active guides, manual history/restore and visual settings with an in-app preview.
  Full details preserve all source rows, original requirements/rewards, wiki
  coordinates, freshness/hash/URL and unverified-server labels. More currently
  uses the application's detail pane; game overlay/More/navi follow in stages 3/4.
- QuestWorkspace observes existing session snapshots independently of the statistics
  health gate. Explicit offline choices include saved CID records/backup-only files
  and one local profile per server. Mutable aliases do not move history. Unknown
  identity never inherits a CID; switching server clears manual profile selection.
- Debounced saves (400ms), scope flush and normal-exit flush use independent document
  copies for background writes. Failed saves preserve pending state and block silent
  scope/exit loss. Settings schema 14 adds only nested visual options; presets retain
  live references and do not replace quest history or other overlay coordinates.
- Feature CI provisions the pinned v5 snapshot to Data (not committed a second time)
  and includes provenance notices. Source builds can extract the same research blob;
  absent catalog remains a nonfatal Quests-only error. Source/license/package final
  review remains a stage-5 public-release gate.
- Added controller/scope/preset/migration regressions. Full app/test cross-build and
  XML/RU-EN key parity/reference validation pass locally. Windows full tests,
  portable startup and RU/EN UI captures are checked on the implementation commit.
  No actual in-game, mixed-monitor DPI or new overlay-input checks are claimed.

Only data/UI/persistence lifecycle changed. Capture/parser, Gold Goblin, ToC adapter,
ordinary overlay host, global input hook and hotkey implementations are untouched.
The existing startup smoke now tests offline quest navigation/catalog and exports
optional UI PNGs; it still runs in isolated data directories with real capture off.


Stage-2 verification: [Actions #41046358448](https://github.com/alerion08/RoAura/actions/runs/41046358448)
SUCCESS on `4323935aa818acc6f6e75f9f3df683a9ab147f5d`: 276 tests passed,
zero skipped/failed, plus eight ToC checks. Portable startup, clean payload and
real-app offline quest/catalog smoke passed. Artifact:
`RoAura-development-65-4323935aa818acc6f6e75f9f3df683a9ab147f5d`
([download](https://github.com/alerion08/RoAura/actions/runs/41046358448/artifacts/12972392809)).
Its single CI archive contains the portable and 12 optional RU/EN PNGs. Source
catalog is still the pinned schema-v5 snapshot, not a new research revision.

Visual review corrected technical record captions and default Windows tabs to
shared RoAura styles, collapsed empty errors and detached screenshot layout from
the larger parent window. Catalog/active/settings/history rasters were inspected.
Some offscreen History/Settings captures show top glyph baseline cropping after
mixed-density rendering; these are not accepted as real-window DPI verification.
Actual Windows minimum-size, 100/125/150% / mixed-monitor visual acceptance remains
open. No game overlay/focus/F9/navi acceptance or release readiness is claimed.

## ROQuestie stage 1 — catalog and manual progress (2026-10-30)

Branch: `feature/roquestie-mvp`, stable base `10adb870` / 3.2.0,
implementation starts after stage-0 audit `bd3d152`. Version metadata unchanged.

- Added an isolated asynchronous/cancellable consumer schema-v5 reader using
  Windows system SQLite. It validates schema/integrity/foreign keys, required
  columns, bounded rows/text, identities and stored step counts. Original wiki
  text, NULL values, narrative kinds, freshness and location assurance remain
  distinct. Search is local; no packet/network activity or new dependency.
- Added manual progress and history keyed by canonical server + CID or explicitly
  selected local-profile GUID. Observed identity requires ActiveObserved and
  matching server with packets enabled; unknown/logout/off never inherit CID/AID.
- New independent `LocalDirectory/ROQuestie` JSON schema 1 store uses atomic
  replacement, flushed writes, backups, stale-writer checks and read-only recovery.
  Invalid/future data cannot be overwritten. No old quest format exists: unknown
  versions are rejected, not implicitly migrated. Presets/settings are untouched.
- Stable quest keys and instruction anchors preserve missing quests/history.
  Unique text matches can remap changed catalog steps; missing/ambiguous matches
  retain the saved position and require explicit selection. Unchanged repeated
  text retains the chosen row. Next never completes a quest; completion requires
  an explicit manual confirmation and retains timestamped history.
- Added 31 focused C# cases, including real pinned schema-v5 catalog tests.
  Local execution passed all 31 using actual source/tests and xUnit assertions,
  with Linux system SQLite substituted only for native Windows SQLite. Full
  Windows-targeted app + test project cross-build succeeded (existing warnings).
- Development Windows workflow now includes this branch, extracts the exact
  research catalog at `41bfc483` to RUNNER_TEMP and verifies its SHA before the
  real Windows reader test. It runs the full suite and existing portable checks.
  The workflow result for the implementation commit is the Windows authority.

This is the data layer only: no navigation/page/overlay/input/capture/ToC edits,
no user-visible quest UI yet, no runtime catalog payload bundled in this stage.
UI/controller stages will schedule debounced saves and flush on scope/close;
store methods are explicit now and not attached to the application's lifecycle.
No gameplay, DPI, hotkey or focus acceptance is claimed. No merge/tag/release.
See `ROQUESTIE_DATA.md` for APIs and validation boundaries.

Stage-1 Windows verification: [Actions #41041421010](https://github.com/alerion08/RoAura/actions/runs/41041421010)
SUCCESS on `b6524ae3a7fbd50f220251a6806c9863221a74ca`: 264 app tests
passed, zero skipped/failed (31 new quest cases included); eight ToC Python
checks passed; actual pinned quest catalog read through Windows SQLite passed.
Portable startup smoke, build and clean-payload verification passed. One test
artifact: `RoAura-development-62-b6524ae3a7fbd50f220251a6806c9863221a74ca`.
This is a CI test portable with unchanged 3.2.0 metadata, not a new public release;
it has no quest UI/catalog distribution yet. In-game/manual checks remain pending.

## ROQuestie stage 0 audit (2026-10-30)

Active scoped branch: `feature/roquestie-mvp`, created from stable main
`10adb870f760f080711fb29d9d77fd32d1ff120c` (3.2.0). Research stays at
`41bfc483311fa0e24ee84d1b1edcb0b4558914bd`; consumer SQLite schema v5.
These match the approved specification. Read-only integrity and foreign-key
checks passed on the actual catalog (286 quests / 3,420 guide rows).
See [integration audit](ROQUESTIE_INTEGRATION_AUDIT.md) for the pinned catalog
hash, actual APIs, planned touch points, sample navigation ambiguities and risks.

No application behavior changes in this stage. Implementation stages 1–5 are
pending. Existing Navi is clipboard-only; no verified send-to-game API was
found. The ordinary overlay is click-through, while Database intentionally
takes focus: neither may be copied blindly for interactive quest buttons.
Progress must remain separate from presets and use server-qualified CID or an
explicit manual local profile. No automatic quest completion from research.

Current development workflow does not auto-trigger on this branch; wire or
dispatch Windows validation after a coherent implementation block. This host
has no dotnet executable; no app tests, portable or Windows/game validation
were performed for this documentation-only audit. No release/merge/tag/version
change is authorized. Stable main and the research branch are unchanged.

## RoAura 3.2.0 publication (2026-10-30)

User explicitly authorized preparation and publication of this release. Release branch:
`release/3.2.0`, based on `0f0468f` from `feature/settings-character-overlays`.
Main before publication: `4f75b78` / v3.1.1. Version metadata is now 3.2.0.
The release PR must pass full Windows tests, portable startup, installer compilation,
ToC importer/integrity validation, clean-payload checks and checksums before merging.
The main push then creates v3.2.0 and publishes portable/installer/checksums through release.yml.
Historical "no release authorized" notes below are superseded by this instruction.
New ToC gameplay, multi-client/relog scope behavior and DPI visual acceptance remain
unverified; publication notes explicitly retain these limitations. Prior feature CI passed
233 app tests, eight Python tests, startup and portable verification.

## Header settings and overlay visual corrections (2026-10-30)

Same development branch, based on tested `031591c` (233 Windows tests, eight Python
checks, package startup/portable passed). Settings now opens from the header button
instead of the hotkey legend and sidebar entry. Overlay helper cards share the equipment
info-card template; titles and field labels explicitly use the same theme text color.
About uses its full-color image directly, without feature-availability conversion.
Settings/model data and overlay coordinates are unchanged. New visual changes require
manual Windows/DPI review; in-game acceptance remains pending as recorded below.

## Settings, character scopes and ToC presentation (2026-10-30)

Active branch: `feature/settings-character-overlays`, based on `c1e2804`.
Stable main remains 3.1.1; no merge, tag or release is authorized.

- Settings now contains General (shared Home connection controls, server and language),
  all five hotkey editors, Character Manager and optional navigation visibility.
  Other is last in both server selectors. Home and Settings remain reachable.
- Detected CID metadata has stable identities; aliases and assigned servers do not
  rewrite captured identities/history. Presets retain the global character registry.
- All five overlay model types support multiple character targets. An empty selection
  retains legacy all-character behavior; assigned overlays require an observed matching
  server/CID, never AID. Existing coordinates and overlay options are retained.
- Cooldown wizard detects a draft Skill ID before creation and cancels pending learning
  on close/back; no half-created overlay is inserted.
- Uniform empty list/editor cards; structured item/monster statistics and collapsed
  skill descriptions. Existing headers and tabs retain their styling.
- ToC catalog schema 2 adds 53 spawn-location records from 48 official map pages,
  preserving exact source delay fields. Database and timer hints share these records.
  Missing published intervals remain unknown; saved timer durations are not overwritten.
- Settings schema 13 adds registry, scope and navigation preferences with legacy defaults.
- Local validation: .NET/WPF cross-build succeeds; eight Python tests and full SQLite
  integrity/count/hash validation pass. Windows regression/portable results are recorded
  in the branch Actions run. New behavior has NOT been verified in Ragnarok/ToC.
- Smoke startup uses isolated temporary data and disables real packet capture.

Manual acceptance required: relog/server switching and multiple clients; all-character
and multiple-character overlay targeting; global hotkeys and pre-creation learning;
RU/EN layouts and empty-state alignment at Windows DPI; ToC packet statistics/equipment.

## ToC integration and packet feature control (2026-10-29)

Active branch: `feature/toc-server-integration`, based on the completed ToC
catalog branch (`9783f9d`). Stable `main` remains 3.1.1; no version/tag/release change.
The prior catalog-only block below is historical; its Windows CI passed 218 app
tests, six Python tests and portable verification.

Implemented in this block:

- Explicit ToC profile, SQLite-backed database/items/MVPs, offline item descriptions,
  scripts, restrictions, monster skills/rules, normal/MVP drops and linked maps.
  The read-only adapter uses System32 `winsqlite3.dll`, already supplied by supported
  Windows, without a new installed dependency or a duplicate JSON catalog.
- ToC NPC prices and manual valuation in Gold Goblin; no SpringRO vending prices,
  item HTTP requests or market/watch UI for ToC. Unknown respawns stay unknown;
  ToC MVP timer intervals are entered manually.
- Separate persisted ToC timer and price-rule collections; transient Gold Goblin
  rows are retained per server during switches instead of being cleared. Legacy collections and
  layout settings are retained. Settings schema is 12 so older releases preserve a
  newer-version recovery copy. Packet preference remains the existing persisted
  `PacketCaptureEnabled` field and participates in presets.
- Persistent navigation entries: unavailable features are disabled, gray (including
  icon pixels, preserving alpha) and slightly transparent. Selecting a server or
  switching packets off returns from an unavailable page to Home.
- RU/EN Home warning and packet toggle. Off stops Npcap, disposes the SpringRO
  client reader, invalidates queued events and learning, and hides packet overlays.
  Offline Database, manual MVP timers and SpringRO HTTP Market remain independent.
- ToC character statistics reuse the existing verified packet/CID ledger with a
  distinct server key; the history selector follows the selected server. Server
  switches invalidate the previous capture even when address/port are unchanged.

Local validation: app and full test project cross-compile with .NET 8;
actual C# ToC adapter/catalogs and feature matrix pass seven headless checks
(using system SQLite on Linux in place of Windows SQLite only). Six Python
import tests, snapshot/hash checks, XAML XML and RU/EN key parity pass. Added
Windows regressions cover the actual snapshot, NPC prices/overcharge, rule/timer
isolation, disk/preset persistence, grayscale alpha and packet-off workers.
The branch's Windows Actions run is the authority for full tests, native Windows
SQLite and portable startup, including live navigation/toggle smoke assertions.

Manual acceptance is still required: ToC executable/process selection, real
Npcap/login/CID/EXP/loot/status events, relog/reconnect, switch-server history,
packet off/on during play, RU/EN layout and DPI. No ToC-specific wire decoder is
claimed; the existing standard parser is used. Do not call this release-ready.

## ToC catalog preparation (2026-10-29)

GitHub was checked directly: stable `main` is `4f75b78` (3.1.1), published
`v3.1.1` has portable/installer assets, and release workflow run `40877228467`
completed successfully. Older 3.0.0/current-branch statements below are historical
and do not describe the current stable release. Remote branches include
`release/3.1.1-character-identity`, `release/3.1.0-springro`,
`feature/character-statistics`, `fix/gold-goblin-zero-prices`,
`integration/2.14.0-audit-fixes` and `dev/roaura-2-ui`.

Active task: `feature/toc-local-database`, based on stable main. Prepare a compact
ToC item/monster/MVP catalog for later Database, MVP Timers, Statistics and Gold
Goblin integration. See `TOC_DATABASE.md` for schema, source, refresh and limits.
Snapshot completed: 9,894 items, 1,061 monsters, 61 MVPs, 4,946 normal-drop
relations and 156 MVP rewards in a 12,386,304-byte SQLite file. Indexed drop/reward
references all resolve. Six local Python regressions plus snapshot/payload/hash
checks pass. Full Windows application/package checks belong to this branch's
Actions run; local .NET SDK is unavailable.
No settings migration, packet/UI changes, version bump or release is included.

Verification boundary: user provisionally accepted SpringRO Skill ID, Status ID,
reminders, equipment and own AID behavior. Earlier character-statistics stages
have field feedback, but ordinary 3.1.1 CID/relog/Character Select and long-session
CPU/reconnect acceptance are not separately recorded. Successful release CI proves
automated build/package checks, not these gameplay checks. ToC runtime support
has not been verified in game.

## Release correction: 3.1.1 (2026-10-29)

The published 3.1.0 regular build omitted the DEV character-session and statistics path. This release candidate promotes map-login observation, flow-bound CID sessions, character-specific statistics storage, the active-character browser and shared Gold Goblin/session clock to the regular build. DEV-only raw diagnostics, updater isolation and the separate RoAura-Dev data directory remain gated. The normal build writes new character records to RoAura's local data directory; DEV history is not automatically migrated. A late launch after map login cannot infer CID. Windows CI and in-game relog/Character Select checks remain necessary before calling this correction verified.

## Release preparation: 3.1.0 (2026-10-29)

The user provisionally accepted the latest SpringRO DEV behavior: Skill ID, Status ID, reminders, equipment and own-character AID work in their game test. The normal build previously excluded the client status bridge and verified AID observations. Branch `release/3.1.0-springro` enables that path for SpringRO in normal builds, keeps lossless packet sampling DEV-only, and updates version and bilingual notes. This is a release candidate until Windows CI validates the normal portable and installer. The client bridge remains tied to one executable hash and uses a high-frequency read-only sampler; extended-session CPU and reconnect were not individually accepted. Do not claim those checks passed.

Last updated: 2026-10-29

Latest SpringRO investigation: 16 exact Enchant Poison samples were received.
Static analysis of the supplied client located the actual 0x0983/0x0196
handlers and confirmed the standard status/actor offsets (+2/+4). The visible
receive-buffer path contains no field decoder; the runtime-resolved `recv`
implementation remains unidentified. See the final section of
`PACKET_TRACKING_AUDIT.md` for reproducible addresses and limits. General Status
ID learning remains unresolved in the normal packet path; accepted Hiding
behavior is unchanged. An opt-in DEV bridge is now awaiting gameplay testing.

DLL follow-up: the supplied installation includes Gepard Shield 3.0. Its
network-diagnostic references lead into protected `.vmp0` code; this does not
yet prove a status-field transformation. `spring.dll` identifies GRF resource
encryption/compression, and `dinput.dll` identifies ROExt. No validated network
decoder was recovered from these files. DLL fingerprints and evidence limits
are recorded in the audit; no additional identical live capture is requested.

The next independent experiment is a read-only, one-shot client packet-buffer
probe (`tools/Capture-SpringRoClientStatus.ps1`) paired with the existing DEV
wire sampler. This captures a different observation point from prior repeated
wire tests. It does not implement a Status ID decoder; see the audit for
limits and instructions.

The first protected-client probe had access but returned zero frames in 5,695
reads/90 seconds (~63 Hz), a limitation of the PowerShell polling loop. It is
not evidence about decrypted status values. The updated probe uses a compiled
bounded loop. Its second field run captured seven identical decoded 0x0983
frames for Enchant Poison: EFST 6, verified own actor and 180000 ms. A separate
0x0196 status 1689 is not attributed to Enchant Poison. Same-run RoAura wire
log is needed to align individual frames before any generic application path.
The matching log has now arrived: all seven wire frames align uniquely with
client frames within 0.969–7.286 ms. Exactly bytes +2..+5 change before
dispatch; client Status ID is 6 and actor is the verified player. This proves
the present raw parser cannot identify ownership or Status ID for these
frames. It does not reveal the changing transform or establish a safe general
client-memory capture path; see the experimental bridge below.
Second client run confirms status 5 on three starts and five removals with
own actor; the corresponding wire layout events precede them by 2.425–5.255
ms but the wire sampler did not record their raw bytes because it is limited
to skill 138. Generic decoded event delivery remains the implementation task.

Experimental implementation: SpringRO DEV enables the client status bridge
automatically when SpringRO is selected; no command-line flag is needed.
For one running client matching the analyzed EXE hash, an inbound `0x0983` or
`0x0196` triggers up to 15 ms of read-only client-buffer observation. Only a
double-read stable frame with the same opcode, all unchanged wire bytes from
offset +6 onward and verified own actor reaches the existing status pipeline;
unmatched events are dropped for these two opcodes. Other servers and regular
builds retain their prior path, and correlated Hiding is unchanged. The
matching code passes focused headless tests; actual Windows gameplay, first
event latency, CPU impact and reconnect remain unverified. This is a DEV test
build candidate, not a general decoder or completed fix.
The first Windows feedback log (`debug(8).log`) showed DEV assembly
`435544ba-191f-467a-83d2-6244522fcb83`, no bridge lines and continued raw
status observations. The user confirms the flag was supplied. The log proves
the bridge was not active in the running process, but cannot distinguish a
different artifact from argument handling or settings timing. Automatic DEV
activation and explicit enabled/missed lines make the next test diagnostic;
in-game matching still requires confirmation.

Next Windows feedback (`debug(9).log`) confirms the bridge really activated
and decoded status 6 on eight starts. It missed seven other 0x0983 starts and
one 0x0196 removal during the Enchant Poison sequence; a timer continued
after an unconfirmed removal. The 15 ms packet-callback poll is therefore
insufficient. The bridge now samples the read-only client dispatch buffer on
an independent worker, keeps only the last 100 ms of status frames (bounded
to 128), and matches Npcap events against that cache before/in addition to
the short callback poll. This is still awaiting Windows gameplay and CPU
measurement; no effect-specific expiry is inferred from a missed removal.

Third Windows feedback (`debug(10).log`) confirms generic decoded status 6
starts/removals reach Effects, including early expiration. Decoded status 4
arrived with 240000 ms, then the old correlated Hiding fallback immediately
published the same active ID with zero duration, erasing the timer. The
fallback now publishes only if no matching decoded Hiding transition arrived.
Status 5 removals decoded but its starts were missed in the reported sequence;
the bridge now logs recent decoded-frame counts by opcode, unchanged packet
tail and own actor for missed starts, to locate the generic matching failure.
The continuous sampler reports about 0.94–1.0 million cross-process reads/s;
CPU cost has not been measured and remains a material DEV-only concern.

## Current product

RoAura is a Windows x64 WPF overlay for Ragnarok Online. It reads incoming game packets through Npcap and provides configurable overlays and supporting tools.

Current published release: **3.1.1** (verified on GitHub 2026-10-29)

Stable branch: `main` (unchanged by this work)

Active integration branch: `feature/toc-server-integration`

Previous SpringRO investigation branch: `feature/character-statistics`

Active redesign branch: `dev/roaura-2-ui`  
Audit integration branch: `integration/2.14.0-audit-fixes`  
Release review: [PR #5](https://github.com/alerion08/RoAura/pull/5)

## Branch status

### main

Stable public code. Do not use it as the source for unfinished RoAura 2 work and do not merge into it without explicit release approval.

### dev/roaura-2-ui

Baseline for the redesigned interface and existing RoAura 2 functionality.

### integration/2.14.0-audit-fixes

Contains the RoAura 3.0 redesign, audit/infrastructure work and user-tested follow-ups. PR #5 is being promoted from the development review to the 3.0.0 release review targeting `main`, following user acceptance on 2026-10-27.

The integration work includes:

- safer settings and preset persistence;
- recovery and diagnostic logging;
- Npcap reconnect and capture changes;
- overlay/window/DPI and Z-order changes;
- global input hook safeguards;
- Market caching, indexing, timeout and retry work;
- updater, installer and build hardening;
- centralized version metadata;
- regression tests and a non-release validation workflow;
- follow-up fixes for selecting the active Ragnarok window and restoring overlay Z-order.

## Implemented functional areas

- Cooldowns.
- Effects and Buff/Debuff notifications.
- Buff Panel.
- Reminder.
- Equipment tracking and learned variants.
- MVP Timers.
- Loot, Zeny, Base/Job EXP notifications and farming statistics.
- Gold Goblin session valuation.
- RTM and SpringRO item/monster databases.
- SpringRO Market search and cache.
- Full-settings presets.
- Global and feature hotkeys.
- Russian and English UI.
- Portable package, installer and automatic updater.

These areas already existed before the audit patch; the patch is intended to stabilize infrastructure rather than redesign them.

## Current verification state

Automated Windows validation has passed for the integration branch:

- compilation;
- logic and UI regression tests;
- portable package creation;
- clean-package checks.

Automated success does **not** prove correct behavior inside the game client.

## RoAura 3.0 release acceptance (2026-10-27)

The user tested build `28fa0d5`, reported that everything works well, and accepted the project for the next release, named 3.0. This supersedes the earlier pending manual-acceptance state of the development follow-ups below. The user did not enumerate a Windows/client/DPI test matrix; retain that context when diagnosing future reports rather than claiming specific combinations were individually tested.

The 3.0.0 candidate changes version metadata, release documentation and packaging checks; gameplay behavior matches the accepted build. PR #5 targets main for full Windows tests, portable startup, installer and clean-package/SHA-256 validation before merge/publication. Both the project and embedded manifest use 3.0.0. Existing settings schema remains unchanged.

The first 3.0.0 release PR run passed all 104 tests and built both packages. A simultaneous development run failed the existing visible watch-search test when another WPF test class could steal keyboard focus. Window/focus test classes now share a non-parallel xUnit collection, and search focus is established after the dialog's initial dispatcher work. Assertions remain intact; application behavior is unchanged. The final head must pass both release and development validation before merge.

## Historical regression areas

The following areas guided development testing and remain the reusable regression focus for future changes (current release acceptance is recorded above):

- all ordinary overlays are visible above the active client;
- Database panels open over the correct client without jumping between windows;
- overlays survive switching between RoAura, Ragnarok and other applications;
- fullscreen/windowed transitions and multiple monitors;
- multiple clients or launcher/client processes with the same executable name;
- Alt, Ctrl and Shift remain available;
- Npcap starts, tracks packets, survives relog and reconnects after endpoint changes;
- Cooldowns, Effects, Reminder, Equipment and MVP tracking still react to packets;
- Existing settings and presets load without data loss;
- clean first launch and update flow.

Two follow-up Z-order/window-selection fixes were made after real testing showed invisible overlays. They compile and pass CI but still require confirmation in the actual client.

## Sensitive design decisions

- Do not assign a Ragnarok window as the cross-process owner of an overlay through `GWL_HWNDPARENT`; this previously interfered with modifier keys.
- Active allowed Ragnarok windows have priority; fallback selection must ignore hidden/launcher windows and prefer a suitable visible game window.
- Protected/fullscreen clients may reclaim the topmost layer, so logical `Topmost` state alone is not proof of actual Z-order.
- Do not permanently overwrite saved layout coordinates merely because the game window is temporarily smaller.
- Settings from a newer schema and corrupted settings require preservation and recovery; avoid destructive automatic rewrites.
- Immediate-mode Npcap and multi-adapter capture must be checked for CPU usage during long sessions.
- Market refresh follows the configured 1–1440 minute interval (default 10); the former ten-minute service floor is removed. The UI warns about server blocking. In-flight crawls do not overlap, and server-directed back-off remains in effect.
- A single RoAura instance is the default. Developer/test multi-instance behavior is not currently implemented.

## Numeric layout input fix (2026-10-27)

The first attempt changed 44 layout/opacity bindings to `LostFocus` and passed 54 Windows tests, but the user reported the same min/max jumps in their running app. Those tests exercised isolated bindings and did not establish the cause of the remaining runtime report. Do not count the issue as manually verified.

All 44 editors now use `Controls/NumericTextBox`: Text is an unbound draft; only Enter or focus loss writes Value to the model. Source notifications cannot replace a draft. Escape restores the current model value. Existing bounds/settings formats stay unchanged. Empty, invalid and non-finite input retains the valid model value with validation; dot and comma decimals work. Closing the main window commits its focused numeric editor before saving.

Regression coverage includes the actual numeric controls/bindings, source updates during typing, readback at unchanged bounds, and a visible WPF window with Enter, Escape and focus transfer. Local .NET tests remain unavailable (no SDK); use Windows CI for tests and portable packaging. About now displays the short source revision from assembly metadata to distinguish integration builds sharing version 2.14.0. Because only one instance runs, fully close the previous RoAura before launching a new test package; a second launch otherwise activates the old process.

Manual input/persistence checks and the existing game-client blockers remain pending.

## Layout reset report and fix (2026-10-27)

After build `8238353f`, the user reported all overlays at (0,0). Inspection found that `SyncOverlayToGameWindow` called `ClampPositionsToGameArea` on client size changes, overwrote every overlay model coordinate and queued an autosave. This existing path could destroy saved positions on transient small bounds or a switch to a smaller client. The user's settings/logs are not available, so it is not yet proven that this path caused their specific reset.

Removed resize-driven model clamping and autosave. Window size/DPI/client changes now update only the host geometry; saved positions may lie outside a temporarily smaller client and return when the original bounds return. Explicit dragging/coordinate edits and one-time legacy coordinate migration remain unchanged. Regression tests cover every overlay category through small/invalid bounds, client switches, DPI changes, restore and save/reload, plus numeric-coordinate binding initialization/selection changes.

Already overwritten positions cannot be reconstructed from zeros. Recovery candidates are an explicitly saved preset in `%APPDATA%\RoAura\Profiles`, `settings.json.bak` (rolling backup, may already contain the reset), `Recovery/before-ui-2.0.*`, `Recovery/working.*.json`, and `Profiles/Backups`. Preserve a copy of the current RoAura data folder before recovery; do not auto-apply guessed positions or replace unrelated settings. Manual resize/client-switch checks and investigation of the user's actual stored values remain pending.

## Database watchlist (2026-10-27)

Active block: SpringRO Market item watchlist and notification settings. Item search rows and detail headers have synchronized stars (off by default). Adding requires confirming a maximum whole-Zeny price or Any price; removing turns tracking off. Manual name/ID search uses a separate suggestion list that never selects or rewrites the typing draft automatically.

Database settings now contain General, Watchlist and Notifications tabs. Rules and notification appearance/sound persist in settings and named presets. Notifications support `%name`/`%price`, an embedded custom icon or item icon, sizes, text/background colors with alpha, padding, spacing, X/Y and display duration. They share the ordinary overlay host, F9 and client-relative geometry.

Only complete successful live SELL snapshots are evaluated by item ID. The first fresh snapshot can notify about existing qualifying offers. New sellers/variants/prices can notify once per item per refresh (cheapest new match); quantity-only changes and unchanged offers are silent. Retained history now suppresses repeats after absence/return and restart until expiry; the original session-only rearm behavior has been superseded. Failed/partial responses preserve the previous cache and matching state. Offer history is local and persistent, stored separately from settings and presets. Watches are SpringRO-specific.

Added tests cover price boundaries, Any price, large amounts, deduplication, disappearance/reappearance, rule changes, settings/presets, consecutive refreshes, error preservation and autocomplete draft behavior. Local execution is blocked by the missing .NET SDK. The first Windows run compiled the app and passed 70 tests; a malformed HTML fixture in the new crawl test was corrected. Final automated results are attached to the integration commit’s Windows Actions run; manual game checks remain required. No release approval is implied.

## Watchlist layout follow-up (2026-10-27)

User screenshot feedback: increase the short refresh field; replace the full-width watch table/modal-only workflow with a left table/right inline editor resembling Gold Goblin; reduce oversized fields; use a real dropdown; show slot suffixes; narrow the star dialog by 20%.

Implemented shared `MarketWatchEditor` for inline and star-dialog entry, with 32-DIP fields and a separate popup that never binds back into the typing text. The right card keeps actions at its bottom. The star dialog is 400 DIP wide, and the refresh interval field is 30 DIP high. Database item search/detail names now reuse `ItemCatalogService.FullName`, including equipment slot variants; existing watch names are refreshed by ID at startup without changing price rules. The existing popup draft test now exercises a visible window and typing focus; a catalog regression distinguishes Jur [2]/[3]. Local .NET remains unavailable; automated results are recorded by this commit's Windows Actions run. Manual layout checks in RU/EN at 100–150% DPI and in-game modal checks remain pending.

## Notification controls and paused watches (2026-10-27)

Active Database follow-up: borderless star dialog centered between both database panels; permanent live notification preview; compact numeric rows and shared X/Y row; Show icon; sound audition and volume; game drag through the existing edit/finish lifecycle; per-rule pause checkbox in the third table column. Pausing preserves the item and price; resuming checks the next successful snapshot against retained offer history. Old rules default to enabled, and old appearance settings keep icons on and volume at 100%.

Preview and runtime now share a single notification view. Movement uses the ordinary overlay host and client-relative/DPI-aware mouse coordinates, with no resize-driven coordinate writes. Sound uses the existing MediaPlayer lifecycle. Regression coverage includes paused matching, older JSON defaults, settings/presets, centered gap geometry including a negative monitor origin, icon space removal and edit-mode cleanup/coordinate persistence. Local SDK remains unavailable; Windows Actions records automated validation for the commit. Manual RU/EN, mixed-DPI, dialog placement from both stars, drag/finish/focus and audio-volume checks are still pending.

## Persistent offer history (2026-10-27)

Latest Database task adds a history table beneath watched items: detection time, stall, map/coordinates and price, filtered by selected item. Every qualifying new shop is retained, while one notification per item still uses the cheapest new offer. Local persistence at `%LOCALAPPDATA%/RoAura/market-watch-history.json` prevents known offers from notifying again after restart, rule removal/readdition, pause/resume, or temporary absence. A different seller, price or equipment variant remains a new offer. General has whole-day retention (default 30, range 1–3650); cleanup runs at startup, hourly, on retention edits and on successful matching. History is separate from settings/presets and excluded from portable/source packages.

History saves atomically before alerts. A damaged/newer/unreadable file is preserved and cannot be overwritten by empty history; a visible warning reports persistence errors, and write failures keep in-memory deduplication with retry. New tests cover actual file restart, all shop metadata, retention/expiry, file preservation and write recovery. The watch table uses exactly three filling columns with centered checkboxes. Volume is rounded to integer percent and choose/listen buttons share a fixed height. Local SDK remains absent; Windows CI validates the final commit. Manual history display, restart suppression, day-setting behavior, checkbox layout and audio UI checks remain pending.

## Shared controls and live presets (2026-10-27)

Current UI block: shared rounded text/numeric/color fields, borderless blue dropdown arrows, application-wide slider style, reduced button caption padding and a common RGBA/HEX color palette. MVP main editor and wizard no longer queue stale search text; timer row changes close/filter-reset the popup under selection suppression.

Selecting a preset now copies the complete migrated snapshot into the live settings and existing observable collections. No process restart or second-instance race occurs. UI selection/bindings, server catalogs, hotkeys, watch subscriptions, language and capture configuration refresh. Transient notifications, learning and session counters reset; persisted positions and exact equipment variants come from the snapshot. Named JSON files and explicit create/update semantics remain compatible. Corrupt presets are validated before touching live settings. Offer history remains independent.

Local .NET 8 cross-build of the application and tests succeeds on Linux. WPF execution and portable smoke tests require Windows validation. Added coverage checks repeated full-profile transitions, every serialized field, collection identity, post-switch saving, immutable named snapshots, corrupt input, HEX/alpha, rounded templates and arrow/slider visuals. Manual RU/EN at 100/125/150% DPI, the reported MVP selection sequence, palette apply/cancel and A/B preset switches inside Ragnarok remain required. No merge/release approval is implied.

## Field clipping follow-up (2026-10-27)

User screenshots after a78cc4b show vertically clipped text in compact text/numeric/color fields. The shared rounded template added Padding as PART_ContentHost.Margin, while WPF TextBoxBase already forwards Padding to its ScrollViewer; this consumed the text viewport twice. Removed that duplicate margin, retaining 5-DIP corners, field sizes and input behavior. Database watch/history text columns now use an explicit vertically centered TextBlock style; checkbox centering remains intact. Header vertical alignment is explicit.

New Windows layout tests measure actual field viewport/line bounds with Russian/English names, numeric values and HEX at 100/125/150% layout scale, plus the compact table text's vertical position. The earlier style tests checked corners/arrows but did not detect text clipping. Manual verification on the user's Windows DPI remains pending; the commit's Actions run records tests and portable packaging.

## Section layout, branding and settings-window occlusion (2026-10-27)

Gold Goblin and Database now use the same header card/title/caption sizing as other workspaces; Database's header stays above its tabs. Market notification Appearance and Sound tabs follow the template help card. Equipment learning hints share the blue information-card style. Sidebar categories are Home, Overlays and Services, with scrolling at minimum height. The provided wordmark replaces header icon/title at 80% opacity; supplied crystal artwork updates the Windows ICO and About image, and the house artwork identifies Home.

While MainWindow or another visible RoAura settings/dialog window is foreground, ordinary game overlays stay visible/topmost but their shared rendering surface excludes the physical rectangles of those windows. Bounds are converted to the overlay monitor's DIPs. A separate-monitor settings window produces no exclusion; moving, resizing, maximizing, opening/closing a dialog and returning to the game refresh the clip. This changes render geometry only, never saved coordinates, ownership, focus, capture or input hooks. F9/no-client hiding and existing unrelated-application behavior remain unchanged. Database search/detail windows retain their existing visibility lifecycle.

Focused geometry tests cover separate monitors, partial/full coverage, owned dialogs, negative monitor origins and 100/125/150% DPI conversion. Windows tests and portable startup/packaging are recorded in the commit's Actions run. Manual same/two-monitor overlap, mixed DPI, game focus, modifiers, F9 and all supplied artwork/layout in RU/EN remain required before release.

## Next step

Continue the SpringRO Skill ID / Status ID / Hiding and Effects/Reminders audit on `feature/character-statistics`. Version 3.0.0 is already published; the older release-candidate notes above are historical. Preserve existing settings and functionality. Do not merge to main, change versions, create a tag, installer or release. RTM overlay placement remains deferred.

## Experimental Character Sessions (2026-10-28)

RoAura 3.0.0 is published and PR #5 is merged. Feature work is isolated on
`feature/character-statistics`, based on released main commit `e2bdab6`.
Stage 1 adds a compile-time DEV runtime identity, separate settings/market/log
folders, separate instance IPC, disabled official updater, a portable-only
build script and Windows CI. No character identification or per-character
statistics routing is yet implemented or field-verified. See
`docs/CHARACTER_SESSIONS_PLAN.md` for the subsequent experimental gates.


## Stage 2 passive character detection (2026-10-28)

Experimental branch `feature/character-statistics` now contains a separate
outbound map-login packet probe (known unshuffled `0x0072`/`0x0436`), bounded
sequence-aware per-flow inspection and metadata-only DEV diagnostic logging.
The development capture filter observes both TCP directions while the normal
server-to-client parser remains isolated. The change DOES NOT switch
characters or write per-character statistics yet. Identification is candidate
only and is awaiting SpringRO/RTM real-client verification, including Character
Select, late launch and endpoint changes. The initial development isolation
Windows CI run passed; later stage-2 CI must be evaluated per commit.

## Character Session shadow state (2026-10-28)
User verified a standard 23-byte 0x0436 map login and three Character Select
sessions with IDs A=154386, B=155665, A=154386 (same server port, distinct client
ports). Stage 3 adds passive per-flow shadow state and synthetic transition
tests on the development branch only. No statistics routing, persistence, or
confirmed server authentication yet; RTM/late-start testing remains necessary.

## Stage 4 per-character storage foundation (2026-10-28)

Added versioned `CharacterStatisticsDocument`, file-based
`CharacterStatisticsStore` and explicit-time `CharacterStatisticsLedger`
to the isolated feature branch. Storage is per logical server + CID and has
backup/validation controls. A→B→A, session reset, Zeny baselining, elapsed time,
loot separation and recovery scenarios have unit tests. None of these
components is connected to the live overlay/event route yet; existing
user-visible statistics are unchanged. Stage 5 requires flow-affine event
routing and character confirmation before it can safely update UI data.

## Stage 5 EXP/Zeny/Gold Goblin DEV wiring (2026-10-28)
The experimental branch now routes reward/statistics packets with immutable
per-connection character tokens and rejects stale queued events. DEV UI rates,
Gold Goblin inventory/manual overrides, user session reset and periodic local
persistence use the per-character ledger. The normal `main` branch is unchanged.
Automated Windows CI and real game regression remain required before calling
the feature ready; active session is inferred from map login plus inbound
network activity, not an explicit server-auth acceptance packet.

## Stage 6 character UI and shared timer (2026-10-28)

The user field-tested stage 5 on SpringRO and reported that everything worked,
apart from the independent overlay/Gold Goblin session clocks and the session
timer obeying the rate-refresh interval. DEV now uses one clock starting at
first EXP (Base or Job), or manually through Gold Goblin Start Session; loot
alone does not start time. Session-time overlay refreshes independently of
rate-statistics cadence. A compact RU/EN identity and historical record browser
is added to the Statistics section. Selecting a saved character is read-only:
it must not silently attribute network rewards to an unverified identity.
Manual field verification and regression are still required; no release/merge.

## Stage 7 audit started — character statistics recovery (2026-10-28)

The user authorized the regression audit but specifically postponed any release
or merge while they collect bugs. Read-only source review found a recovery gap:
`CharacterStatisticsStore.Load` did not fall back to the .bak file when
semantically invalid statistics caused `InvalidDataException`. The DEV branch
now supports read-only backup fallback in this case, while refusing to
overwrite the corrupt primary. The saved-character browser also lists a
backup-only character when the primary file is missing. Two focused Windows
regression tests cover these data-loss scenarios. Further manual checks
(SpringRO/RTM, VPN, overlays, named presets, multiple clients) remain open.
Do not merge, tag, build an installer or create a public release.

## Stage 7 packet-effect regression: Hiding and diagnostic instrument (2026-10-28)

After user verified some self/target Thief skills but no Hiding or Effect/Reminder transitions, DEV parser gained standard actor option packet decoding (0x0119 and 0x0229) and a Hiding-only bridge: OPTION_HIDE flag → Skill 51 upon activation and EFST Status 4 during on/off changes. New synthetic tests cover both layouts. Bounded diagnostic logs report decoded status/option event metadata and whether AID matches the current character (without logging the AID itself). Field test remains mandatory; unknown client-specific packet versions must not be guessed. No main merge/release.

## Stage 7 SpringRO self-AID attribution from uploaded debug.log

The uploaded 2026-10-28 18:34–18:35 log has 12 Npcap adapters filtering
127.0.0.1:57143, repeating outbound first opcode 0x0317, zero
map-login candidates/ActiveObserved sessions, and one decoded 0x0983
status 11287 for 180000 ms with matchesPlayer=false. In the prior
implementation that last boolean was calculated ONLY from an active
map-login AID, so it did not prove a different actor. DEV effect/
reminder learning was hard-gated on ActiveObserved, explaining its
failure on this capture. A separate self-AID observer now extracts
ZC_AID 0x0283 or own EXP 0x0ACC on the server flow, permitting secure
effects/skills attribution without CID; the EXP/Zeny/loot ledger
still requires a proper CID. Windows CI and real SpringRO verification
remain required. RTM overlay placement issue explicitly deferred.

## SpringRO effect-tracking follow-up (2026-10-28)
Second debug capture confirms SpringRO map login CID 154386, but 0x0983 status candidates 17519 and 17578 did not match the logged-in actor, and no valid Hiding option packet was observed. Skill 52 and EXP with player AID 2004474 did work. DEV fixes self-AID precedence to use same-TCP-flow ZC_AID/EXP evidence when present, adds a consistency flag in diagnostics, and reports bounded rejected Hiding option candidates. Real game retesting is still needed; not released or merged.

## 2026-10-28 SpringRO third debug and AID distinction

User's 19:17–19:18 DEV log: capture on local port 57143 across 12 adapters, outgoing first opcodes 0x0316/0x0317, no CID/ActiveObserved and no ZC_AID/EXP identity. Skill-use 0x07FB Skill 52 works. One candidate status 0x0983 index 15832, 240s, identityKnown=false. Several 0x0229 candidates are rejected. There is also a separate market HTTP connection timeout unrelated to effect packet detection. The user asks why AID is needed: it is for filtering other actors' events, NOT for detecting SKID/EFST identifiers or decoding durations. Source evidence identifies 0x0229 fields bodyState and healthState as full 16-bit bitmasks, which were incorrectly rejected above 4096. DEV now accepts all 16-bit masks, retains PK flag and nonzero actor checks, adds regression tests and reason-specific diagnostic logs. Status routing explicitly logs whether a configured effect was blocked for unknown own AID or an AID mismatch; it still refuses to ascribe foreign/unverified status to self. No fabricated fixed status/Hiding fix claim until real client verification. Branch only, no merge/release.

## SpringRO packet pipeline and shared status timeline (2026-10-28)

This iteration supersedes the earlier Boolean PK-field assumption and the
per-effect timeout implementation. It is an implementation under test, not a
claim of completed SpringRO live-client acceptance.

- Confirmed against upstream rAthena: non-damaging skill packets carry a
  heal/amount field, not a level limited to 1–100. Hiding sends -1. Both
  0x011A/0x09CB now accept that field and require a successful result. Option
  packets carry a karma byte which is not restricted to 0/1. Added standard
  status-on-enter 0x08FF/0x0984 and ground/modern cast layouts; diagnostics
  retain the real skill opcode.
- The stream scanner retains only incomplete data, consumes known frames
  once and skips supported opaque chat/list bodies. This prevents nested
  signatures and permits coalesced ZC_AID after another known packet.
  Unknown packet families still require validated scanning: no complete
  SpringRO packet-version table or custom decoder is being asserted.
- Effect/skill observations retain their TCP source lifetime, receive time
  and same-flow identity across dispatcher queues. Reconnect/retarget/reset
  invalidates old observations. Hiding transitions are per actor, and
  self-AID evidence is kept per flow instead of being overwritten by another
  connection. Unknown status observations can wait at most two minutes in a
  bounded memory-only buffer and replay only for a subsequently verified
  self actor, retaining the original duration deadline.
- Effects and Reminders share one status timeline. Standalone reminders,
  disabled effect rows, wizard creation after learning, refreshes, duplicate
  packets, explicit removal and timer expiry now use the same state. No
  settings/preset schema or saved positions change; hiding overlays still
  leaves tracking running.
- Learning distinguishes observed ID from confirmed self ownership and
  displays the reason when automatic assignment is withheld. Client-only
  0x043D can be learned without AID/CID. Existing configured cooldown fallback
  remains available when no self identity is known; it never establishes a
  verified self actor or a character-statistics identity.

Validation: the .NET 8 Windows-targeted application and tests cross-compile;
68 focused existing/new scenarios run successfully in a local headless
harness using the actual parser, capture routing and model sources (only OS
logging/localization/settings-shell dependencies substituted). The branch's
Windows workflow runs the full unmodified test project and builds one isolated
DEV portable; its exact commit/run result is the authority for that build.
No installer, version change or release preparation. Live SpringRO/RTM,
Npcap adapters, relog, F9 and modifier-key acceptance remain pending.
See `docs/PACKET_TRACKING_AUDIT.md` for the focused acceptance matrix.

## SpringRO field rejection of DEV 92 (2026-10-28)

User's new debug(3).log confirms that ID learning still fails and Hiding
state is unreliable. Do not describe the preceding iteration as working on
SpringRO. In the 20:30–20:34 session, map-login and later EXP agree on self,
but 0x0983 yields changing status candidates with actor mismatch and plausible
180/240-second timers. Own 0x0229 alternates its decoded Hiding bit. The log
does not contain the option mask or original status fields, so neither a
custom layout nor encoding nor correct live state can be established from it.

A reproducible independent overlay defect is fixed: a suppressed repeat or
disabled opposite notification no longer leaves an old opposite-state message
visible. Manual notification tests and placement previews retain their normal
lifetime. This does not correct a wrong wire-level Hiding bit.

DEV now records bounded scalar layout diagnostics for 120 seconds / 256
candidates after capture start and each Learn operation. This includes rejected
status candidates, full option masks, body/health/karma, standard field values,
stream offsets and boundary evidence. Actors and source lifetimes have only
window-local labels, not raw IDs/IPs/payloads. No new decoder or own-actor
fallback is guessed. Startup identifies the binary by assembly MVID. Next
step: field-test this diagnostic portable and inspect the new PACKET LAYOUT
lines alongside a short timed Hiding on/off and buff learning sequence.

Local targeted harness: 75 scenarios passed using actual source and xUnit
assertions. Standard MSBuild cannot initialize Process metadata in this host;
Windows CI is the full application/test/package validation authority. No main,
version, installer or release changes.

## SpringRO field evidence from rotated DEV log (2026-10-28 21:07)

The user's `debug.1.log` (not the current `debug.log`) contains working `PACKET LAYOUT` probes. Previous script output saying `Diagnostic build: NO` was a false negative caused by ignoring log rotation. Two Hiding-related sequences contain contiguous `0x0229 → 0x0983 → 0x09CB Skill 51` and `0x0196 → 0x0229 → 0x09CB Skill 51` frames, all on one flow; own Skill 51 succeeds and the `0x0229` actor matches self. At the second apparent activation, `0x0229` says `hideBit=False`, so the option bit is not a reliable live SpringRO state indicator. Observed `0x0983` status candidates have **neither** the existing actor interpretation nor Claude's proposed actor-first alternate equal to the verified self actor. A simple field swap is **not supported** by this real sample. The sequences suggest a relationship with Hiding but need the user's ON/OFF timestamps for confirmation. No parser, release, or identity behavior was changed; details and packet offsets are recorded in `docs/PACKET_TRACKING_AUDIT.md`.

## SpringRO Enchant Poison and Hiding status audit (2026-10-28 22:48)

User supplied a second sanitized log confirming Skill 138 = Enchant Poison (180 s); learning its Status ID failed. Verified-self `0x09CB` packets correlate directly with `0x0983` for eight applications. The same live capture contains seven repeated Hiding-related `0x0983` starts and `0x0196` ends adjacent to verified-self Skill 51 acknowledgments; option `hideBit` contradicts the sequence. Both +2/+4 interpretations of the status actor remain unmatched. Thus **skill learning works in these samples; Status ID decoding/attribution does not**. The issue is shared between Hiding and Enchant Poison; do not narrow the fix to Hiding alone.

New DEV-only SpringRO correlation diagnostics compare previously opaque status scalar candidate offsets across repetitions and test all possible 32-bit in-frame offsets against the verified self actor **without logging those raw values**. This does not modify status handling, tracking or user settings. New focused tests cover pair detection and rejection of unverified/misaligned data, but Windows .NET build/tests and manual SpringRO verification remain pending. See `docs/PACKET_TRACKING_AUDIT.md` for exact evidence and boundaries.

## SpringRO v3 packet investigation (2026-10-28 23:18)

Live v3 sanitized log confirmed 20 high-specificity skill-correlated sequences: 8 starts / 8 ends for Hiding (Skill 51) and 4 starts for Enchant Poison (Skill 138). Unlike the many unaligned initial candidates, these are in a verified-self flow with contiguous byte offsets. Status +2, actor +4 and alternate +2 do not yield own AID or stable Status ID. Candidate U16 at status-frame offsets +6 and +7 remain stable across repeats, suggesting a possible partially masked actor field or simply an unsupported layout. A new diagnostic-only (DEV + SpringRO gated) experiment checks whether a shared per-frame XOR or additive mask between the candidate Status ID and low AID word can explain the observed variation, and whether the high AID word matches verified self. Changes are in `SpringRoStatusSkillCorrelationDiagnostics` with focused synthetic tests; these are **not proof** until live sampling. Neither status decoding nor effect/reminder routing has been changed. Windows build/tests and gameplay validation still pending.

## Hiding state correction in isolated SpringRO DEV (2026-10-29)

Another real v3 trace confirmed 4 Hiding start pairs, 4 Hiding end pairs, 11 Enchant Poison pairs; full AID absent in status frames but actor high16 consistently matches verified self. The shared-XOR/shared-addition hypotheses are disproven for repeated field samples. New `SpringRoCorrelatedHidingTracker` consumes only verified-self contiguous `0x0983 -> Skill 51` (Hiding ON) and `0x0196 -> own 0x0229 -> Skill 51` (Hiding OFF) with strict structural checks, supplying synthetic EFST_HIDING=4 to the normal Effect/Reminder timeline. When gated DEV + SpringRO, misleading raw option masks are diagnostic-only and no longer overwrite Hiding state. This is an **experimental focused fix**, not a generalized EFST decoder. RTM/Other and main unchanged. Focused tests added; GitHub Windows CI build and real manual Hiding ON/OFF test required. Enchant Poison Status ID learning remains blocked on actual protocol decoding; do not claim fixed.

## SpringRO Hiding live packet-to-effect acceptance (2026-10-29 01:35)

User's v4 sanitized trace from the tested DEV `9724305e` reports 7 correlated own Hiding ON and 7 OFF, in alternating order; **all 14** resulted in a matching synthetic status=4 event and `PACKET EFFECT TRANSITION` from the existing effect timeline. Contradictory option-mask hide bits no longer corrupt observed Hiding transitions. This is stronger than synthetic-test success, but **screen-side UI, notification position and relog remain unverified** until the user's direct report. No further Hiding code modifications needed on the current evidence.

Seven Enchant Poison casts also correlated with own Skill 138 + 180000ms status-like packets. Their true Status ID and low actor bits remain undecoded; current learning rejects them as foreign. Repeated XOR and addition derived statuses are unstable, so neither decoding hypothesis is justified. Do not pretend that tracking a successful skill cast is the same as learning a server Status ID. A separate, clearly labeled Skill ID triggered effect/reminder mode could be evaluated as a useful fallback, but would be a feature with timer/early-dispel caveats and needs a scoped product decision. `main` and stable 3.0 remain unchanged.

## SpringRO Hiding: user-confirmed visual acceptance (2026-10-29)

After the v4 DEV test (commit `9724305e`), the user explicitly confirmed that **the Hiding overlay displayed correctly throughout the test**. This closes the previously open screen-side acceptance question for the seven ON/OFF cycles logged between 01:35:38 and 01:36:10. Together, the packet capture and user's visual confirmation support marking **the scoped SpringRO Hiding ON/OFF fix as verified for the tested workflow**. Do not imply that disconnect/relog, other server profiles, all reminders, or the stable main release were independently tested. Keep the validated correlation path unchanged unless a regression is observed.

**Active priority:** address general SpringRO Status ID identification, starting with Enchant Poison (Skill ID 138; repeated 0x0983 180000ms + own successful skill acknowledgment). Observed 16-bit Status ID candidates vary and the full AID does not match. XOR/add-derived hypotheses are unstable. Do not assign a fake EFST ID or silently equate Skill ID with Status ID. If an alternative skill-triggered tracking mode is implemented, identify it explicitly as a distinct mode with documented limitations for early cancellation and non-skill-origin statuses.

No release/merge requested. `main` and tested stable RoAura 3.0 remain untouched.


## Status ID investigation: reproducible evidence instead of mask guesses (2026-10-29)

Reviewed all documentation changes through `fb42b04`, current correlation code,
and the actual 184-line Library report `RoAura-SpringRO-diagnostic-v4.txt`.
Hiding visual acceptance remains valid; its implementation is unchanged.
General EFST decoding is **still blocked**. Existing sanitized reports retain
candidate status numbers but replace actor words with aliases and transformation
results with `unstable`; they cannot reconstruct even one original status frame.
Neither a field swap nor the rejected XOR/addition masks should be retried as
an alleged fix. A successful own Skill 138 does not establish EFST identity.

DEV adds an explicitly opted-in lossless sample path:
`RoAura.exe --springro-status-samples`, then Learn in the SpringRO profile.
For 120 seconds, at most 16 contiguous status/[option]/successful self-targeted
Skill 51 or 138 chains are written as `SPRINGRO WIRE SAMPLE` JSON log lines.
Only these selected frames plus verified self AID and offsets are included;
no full TCP dump, login/chat content, endpoint addresses or names. Default
launches retain metadata-only diagnostics; stable/RTM modes cannot enable this.
This intentionally differs from the old metadata-only policy: exact original
fields are needed for an offline reproducible test, and export requires the
explicit command-line switch. Samples remain local until the user supplies them
and must never be committed to Git. Reconnect/reset cancels pending capture.

`tools/inspect_springro_status_samples.py` validates and inspects these samples
without modifying application state or inventing a Status ID. It accepts rotated
logs too, and reports the standard-layout interpretation and a content digest
without displaying raw actors. Synthetic tests verify lossless round trip,
foreign/failed/unrelated events, identity changes, missing/expired boundaries,
closed source, count/time bounds and default-off behavior. 92 focused C# harness
scenarios and 3 Python inspector tests pass locally. Windows CI remains the
full application/portable check. No new game-facing decoder or skill-triggered
fallback, no main merge, version change or release.

## SpringRO fourth run: missing starts and reported Skill ID learning regression

In the latest log a `0x0983` start at 15:45:19 was missed with
`recentOpcode=0`; later status 4 and 6 starts/removals matched. The user
reports that Cloaking still does not appear and cooldown Skill ID learning
stopped working. The log does not show whether a skill event entered the
active UI learning window, so no cause is established yet.

DEV now logs learning-window activation, skill/post-delay arrival and existing
identity/lifetime decisions. The client sampler reports aggregate status
opcode and stable-frame counts every 15 seconds. No raw actors or memory
contents are added. The next Windows build and SpringRO test must identify
the missing step before changing the generic decoder or attribution rules.

## ROQuestie interaction refinements (2026-10-30, feature only)

Owner feedback: one ROQuestie tracker header owns the only drag handle. Quest rows
keep Prev/Next/More/navi and replace their drag handle with Done. Done is explicit
manual confirmation: advances one instruction or completes the last and moves to
history. Navigation alone still never completes. Missing/review/readonly/inactive
rows and stale step actions cannot confirm. Progress/history stays per server/CID.
Catalog stars toggle active tracking without deleting saved progress; reactivation
retains the instruction and restores tracker visibility. Active is dark blue,
inactive light gray/translucent. Exact unambiguous catalog titles in facts become
internal quest links; unknown/ambiguous names remain original text.
Catalog status/reload belongs in RoAura quest settings only. Game browser has
larger edge spacing; navi chooser has rounded border and internal padding.
Tests cover confirmation, history persistence/isolation, stars and literal links;
native input smoke now selects header/quest surfaces by action and checks Done
and the rounded multi-target chooser. CI fake client fits the desktop for captures.
Automated verification: 294 tests and eight ToC checks pass; real-game acceptance remains open.

Interaction verification: [Actions #41066780089](https://github.com/alerion08/RoAura/actions/runs/41066780089)
SUCCESS on `7fcce0062a4e866111190b2a11f742daa3245798`: 294 tests passed,
zero skipped/failed, eight ToC checks, portable startup, RU/EN and clean package.
Native input additionally passed Done/next instruction without focus loss,
multi-target chooser open/cancel, and the single header drag with production Escape.
The fake client now fits the desktop; tracker, navigation chooser, catalog star
and facts/link rasters were inspected. The native browser edge is no longer clipped
by the oversized test fixture. These are still not real SpringRO/mixed-DPI checks.
Artifact: [RoAura-development-71-7fcce00](https://github.com/alerion08/RoAura/actions/runs/41066780089/artifacts/12983925091),
one portable and 16 PNGs. Portable SHA256:
`a3d58e98484db5ede04dd9adac11ea4ebf4c286d904bfb4183090a49ef1b3aea`.
No main/research changes, version bump, merge, tag or release.

## ROQuestie feedback and current-step navigation (2026-10-30)

Feature-only owner feedback: the details Active button now toggles tracking via
the same progress-preserving action as a catalog star. Navi success is per entry
and current instruction: four seconds of green/white checkmark, including hover;
no repeated copied-command text in tracker cards. A map-pin glyph replaces Wiki
while the tooltip retains source uncertainty. DescriptionLines defaults to 3,
clamps to 1–20 and participates in settings/presets and the live preview.
Explicit quoted input or short literal capitalized names after "type in" receive
Copy text/Copy controls in walkthrough/tracker. Variable passwords, menu choices
and research candidate answers are not inferred or promoted to verified progress.
More always selects Walkthrough, updates layout and scrolls to the active row,
even after the same guide was left on Facts. Native smoke checks this path and
successful navi feedback. Automated validation passed on c6065b2 (302 tests, eight ToC checks, Windows portable startup);
real SpringRO/DPI/input acceptance remains manual.

Feedback verification: [Actions #41070762636](https://github.com/alerion08/RoAura/actions/runs/41070762636)
SUCCESS on `c6065b29ce5762e88c74f41dc2dede948a5799e4`: 302 tests,
zero skipped/failed, eight ToC checks, resources/package checks and portable startup.
Native input checked successful navi copy/checkmark and More returning from Facts
to a visible current instruction. Native rasters inspected: no repeated toast,
per-row green button with white checkmark, location glyph, active details toggle,
and walkthrough scrolled to the current highlighted step. The shared theme initially
overrode the checkmark color; its success template now sets the glyph foreground
explicitly, confirmed in the final native capture.
Answer-copy behavior is literal-source only; no guarantee of server-specific
dialogue compatibility or variable password inference. Real SpringRO acceptance
remains open. Linux build tooling intermittently failed in process metadata;
the final Windows CI compilation and checks are the validation authority.
Artifact: [RoAura-development-73-c6065b2](https://github.com/alerion08/RoAura/actions/runs/41070762636/artifacts/12985270376),
portable plus 17 UI PNGs. Portable SHA256:
`2274a41fbf6a21c20404cfa78dc603086c505da47bcc284797bf7449fc62ff9a`.
No release/version/main/research mutation.

## ROQuestie action occlusion and detail navigation (2026-10-30)

Owner-reported disappearing tracker buttons were caused by whole-strip hiding
when the browser/settings intersected only its transparent edge. Action content
now uses a render/input alpha clip for covered pixels only; uncovered buttons
remain visible. Existing game bounds, visibility toggles and passive focus remain.
Walkthrough literal usable map points are coordinate-labeled copy buttons using
the same filtered /navi command and success feedback; Other remains reference-only.
Coordinate warning prose is removed from point labels/tooltips/chooser. Original
catalog/source assurance is retained internally; no new server verification claim.
Regression smoke checks clipped painted button centers rather than demanding
nonintersecting transparent HWND rectangles. Windows validation passed: 303 tests, eight ToC checks and portable startup; real-game acceptance remains open.

Occlusion/navigation verification: [Actions #41073669338](https://github.com/alerion08/RoAura/actions/runs/41073669338)
SUCCESS on `aa0fd9b3581847ad05bcb59dd82587241afe3ece`: 303 tests,
zero failed/skipped, eight ToC checks, portable startup and clean package checks.
The partial-overlap regression checks uncovered/covered action points; native smoke
checks settings exclusion against painted button centers while preserving prior
focus/click-through/keyboard checks. Native walkthrough raster inspected: usable
map points are buttons and coordinate-warning lines are absent. The user-reported
SpringRO partial-window placement and actual coordinate paste still need manual
verification. General catalog availability/source metadata is unchanged.
Artifact: [RoAura-development-74-aa0fd9b](https://github.com/alerion08/RoAura/actions/runs/41073669338/artifacts/12986003102).
Portable SHA256: `b94bb96d5ec76efbfc6aff3e8f28eb12b8f0ea28a349feda7d4b79548aa1fb99`.
No main/research changes, product version bump, merge, tag or release.

## ROQuestie emphasis, compact actions and database priority (2026-10-30)

Owner priority: catalog is a general quest reference. Availability-on-server
labels are removed from catalog and details without rewriting source assurance.
Explicit answer literals use bold purple; exact bundled item names use bold green,
with source text preserved. Unknown names are not inferred. The tracker uses
lighter colors over the game; walkthrough uses darker colors on its light cards.
Step navigation buttons share a compact wrapping row (22 DIP, minimal padding).
Step selection/copy buttons share their own wrapping row. No category headings.
MaxTrackedQuests is 1–50 (default 20, preserving practical screen-fit behavior),
saved with visuals/presets; extra quests stay active and accessible in the browser.
Database search/details permanently occlude lower tracker and ordinary/statistics
pixels while visible, even with game focus. No capture/parser changes or window
ownership; shared clipping keeps other visible areas and input behavior intact.
Native smoke checks quest limit and database priority for tracker/statistics;
focused tests cover literal emphasis/source preservation and limit persistence.
Automated validation passed: 305 tests, eight ToC checks and Windows portable startup; actual SpringRO/mixed-DPI acceptance remains open.

Emphasis/priority verification: [Actions #41089927571](https://github.com/alerion08/RoAura/actions/runs/41089927571)
SUCCESS on `9cbdc3a754a354f4627b1349763dc04edc038fe6`: 305 tests,
zero skipped/failed, eight ToC checks, RU/EN/package validation and portable startup.
Native smoke applies the one-quest limit, opens the actual Database overlay, returns
focus to the fake game and verifies that both quest and ordinary/statistics surfaces
exclude the database center. Prior input/focus/drag tests continue to pass.
Native browser/database and RU catalog rasters inspected: compact point controls,
separate action row, no availability label and unobstructed database panel. Literal
highlight matching/source preservation and maximum-limit persistence are covered by
focused tests. Real SpringRO, mixed-DPI and broad item-name coverage remain manual;
unrecognized item names remain plain rather than guessed.
Artifact: [RoAura-development-75-9cbdc3a](https://github.com/alerion08/RoAura/actions/runs/41089927571/artifacts/12992839460).
Portable SHA256: `2fdd096f155e155e5f12c306adeaef45e6b3ea7593e61f25b7514edbece8a238`.
No main/research write, version bump, merge, tag or public release.

## ROQuestie copied feedback, collapsed tracker and step marks (2026-10-31)

Owner feedback supersedes earlier checkmarks/20-row tracker behavior. Navi has a
64-DIP width and green white-text copied state. Coordinate/text copy buttons restore
the exact original caption/template after four seconds; repeated clicks restart the
timer. Tracker feedback is scoped to its entry/step and survives card rebuilds.
Active-list reorder controls move to the top right; Prev/Next are removed there,
More shares the lower action row. Tracker Prev/Next remain independent.
MaxTrackedQuests clamps legacy values to 1–5 (default 5). Excess visible active
quests are reachable with a separate persistent nonactivating vertical scrollbar;
card rebuilds do not destroy its captured thumb. Screen-fit may expose fewer rows
on small clients, with overflow still reachable. Collapse state is per quest/profile;
a collapsed row shows title/position and expand control only. Header drag remains.
Step checkboxes persist explicit completion keys (instruction number + content
anchor), independently of current navigation; identical text at another step is
not automatically marked. Done marks the current step; checking the current step
advances/completes like Done. Other step marks do not advance, and unchecking does
not rewind or reopen a completed quest. Marked cards have green outlines.
These are manual user confirmations, never inferred game progress. Additive fields
retain external progress schema 1, with bounded/validated completion keys. Marks
remain stored when source changes; changed instructions no longer match a mark.
The details Active button is green; explicit restore-to-active is red. New guides
retain the ordinary style. Native smoke checks copied expiry, fold/unfold and
scroll overflow; focused tests check mark/collapse persistence and CID isolation.
Automated validation passed: 306 tests, eight ToC checks and Windows portable startup; real SpringRO/fullscreen/DPI acceptance remains open.

Fold/scroll/marks verification: [Actions #41130006660](https://github.com/alerion08/RoAura/actions/runs/41130006660)
SUCCESS on `5dd23348254823752127518be7c69ced21592b0c`: 306 tests,
zero failed/skipped, eight ToC checks, RU/EN and clean portable validation.
Native smoke clicks collapse/expand, checks copied coordinate caption and its
four-second restoration, applies overflow/scrollbar value and preserves prior
input/focus/database-priority checks. Persistence tests cover completion marks,
duplicate instruction isolation, collapse state, unchecking and CID separation.
Active list, copied coordinate/tracker and scrolled native rasters inspected.
Colored button padding and title alignment were corrected after visual review.
Actual scrollbar-thumb dragging in SpringRO, fullscreen/mixed-DPI and broad manual
regression remain open; CI scrollbar value checks do not establish those behaviors.
Artifact: [RoAura-development-77-5dd2334](https://github.com/alerion08/RoAura/actions/runs/41130006660/artifacts/13013395165).
Portable SHA256: `5b46c9800c6350be7f45007d94e13cfe9e1ae80d42223668a7032b3a3d551049`.
No main/research write, product version bump, merge, tag or release.

## ROQuestie stable tracker and catalog tags (2026-10-31)

Owner video revealed window destruction/recreation after each action and scrollbar
geometry derived from currently displayed card heights. Action HWNDs are now pooled
and reused; card text swaps in one UI batch. Unused surfaces hide and are reused,
not destroyed. Existing focus/click-through/occlusion behavior remains in place.
Scrollbar has a transparent track and fixed 36-DIP thumb. Track height and page
range depend on configured capacity, text options and available client space,
not which cards happen to be expanded/on screen. A native thumb-drag smoke checks
geometry invariance and game focus; Next checks action HWND identity retention.
Historical_or_seasonal guides are excluded from the working catalog, links and
saved-row presentation. The pinned research snapshot and saved progress are not
modified/deleted; archived keys remain known for safe suppression and recovery.
Catalog metadata is three compact outlined light-navy tags with 3x1-DIP padding:
category, base level and stage count. RU wording is now этапов, EN steps.
A generated edit of the exact selected screenshot is a styling reference only;
shipped tags are WPF controls and are validated in actual app captures.
Automated validation passed: 307 tests, eight ToC checks and Windows portable startup; real SpringRO/mixed-DPI acceptance remains open.

Stable tracker/catalog verification: [Actions #41177368036](https://github.com/alerion08/RoAura/actions/runs/41177368036)
SUCCESS on `0dfceaa638fcb30fa96c8ce4c4be552737f076c8`: 307 tests,
zero failed/skipped, eight ToC checks, resources/package validation and startup.
Native smoke verifies identical action HWND after Next and actual mouse thumb drag:
thumb/track dimensions remain constant and game focus stays unchanged. This improves
the previous value-only scroll test. Archival exclusion tests preserve existing
saved progress while keeping old events out of active/history/catalog presentation.
RU catalog and scrolled native captures inspected: outlined compact tags and only
the fixed blue thumb visible, with no filled track background.
The user video was sampled and reviewed. Eliminating action HWND destruction
addresses its visible rebuild blink; long-session SpringRO frame stability,
protected/fullscreen behavior and mixed-DPI still require real-game acceptance.
Artifact: [RoAura-development-78-0dfceaa](https://github.com/alerion08/RoAura/actions/runs/41177368036/artifacts/13033272615).
Portable SHA256: `6a8f9a5fad8538be37b20f88825208ba9dfe6e378bb7a3bd4573ddd40a93015a`.
No main/research write, product version bump, merge, tag or public release.

## ROQuestie actual-visual clipping, whitespace waypoints and no scrollbar (2026-10-31)

Owner supersedes scrolling: tracker shows at most the configured first 1–5 quests;
all others remain in the browser. Scroll HWND, template, state and input path are
removed. Pooled tracker surfaces remain to avoid destruction/recreation flicker.
Tracker masks now convert physical control-window rectangles through each actual
WPF visual's PointFromScreen (including its own DPI/layout/render transforms),
instead of dividing them by the game HWND DPI. This fixes premature clipping when
game and WPF scales differ. The native smoke includes a transformed visual mask
regression with points just inside/outside the browser edge.
Research head was checked: 48c9dd28b9c0986ae391f31939fc8961772fbdf7 only changes
README/enrich.py/test_enrich.py, not the shipped schema-v5 SQLite. The integration
contract is unchanged. The application supplements literal wiki locations at read
time using that parser's qualified map+X/Y rule, accepting comma or whitespace.
Map names are checked against sourced NPC/map identifiers or the parser's map-code
and navigation-context rule; numeric prose and bare cells never get guessed maps.
Source NPC map identifiers are a whitelist only, not NPC-position verification.
Bounds, deduplication and original assurance remain; no script candidates/progress
are promoted. The pinned catalog remains read-only and research is not modified.
Focused tests cover niflheim/nif_in and rejection cases plus catalog immutability.
Automated validation passed: 318 tests, eight ToC checks and Windows portable startup; real SpringRO/mixed-DPI acceptance remains open.

Visual-clip/waypoint verification: [Actions #41180900987](https://github.com/alerion08/RoAura/actions/runs/41180900987)
SUCCESS on `1e4722014384608f1fb831c424563f6a7c4758d4`: 318 tests,
zero failed/skipped, eight ToC checks, resources/clean-package and portable startup.
Native smoke tests browser-edge exclusion with the tracker visual transformed to
125%, requiring the inside point to be clipped and the outside point to remain.
Prior focus, click-through, copied expiry, collapse and database priority pass.
Parser/reader tests cover comma/whitespace qualified coordinates (niflheim 313 70,
niflheim 187 241 and nif_in 105 81), numeric-prose rejection and SQLite immutability.
Tracker scrolling code/template/window is removed, not merely hidden. Maximum
visible count remains 1–5 and all other quests stay in the browser/order controls.
The source rule update is research 48c9dd2; the pinned binary remains 41bfc483's
schema-v5 projection. No source-supported script evidence was promoted to gameplay.
Actual SpringRO monitor DPI and the user's exact window arrangement remain manual.
Artifact: [RoAura-development-79-1e47220](https://github.com/alerion08/RoAura/actions/runs/41180900987/artifacts/13034911842).
Portable SHA256: `eabf910bc41266c6526be749009e8ba51ed6f28f291143f55062cefd32a08e2f`.
No main/research write, version bump, merge, tag or release.

## Quest tracker layout and startup catalog — 2026-10-31

The previous clipping fix is not accepted in SpringRO: the user still observes
truncated text/actions. Keep WPF Width/Height synchronized with native layered
window placement; native smoke checks their agreement after dispatcher/layout.
Tracker buttons share template geometry and lowercase captions, including copied.
Quest settings preview sits left of controls and uses read-only examples when no
tracked quests exist. AutoLoadCatalog defaults true, persists with quest settings,
loads at application startup and gates browser/page implicit loading; manual reload
remains available. Check disabled startup, saved option, empty-profile preview,
button heights, monitor DPI, clipping after actions and database/browser priority.
Validation: [Windows run 41182802140](https://github.com/alerion08/RoAura/actions/runs/41182802140)
passed on `ed06d76e16da2be063f1d1f44411ba7a24abd414`: 318 tests, zero failed/skipped,
eight ToC validation/import checks, portable startup and package privacy/resource
checks. Native smoke includes post-layout WPF/HWND size agreement, equal tracker
button heights/lowercase captions, focus/click-through, copied expiry, collapse,
current-step navigation and database priority. The first run failed to compile due
to a probe variable-name collision, corrected before this successful run.
Artifact: [RoAura-development-81-ed06d76](https://github.com/alerion08/RoAura/actions/runs/41182802140/artifacts/13034954377).
Portable SHA256: `ae502ff9067fdca7fa14497bea00d50769ce82315d7bf2a2f3ab4c4f315cb02f`.
Real SpringRO clipping/mixed-DPI and settings preview acceptance remain manual.
No main/research writes, version changes, merge, tag or release.

## Semantic walkthrough redesign — 2026-11-01

Owner specification v1.1: docs/ROQUESTIE_WALKTHROUGH_SPEC.md and the user-attached
Ayothaya HTML are design references only. The production view reads exclusively
Data/quest_semantic.sqlite, semantic schema 5 (not the legacy schema-5 catalog).
Pinned research e3206beccbdd414c6d6f31d146d168247634c578 has 28 fully localized
quests / 420 ready steps. Research and main remain untouched; version stays 3.2.0.
The whole-quest gate compares distinct (quest_id,step_id) membership in ready_steps
and requires all four fields to contain non-whitespace text. A zero-step or
partially translated quest is absent; partial source review is not an exclusion.

Two panels separate selected/read step from current/manual progress. Left short
texts, right full texts, independent scroll, right-only detail/facts/source tabs,
RU/EN, compact coordinate copy, completion and tracking use the existing profile
and progress system. All 28 ready quests match original stage number/kind/text
with the legacy catalog: source anchors remain compatible. Mismatching source
revisions fail closed for editing rather than moving marks by row position.
Descriptions never fall back to old prose. The old catalog/active/history/tracker
are not filtered by semantic readiness. The new view has its own ready selector. Newly ready content absent from the old
progress catalog remains readable, with editing disabled until source alignment;
it never inherits the old selected quest's current/completed/tracking state.

Read-only SQLite uses the existing Windows SQLite reader, schema/integrity guards.
Typed entity spans convert Unicode code-point offsets to UTF-16 and verify exact
surfaces. Coordinates/NPCs/materials/dialogue options/facts/images come from typed
relations. Unknown maps stay unknown; no regular-expression extraction or guessed
NPC identity. Requirements and conditional/branch rewards are displayed as
separate facts, never summed across alternatives. Untranslated original fact
conditions remain verbatim. Server assurance is explicitly unknown for this data,
separate from RU/EN readiness. No game completion is detected automatically.

Reopening, file replacement/change notifications and an active two-second file
revision probe reload the semantic view;
newly ready quests appear without a whitelist, removed entries do not delete
progress. Source screenshots are step-specific; the snapshot currently has zero
images, so neutral placeholders are correct. User image uploads are not enabled.
Feature CI provisions SHA-pinned read-only semantic/legacy fixtures and notices.

Acceptance: readiness 0/1/10/9-of-10, whitespace/NULL, cross-quest membership,
duplicate IDs, newly ready membership, partial source review, Unicode spans,
SQLite immutability; native More/current, copy toast (coordinates retain caption),
focus/input, F9, database priority and snapshots.
Windows validation SUCCESS on `826a2b2ef842f6fe3086efabb484fb0ac3d022bb`:
[run 41320367177](https://github.com/alerion08/RoAura/actions/runs/41320367177),
329 tests, zero failed/skipped, eight ToC checks, startup/native input smoke and
clean portable/resource validation. Actual pinned semantic spans and all 28 legacy
stage mappings pass. Native smoke additionally verifies reading versus current,
right-tab retention and standalone newly-ready content without legacy progress.
RU/EN Ayothaya step-2 snapshots use the actual semantic source, not the HTML data.
All implementation iterations passed Windows CI; visual QA corrected the ready
selector caption, asynchronous snapshot/loading race, checkbox/segment states.
[Development artifact 85](https://github.com/alerion08/RoAura/actions/runs/41320367177/artifacts/13088629427).
Portable SHA256: `d014ac9e39ebe782ea8a256f88b0cbffd2779ecf1023512bbb055ed4b665fcca`.
Actual game/mixed-DPI/narrow-layout acceptance remains manual, not release-ready.

Manual acceptance: real SpringRO mixed-DPI, narrow layout, long/conditional quests,
RU/EN/selected/current/completed/profile isolation, live database replacement.

Manual acceptance: real SpringRO mixed-DPI, narrow layout, long/conditional quests,
RU/EN/selected/current/completed/profile isolation, live database replacement.


## Walkthrough feedback — 2026-11-02

Owner supersedes browser occlusion: opening QuestBrowserWindow must not exclude
pixels from the tracker or ordinary overlay surface. Settings and database
occlusion remain in force. Native smoke checks the browser intersection after
a WPF scale transform; actual SpringRO mixed-DPI acceptance remains manual.

Walkthrough metadata/quality lines and the instruction helper are hidden.
The action is “Выбрать этап” / “Select step”. Legend follows the screenshot.
Compact exact-answer buttons sit in a separate bottom row of the detail pane.
Requirements/rewards use two compact columns and per-step material rows below;
source conditions and alternative branches are preserved, never summed.
Explicit localized map/cell literals supplement missing step_locations without
writing the DB or guessing cells. Both panels share the same coordinate list;
map highlights include numeric cells. Whole-quest readiness and progress guards
remain unchanged. Focused tests cover all 11 Cursed Spirit positions, deduplication,
full numeric highlights, known maps without underscores and invalid cells.

Validation: pending Windows CI for this change; no release/version/main changes.


Windows verification SUCCESS for `daaf1eeab4efa91b632bd64dc44f009fcc36ed53`:
https://github.com/alerion08/RoAura/actions/runs/41338810202 — 332 tests,
eight ToC checks, portable startup/native input and clean package validation.
The initial no-clip change exposed tracker actions intercepting browser clicks;
native stacking now places the browser above tracker actions and ordinary overlays,
without adding browser exclusion geometry. Coordinate copying passed afterward.
RU Ayothaya facts, all 11 Cursed Spirit points and Biolabs answer-footer snapshots
were visually inspected at 1450x900; compact and native snapshots also reviewed.
Artifact 89: https://github.com/alerion08/RoAura/actions/runs/41338810202/artifacts/13096247167
Portable SHA256: `2cf919a059459da40bdded20eead6d3fb85691bf1ce471d988633ee42b7f524a`.
Actual SpringRO overlap/mixed-DPI acceptance remains manual. Main/research,
version metadata and release state unchanged.


## Ready catalog and localized quest facts — 2026-11-02

Owner feedback supersedes the previous walkthrough-only readiness filter and
bottom answer footer. Catalog and walkthrough now share whole-quest semantic
readiness; missing/incomplete semantic data produces no legacy catalog fallback.
Active/history/progress storage remain intact. Newly ready IDs without legacy
progress are readable, with editing disabled until matching legacy data exists.
Catalog refresh follows semantic replacement while the catalog tab is open.

Answer options are compact single-button rows in their own card between
coordinates and materials below the screenshot. Stage actions have explicit zero
left margin and align with the instruction and coordinate panel. Quest selector
opens from its entire field; the shared ComboBox theme is unchanged.

Requirements sort level, prerequisites, then materials. Rewards sort Base/Job EXP,
access/unlocks, then items. Numeric alternative-branch experience uses a min/max
range, never sums; unconditional sequential or unknown grants remain separate.
A reviewed exact-source RU dictionary covers all 154 distinct requirement/reward
and step-material comments in the pinned 28-ready-quest snapshot. EN keeps the
original text; SQLite source/evidence is not rewritten. Future unknown comments
retain source text and require a dictionary update rather than guessed translation.
Raw branch IDs are not rendered as user-facing labels.

Checks: focused range/sequential reward, requirement order, ready catalog and
translation coverage tests; native content-area selector click; RU Cursed Spirit
facts and Biolabs answer-card snapshots. Windows CI pending for this block.
Main/research/version/release remain unchanged.


Verification SUCCESS on `373a63d5342a18fadc8bb15db9a7fdbb87e90b02`:
https://github.com/alerion08/RoAura/actions/runs/41383797815 — 338 tests,
eight ToC checks, native input/startup and portable package validation passed.
All 154 distinct comments in the pinned ready snapshot have exact-source Russian
translations; English originals and semantic SQLite immutability are retained.
Native smoke verifies opening the quest chooser from its content area and equal
catalog/walkthrough readiness sets. RU Cursed Spirit facts and Biolabs answer-card
snapshots were inspected. Visual QA additionally promoted step-linked prerequisite
quests to the header immediately after level, without a quantity multiplier.
Sequential experience grants are preserved; only numeric alternative grants use ranges.
Artifact 91: https://github.com/alerion08/RoAura/actions/runs/41383797815/artifacts/13113904744
Portable SHA256: `9db691093c5a9e3349a07e581d7657a367671f6d5860aaabd7fbd9d95235865f`.
Real SpringRO mixed-DPI, narrow-screen usability and long-session acceptance remain
manual. Main/research, version metadata, tags and public release remain unchanged.


## Independent application and game themes — 2026-11-02

Feature work remains on feature/roquestie-mvp, without a version/release change.
Settings > Appearance adds Application Light/Dark and Game overlays
Follow application/Light/Dark with independent live previews. Additive properties
default to Light/Application for older settings; existing presets/snapshots
serialize them through the existing settings pipeline. No coordinates or custom
HUD colors are rewritten.

Window-scoped palettes and dynamic brush references cover main UI, dialogs,
settings, database search/detail, quest browser and passive quest action surfaces.
Owned dialogs inherit the owning interface's scope. Ordinary transparent HUD
windows retain configured colors. Programmatic quest highlights and database
statistics use the matching palette; cached database presentation redraws without
re-requesting item descriptions. Source game images/minimaps/color swatches are
not recolored. No window ownership, z-order, packet or input-hook changes.

Validation planned: palette key parity, normalization/defaults, independent
resolution, settings/preset and custom-color preservation; real native copy in
dark quests, live mixed scope checks, dark database native capture, RU/EN dark
walkthrough and facts plus Appearance preview PNGs. Full Windows CI pending.
Real SpringRO/mixed-monitor readability remains manual acceptance.


Appearance verification SUCCESS on `87c3e07cf2a76d2da7e3ca6d9d0161432f7eb196`:
https://github.com/alerion08/RoAura/actions/runs/41423274253 — 345 tests,
eight ToC checks, startup/native input and clean portable validation passed.
Verified all four application/game combinations, default normalization, settings
and preset round trips, custom HUD color/opacity/position retention and palette
key parity. Native smoke copies coordinates in a dark quest window, checks mixed
scope isolation and applies the dark database theme live. RU/EN dark walkthrough,
dark requirements/rewards, both Appearance previews, native dark database and
native dark/light quest windows were visually reviewed. Detached Settings preview
PNGs have transparent page margins; the live window supplies its themed background.

Integration fixes: layout assertions no longer depend on a literal light color;
resource validation distinguishes declared palette resources from translated
strings and now rejects duplicate localization keys. The existing AppearanceTab
translation is reused. Window creation applies its palette without broadcasting
unrelated card redraws. Tracking-star colors follow the interface palette.

Artifact 95: https://github.com/alerion08/RoAura/actions/runs/41423274253/artifacts/13131715002
Portable SHA256: `f98a476e21fa5ad36d31d2dc161d2e31689b27d1a5033767c012669bbcf56bbe`.
Actual SpringRO mixed-DPI and subjective readability remain manual acceptance.
No main/research changes, version bump, merge, tag or public release.


## Release 3.3.0 preparation — 2026-11-02

Owner explicitly requested footer centering and publication of the current feature
work. Twitch/Discord/Donate content, icon and label centers are explicit; startup
smoke checks their measured center alignment in both themes and captures the footer.
Version/manifest are 3.3.0. Release includes ROQuestie and independent themes from
the verified feature line, retaining the exact pinned catalogs used by test build 95.

Release CI now prepares hash-pinned quest data before reader tests and packaging;
installer includes Data/*.sqlite and attribution/license text, and CI silently
installs it into an isolated runner directory to compare installed data hashes.
Silent setup does not display the interactive Npcap notice or launch the app.
Both distributions retain source/license notices and full GFDL/GPL references;
per-page wiki/history and upstream script provenance remain available.
Full release Windows tests, native input and installer verification passed in run 41441524384.
PR #10 was merged; v3.3.0 and both distributions were published on 2026-11-02.
Remaining real-game/mixed-DPI acceptance is documented in release notes.
