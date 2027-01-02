# Changelog

Notable changes to MobileUO, grouped by version.

---

## Unreleased (BleedingEdge)
* ***Fix:*** Fixed profile, Assistant data and last-character loading when switching shards without restarting the app, preventing data from being loaded or saved using the previous shard's paths. [PR #173](https://github.com/MobileUO/MobileUO/pull/173)
* ***Fix:*** Fixed season graphic mappings not reloading when switching shards without restarting the app, ensuring each shard uses its own seasonal mappings. [PR #174](https://github.com/MobileUO/MobileUO/pull/174)
* ***Fix:*** Fixed world map paths and cached map data persisting when switching shards without restarting the app, ensuring each shard uses its own map cache, markers and icons. [PR #176](https://github.com/MobileUO/MobileUO/pull/176)
* ***Build:*** Restricted Unity Library and iOS IL2CPP cache saves to successful pushes to dev and master, allowing pull request builds to restore existing caches without creating new ones to reduce cache eviction pressure and PR build times. [PR #175](https://github.com/MobileUO/MobileUO/pull/175)
* ***Fix:*** Fixed black or flickering sloped land tiles observed on iPad (Metal) by pooling rendering meshes across all platforms and releasing them when the game unloads. [PR #172](https://github.com/MobileUO/MobileUO/pull/172) [PR #161](https://github.com/MobileUO/MobileUO/pull/161) ([Jascen](https://github.com/Jascen))
* ***Improvement:*** Added mesh pool diagnostics to the Debug Gump, including retained and used mesh holders, quad capacity and native memory usage. [PR #172](https://github.com/MobileUO/MobileUO/pull/172)
* ***Improvement:*** Ported weather improvements from ClassicUO 1.1.0.231, including dynamic particle density based on viewport size, support for up to 255 weather particles, and improved weather expiration handling. [PR #178](https://github.com/MobileUO/MobileUO/pull/178)
* ***Fix:*** Ported animation conversion fixes from ClassicUO 1.1.0.231, ensuring body and corpse graphic replacement chains resolve consistently regardless of cached animation data and preserving hue-only replacements. [PR #179](https://github.com/MobileUO/MobileUO/pull/179)

## 1.0.41 - 12/31/26
* ***Update:*** Updated the ClassicUO base to 1.1.0.221, including the changes from 1.1.0.213 while retaining MobileUO's existing SpriteFont texture upload implementation. [PR #163](https://github.com/MobileUO/MobileUO/pull/163)
* ***Fix:*** Corrected weapon special ability mappings for flipped Barbed Whip, Spiked Whip and Bladed Whip graphics. [PR #163](https://github.com/MobileUO/MobileUO/pull/163)
* ***Build:*** Added automated unsigned iOS IPA builds to the build pipeline alongside Android builds, using Linux for Unity project generation and macOS for Xcode compilation. Added iOS Unity Library and IL2CPP compilation caching, and corrected iOS bundle version formatting. [PR #164](https://github.com/MobileUO/MobileUO/pull/164)
* ***Build:*** Switched iOS Xcode compilation from the ARM64 macOS runner (`macos-15`) to the Intel macOS runner (`macos-15-intel`) to improve runner availability. [PR #165](https://github.com/MobileUO/MobileUO/pull/165)
* ***Build:*** Refactored the dev and master build pipelines into shared reusable workflows, allowing iOS Xcode compilation to begin independently of Android build completion. Added iOS IPA builds to the production pipeline while retaining production-only Android AAB builds. [PR #167](https://github.com/MobileUO/MobileUO/pull/167)
* ***Fix:*** Unified Android and iOS application names and identifiers across build environments, using MandoUO (`net.mandaria.mandouo`) for development and staging and MobileUO (`net.mandaria.mobileuo`) for production. [PR #167](https://github.com/MobileUO/MobileUO/pull/167)

## 1.0.40 - 12/29/26
* ***Update:*** Updated the ClassicUO base to 1.1.0.187, including the 1.1.0.182 counter bar overhaul. [PR #141](https://github.com/MobileUO/MobileUO/pull/141) [PR #142](https://github.com/MobileUO/MobileUO/pull/142)
* ***Feature:*** Resizable counter bar with configurable slots, item-count change highlighting, quantity comparisons, optional hue-independent counting, and the `UseCounterBarSlot` macro. [PR #141](https://github.com/MobileUO/MobileUO/pull/141)
* ***Feature:*** The counter bar can count and use equipped items. An empty counter bar displays instructions and cannot be locked while those instructions are visible. [PR #142](https://github.com/MobileUO/MobileUO/pull/142)
* ***Fix:*** Fixed a crash when clicking Default on the Counters options screen. [PR #141](https://github.com/MobileUO/MobileUO/pull/141)
* ***Fix:*** Fixed camera zoom increasing when applying or saving options without changing the zoom level. [PR #143](https://github.com/MobileUO/MobileUO/pull/143)
* ***Documentation:*** Added a versioned changelog documenting MobileUO's release history. [PR #145](https://github.com/MobileUO/MobileUO/pull/145)
* ***Fix:*** Fixed projectiles overshooting their target and reversing direction. [PR #146](https://github.com/MobileUO/MobileUO/pull/146)
* ***Update:*** Updated the ClassicUO base to 1.1.0.189. [PR #147](https://github.com/MobileUO/MobileUO/pull/147)
* ***Feature:*** Added support for composing chat messages up to 500 characters and sending them in parts of up to 100 characters, including on mobile. Added Ctrl+Backspace word deletion. [PR #147](https://github.com/MobileUO/MobileUO/pull/147)
* ***Fix:*** Corrected counter bar sizing when restoring saved layouts. [PR #147](https://github.com/MobileUO/MobileUO/pull/147)
* ***Feature:*** Added a season selection dropdown to the Assistant, defaulting to the server's season and allowing overrides when permitted by the server. [PR #148](https://github.com/MobileUO/MobileUO/pull/148)
* ***Update:*** Updated the ClassicUO base to 1.1.0.190. [PR #149](https://github.com/MobileUO/MobileUO/pull/149)
* ***Improvement:*** Pathfinding can now target non-walkable objects and walk to an adjacent tile when the destination is blocked, avoiding unnecessary pathfinding calculations that can freeze the client. [PR #149](https://github.com/MobileUO/MobileUO/pull/149)
* ***Build:*** Improved Android build performance by reusing compatible Unity Library caches across commits and running disk cleanup only when less than 50 GiB of free space is available. Updated the cache action to v5 and added disk space logging before and after builds. [PR #150](https://github.com/MobileUO/MobileUO/pull/150)
* ***Update:*** Updated the ClassicUO base to 1.1.0.192, including the changes from 1.1.0.191. [PR #151](https://github.com/MobileUO/MobileUO/pull/151)
* ***Fix:*** Corrected custom house data parsing and roof tile mappings, including fixes for out-of-range errors. [PR #151](https://github.com/MobileUO/MobileUO/pull/151)
* ***Improvement:*** Multipart system chat messages now display on separate lines while composing, and Ctrl+Backspace word deletion accounts for the caret position. [PR #151](https://github.com/MobileUO/MobileUO/pull/151)
* ***Update:*** Updated the ClassicUO base to 1.1.0.193. [PR #152](https://github.com/MobileUO/MobileUO/pull/152)
* ***Fix:*** Fixed chat mode labels overlapping the system chat text box when resizing. [PR #152](https://github.com/MobileUO/MobileUO/pull/152)
* ***Update:*** Updated the ClassicUO base to 1.1.0.194. [PR #153](https://github.com/MobileUO/MobileUO/pull/153)
* ***Improvement:*** Server prompts now have a dedicated chat mode with a visible prompt label and improved response and cancellation handling. [PR #153](https://github.com/MobileUO/MobileUO/pull/153)
* ***Fix:*** Corrected system chat label, text box and background layout, improved chat mode colors, and fixed event subscription cleanup when logging out. [PR #153](https://github.com/MobileUO/MobileUO/pull/153)
* ***Update:*** Updated the ClassicUO base to 1.1.0.196, including the changes from 1.1.0.195. [PR #154](https://github.com/MobileUO/MobileUO/pull/154)
* ***Feature:*** Added support for eight New Legacy mounts, including the Manticore, Bear Zombie, Hildebrandt Dragon, Clydesdale Horse and four elemental horses. [PR #154](https://github.com/MobileUO/MobileUO/pull/154)
* ***Update:*** Updated the ClassicUO base to 1.1.0.198, including the changes from 1.1.0.197. [PR #155](https://github.com/MobileUO/MobileUO/pull/155)
* ***Fix:*** Restored loading of patches from `verdata.mul`. [PR #155](https://github.com/MobileUO/MobileUO/pull/155)
* ***Improvement:*** Improved game file override initialization, added configurable file overrides in `settings.json`, and moved UOP installation detection earlier in the loading process. [PR #155](https://github.com/MobileUO/MobileUO/pull/155)
* ***Update:*** Updated the ClassicUO base to 1.1.0.200, including the changes from 1.1.0.199. [PR #156](https://github.com/MobileUO/MobileUO/pull/156)
* ***Feature:*** Added a color picker button for copying hues from existing objects, with automatic color and slider selection. [PR #156](https://github.com/MobileUO/MobileUO/pull/156)
* ***Feature:*** Added configurable journal log retention and an option to include speaker serials in journal log files. These settings are shared across character profiles. [PR #156](https://github.com/MobileUO/MobileUO/pull/156)
* ***Update:*** Updated the ClassicUO base to 1.1.0.211, including the changes from 1.1.0.210. [PR #157](https://github.com/MobileUO/MobileUO/pull/157)
* ***Fix:*** Corrected fallback sound loading for missing sound entries defined in `Sound.def`. [PR #157](https://github.com/MobileUO/MobileUO/pull/157)
* ***Fix:*** Missing Cliloc entries now return fallback text instead of null. [PR #157](https://github.com/MobileUO/MobileUO/pull/157)

## 1.0.39 - 12/25/26
* ***Update:*** Updated the ClassicUO base to 1.1.0.181, including the changes from 1.1.0.180. [PR #138](https://github.com/MobileUO/MobileUO/pull/138) [PR #139](https://github.com/MobileUO/MobileUO/pull/139)
* ***Feature:*** Added the option to show party messages overhead. [PR #138](https://github.com/MobileUO/MobileUO/pull/138)
* ***Feature:*** Added support for hued and partially hued `picinpic` server gumps, `tilepicasgumppic`, and scrolling HTML controls without a visible scrollbar. [PR #138](https://github.com/MobileUO/MobileUO/pull/138)
* ***Fix:*** Fixed Assistant script parsing of quoted arguments following the ClassicUO 1.1.0.180 update. [PR #138](https://github.com/MobileUO/MobileUO/pull/138)
* ***Fix:*** Prevented crashes from missing item art by falling back to placeholder textures. [PR #139](https://github.com/MobileUO/MobileUO/pull/139)
* ***Fix:*** Corrected weather particle coverage across game zoom levels so weather fills the entire viewport. [PR #140](https://github.com/MobileUO/MobileUO/pull/140)
* ***Feature:*** Added the client-side `-weather` developer command to generate or clear weather effects, with optional particle density, without a server packet. [PR #140](https://github.com/MobileUO/MobileUO/pull/140)

## 1.0.38 - 12/14/26
* ***Feature:*** Added support for the `hitbox` and `onclick` server gump commands, allowing invisible buttons and interaction with existing gump controls. Ported from [TazUO PR #1271](https://github.com/PlayTazUO/TazUO/pull/1271). [PR #132](https://github.com/MobileUO/MobileUO/pull/132)
* ***Fix:*** Corrected click detection on the bottom edges of short server gump backgrounds and outside the bounds of untiled `ResizePic` pieces. Ported from [TazUO PR #1280](https://github.com/PlayTazUO/TazUO/pull/1280). [PR #135](https://github.com/MobileUO/MobileUO/pull/135)

## 1.0.37 - 11/18/26
* ***Feature:*** Added the ability to import game client files from a local ZIP archive directly from the server configuration screen. [PR #128](https://github.com/MobileUO/MobileUO/pull/128)
* ***Improvement:*** ZIP extraction runs in the background and displays percentage progress. Other configuration buttons are disabled during import to prevent conflicting operations. [PR #129](https://github.com/MobileUO/MobileUO/pull/129) [PR #130](https://github.com/MobileUO/MobileUO/pull/130)

## 1.0.36 - 11/14/26
* ***Fix:*** Fixed a stack overflow when rendering large amounts of HTML text with the Blind font, observed in UOAlive's global chat gump. [PR #125](https://github.com/MobileUO/MobileUO/pull/125)

## 1.0.35 - 10/20/26
* ***Build:*** Added a dedicated production build and release workflow for master alongside the MandoUO development workflow. [PR #117](https://github.com/MobileUO/MobileUO/pull/117)
* ***Build:*** Separated Android package names: `net.mandaria.mobileuo` for production and `net.mandaria.mandouo` for development.
* ***Build:*** Added a production Android build-number offset to keep production updates compatible with previously installed builds.
* ***Build:*** Development version tags and releases now end in `-dev`. Release notes are truncated when necessary to stay within Discord message limits; production Discord announcements were re-enabled.
* ***Documentation:*** Updated repository and wiki links and synchronized production and development branches.

## 1.0.34 - 10/10/26
* ***Fix:*** The Assistant gump is brought to the front when the Assistant is re-enabled. [PR #115](https://github.com/MobileUO/MobileUO/pull/115)

## 1.0.33 - 10/08/26
* ***Feature:*** Backported ClassicUO's support for showing all inventory slots on the paperdoll. [PR #113](https://github.com/MobileUO/MobileUO/pull/113) [PR #114](https://github.com/MobileUO/MobileUO/pull/114)

## 1.0.32 - 10/08/26
* ***Fix:*** Restored lighting rendering and corrected light hues and ambient lighting. [PR #111](https://github.com/MobileUO/MobileUO/pull/111)
* ***Fix:*** Corrected the Walk and Run commands produced when recording Assistant macros. [PR #112](https://github.com/MobileUO/MobileUO/pull/112)

## 1.0.31 - 08/21/26
* ***Fix:*** Fixed an inverted timer check that prevented Assistant script Walk and Run commands from executing. [PR #106](https://github.com/MobileUO/MobileUO/pull/106)

## 1.0.30 - 08/14/26
* ***Feature:*** Added an option to draw a subtle dark outline around text in the alternate journal for improved readability. [PR #104](https://github.com/MobileUO/MobileUO/pull/104)
* ***Fix:*** Restored the Assistant's Search New Containers setting check, preventing unwanted opening of containers such as trapped pouches and bags of sending when the option is off. [PR #105](https://github.com/MobileUO/MobileUO/pull/105)

## 1.0.29 - 07/23/26
* ***Fix:*** Corrected transparency issues affecting popup menus and hitboxes by restoring the original alpha blending mode while retaining texture atlas insets. [PR #103](https://github.com/MobileUO/MobileUO/pull/103)

## 1.0.28 - 07/20/26
* ***Feature:*** Added optional text borders to the `htmlgump` server gump command. [PR #102](https://github.com/MobileUO/MobileUO/pull/102)

## 1.0.27 - 07/10/26
* ***Fix:*** Made the `mobtypes.txt` parser tolerate additional spaces in client data, as encountered in UOAlive's 7.0.116.0 client. [PR #101](https://github.com/MobileUO/MobileUO/pull/101)

## 1.0.26 - 06/30/26
* ***Fix:*** Corrected line wrapping in the alternate journal. [PR #100](https://github.com/MobileUO/MobileUO/pull/100)

## 1.0.25 - 06/24/26
* ***Feature:*** Added a Quit button to the menu for shards that do not provide one on their login screen. [PR #99](https://github.com/MobileUO/MobileUO/pull/99)
* ***Fix:*** Preserved custom shard skill names by preventing the Assistant's default skills file from overwriting names read from `skills.mul`. [PR #98](https://github.com/MobileUO/MobileUO/pull/98)
* ***Fix:*** Improved smooth texture filtering when using texture atlases, reducing hard edges and texture bleeding without introducing dark borders around land tiles. [PR #97](https://github.com/MobileUO/MobileUO/pull/97)
* ***Build:*** Corrected how the release workflow finds the previous ClassicUO-based MobileUO version.

## 1.0.24 - 06/15/26
* ***Fix:*** Updated the UO Renaissance game-file downloader to support its new `uorenn.com` domain. [PR #96](https://github.com/MobileUO/MobileUO/pull/96)

## 1.0.23 - 05/08/26
* ***Build:*** Version bump to test the GitHub release workflow; no gameplay changes.

## 1.0.22 - 05/08/26
* ***Build:*** Removed a trailing newline from the version number file that prevented release notes from being generated correctly.

## 1.0.21 - 05/05/26
* ***Fix:*** Corrected rendering of characters sitting on chairs and stools. [PR #95](https://github.com/MobileUO/MobileUO/pull/95)
* ***Fix:*** Corrected transparency of Assistant gumps. [PR #94](https://github.com/MobileUO/MobileUO/pull/94)
* ***Fix:*** Prevented an infinite loop when a sprite is larger than the texture atlas and improved tracking of the active atlas. [PR #92](https://github.com/MobileUO/MobileUO/pull/92)

## 1.0.20 - 04/05/26
* ***Performance:*** Improved asset I/O using pointer-based optimizations contributed by bittiez. [PR #86](https://github.com/MobileUO/MobileUO/pull/86)
* ***Fix:*** Corrected a null texture issue associated with the asset-loading changes. [PR #86](https://github.com/MobileUO/MobileUO/pull/86)

## 1.0.19 - 04/03/26
* ***Fix:*** Corrected sound playback, including high-pitched noise from incorrect sample counts, channel handling, and stereo clip lengths. [PR #87](https://github.com/MobileUO/MobileUO/pull/87)
* ***Documentation:*** Added Assistant AGPLv3 licensing and accompanying license files. [PR #83](https://github.com/MobileUO/MobileUO/pull/83)

## 1.0.18 - 02/23/26
* ***Fix:*** Restored fullscreen behavior on Android devices where the notification/status bar remained visible unexpectedly. [PR #78](https://github.com/MobileUO/MobileUO/pull/78)

## 1.0.17 - 02/20/26
* ***Feature:*** Added an option to make the system chat text box twice as large for easier tapping on mobile. [PR #53](https://github.com/MobileUO/MobileUO/pull/53)
* ***Feature:*** Added an option to disable automatic display of the debug console when an error occurs. [PR #77](https://github.com/MobileUO/MobileUO/pull/77)
* ***Feature:*** Added a MobileUO menu option to enable the Unity profiler for performance troubleshooting. [PR #62](https://github.com/MobileUO/MobileUO/pull/62)
* ***Performance:*** Reduced allocations during rendering and improved frame-level rendering statistics. [PR #62](https://github.com/MobileUO/MobileUO/pull/62)
* ***Fix:*** Prevented attempts to draw zero-height rectangles when rendering split mobile sprites. [PR #52](https://github.com/MobileUO/MobileUO/pull/52)
* ***Update:*** Upgraded Unity to 6000.3.8f1 and moved ClassicUO.Resources to .NET Standard. [PR #71](https://github.com/MobileUO/MobileUO/pull/71)
* ***Build:*** Removed 32-bit ARM Android builds; Android builds now target ARM64.

## 1.0.16 - 10/01/25
* ***Performance:*** Reworked the rendering batcher to more closely follow XNA's batching approach and reduce per-frame allocations. [PR #47](https://github.com/MobileUO/MobileUO/pull/47) [PR #49](https://github.com/MobileUO/MobileUO/pull/49)
* ***Performance:*** Optimized render-list processing, mesh handling, index buffers, and game timing allocations; added profiler instrumentation. [PR #42](https://github.com/MobileUO/MobileUO/pull/42) [PR #43](https://github.com/MobileUO/MobileUO/pull/43) [PR #44](https://github.com/MobileUO/MobileUO/pull/44) [PR #45](https://github.com/MobileUO/MobileUO/pull/45)

## 1.0.15 - 09/11/25
* ***Feature:*** Added a close button to the Grid Loot gump. [PR #40](https://github.com/MobileUO/MobileUO/pull/40)
* ***Feature:*** Added Zoom In and Zoom Out to the world map's context menu. [PR #41](https://github.com/MobileUO/MobileUO/pull/41)

## 1.0.14 - 08/29/25
* ***Fix:*** Corrected loading of item amounts in Assistant organizer lists.

## 1.0.13 - 08/27/25
* ***Feature:*** Added an option to require double-clicking an item in the Grid Loot gump before looting it. [PR #39](https://github.com/MobileUO/MobileUO/pull/39)
* ***Fix:*** Hide the Assistant gump when the Assistant is disabled.
* ***Fix:*** Submit pet and skill-group renames correctly when using the on-screen keyboard.

## 1.0.12 - 08/25/25
* ***Fix:*** Corrected mouse and touch coordinates when the game viewport is moved on the screen. [PR #38](https://github.com/MobileUO/MobileUO/pull/38)
* ***Fix:*** Corrected conversion of Dropbox sharing links into direct download links.
* ***Improvement:*** Reorganized MobileUO menu options into labeled groups.

## 1.0.11 - 08/21/25
* ***Update:*** Version-only bump; no additional changes since 1.0.10.

## 1.0.10 - 08/19/25
* ***Build:*** Corrected APK signing so release builds use the configured keystore.

## 1.0.9 - 08/19/25
* ***Fix:*** Restored Smooth texture filtering. [PR #37](https://github.com/MobileUO/MobileUO/pull/37)
* ***Fix:*** Corrected Force Use XBR for textures drawn through the DrawTexture rendering path. [PR #36](https://github.com/MobileUO/MobileUO/pull/36)
* ***Build:*** Corrected a workflow issue that could leave builds in development mode.

## 1.0.8 - 08/18/25
* ***Fix:*** Closing a gump using a two-finger tap no longer requires the second finger to be inside the gump. [PR #35](https://github.com/MobileUO/MobileUO/pull/35)
* ***Build:*** Corrected rebuilding of ClassicUO resource files.

## 1.0.7 - 08/15/25
* ***Fix:*** Corrected clipping of large mobiles through the ground. [PR #34](https://github.com/MobileUO/MobileUO/pull/34)

## 1.0.6 - 08/14/25
* ***Fix:*** Changed map loading to avoid unmanaged memory allocation, addressing out-of-memory errors while opening treasure maps. [PR #33](https://github.com/MobileUO/MobileUO/pull/33)

## 1.0.5 - 08/14/25
* ***Feature:*** Added an in-game debug console that opens on errors and allows stack traces to be copied or emailed.
* ***Feature:*** Added Show Console to the MobileUO menu, improved touch scrolling in the console, and made it closable with a right-click or two-finger press.
* ***Feature:*** Added a Help button linking to the MobileUO wiki.
* ***Build:*** Added Discord release announcements and improved Unity build caching and build-number handling.
* ***Improvement:*** Made the MandoUO development build naming clearer.

## 1.0.4 - 07/28/25
* ***Fix:*** Corrected Assistant text box, checkbox, and clipping rendering while using sprite sheets.
* ***Improvement:*** The internal Assistant is now always available in the client.

## 1.0.3 - 07/22/25
* ***Performance:*** Introduced texture-atlas (sprite sheet) rendering and reworked the Unity batcher, with runtime controls for sprite sheets and atlas size. [PR #22](https://github.com/MobileUO/MobileUO/pull/22)
* ***Feature:*** Added an option to use the in-game FPS slider instead of the fixed 30 and 60 FPS settings. [PR #23](https://github.com/MobileUO/MobileUO/pull/23)
* ***Improvement:*** Changed the default scale to 1.25 and the default game-file download port to 80.
* ***Fix:*** Corrected stretched land tiles, shadow orientation, spell effects, cursor effects, clipping, and pixel alignment with the new rendering implementation. [PR #22](https://github.com/MobileUO/MobileUO/pull/22)
* ***Fix:*** Corrected mini radar map rendering, shop gump drawing order, rotated graphics, and corpse/mobile sprite rendering with sprite sheets. [PR #26](https://github.com/MobileUO/MobileUO/pull/26) [PR #28](https://github.com/MobileUO/MobileUO/pull/28) [PR #29](https://github.com/MobileUO/MobileUO/pull/29) [PR #31](https://github.com/MobileUO/MobileUO/pull/31)
* ***Fix:*** Corrected a crash when using the Quit button on the UO Renaissance login screen. [PR #25](https://github.com/MobileUO/MobileUO/pull/25)
* ***Improvement:*** Refactored Texture2D to make Unity calls safer. [PR #27](https://github.com/MobileUO/MobileUO/pull/27)
* ***Build:*** Introduced automated Android builds, the dedicated VersionNumber.txt file, versioned and bleeding-edge GitHub releases, and automatic release notes. [PR #32](https://github.com/MobileUO/MobileUO/pull/32)

## 1.0.2 - 05/19/25
* ***Fix:*** Corrected world map facet switching.
* ***Fix:*** Corrected an error when leaving one shard and loading another.
* ***Fix:*** Corrected character profile import on iOS by using the appropriate file type identifier.
* ***Fix:*** Prevented a potential null-reference error with two-finger touch and made pinch zoom smoother.
* ***Performance:*** Reworked sound loading to reduce redundant array allocations. [PR #15](https://github.com/MobileUO/MobileUO/pull/15)

## 1.0.1 - 04/21/25
* ***Update:*** Updated the ClassicUO base from the 2020-era implementation through 1.1.0.178 (March 14, 2025), bringing in several years of upstream changes. [PR #1](https://github.com/MobileUO/MobileUO/pull/1)
* ***Feature:*** Added character profile import and export from the server configuration screen. [PR #6](https://github.com/MobileUO/MobileUO/pull/6)
* ***Fix:*** Preserved character profiles when deleting game data so users can update or reinstall shard files without losing settings. [PR #5](https://github.com/MobileUO/MobileUO/pull/5)
* ***Feature:*** Made supported server configurations editable and moved the configuration list to a GitHub-hosted source.
* ***Improvement:*** Updated the splash screen background and How to Play wiki link.
* ***Fix:*** Corrected view scale after death. [PR #12](https://github.com/MobileUO/MobileUO/pull/12)
* ***Fix:*** Restored world map and mini radar map rendering, gump clipping and ordering, and viewport scaling, zooming, and mouse/touch input after the ClassicUO upgrade.
* ***Fix:*** Corrected mobile names, health indicators, overhead name placement, item dragging and coarse/fine item selection.
* ***Fix:*** Corrected depth ordering for mobiles and world objects, certain animation and tile rendering issues, and weather and radar colors.
* ***Fix:*** Restored music playback, corrected errors when stopping sounds, and repaired Assistant scrolling, macro selection, and gump transparency.
* ***Build:*** Removed obsolete symlinks and submodules, reorganized the ClassicUO source, added development/production build settings, and improved Visual Studio 2022 project support.

## 0.9.0 - 02/19/26 (legacy master)
* ***Note:*** Parallel legacy master version, not a dev release. The [version commit](https://github.com/MobileUO/MobileUO/commit/7910533f1bbf5cd33a3b3ebd3aa029914cae4ebe) deliberately set the version below dev's 1.0.x series. The [production release](https://github.com/MobileUO/MobileUO/releases/tag/v0.9.0) was published October 16, 2026.
* ***Update:*** Updated the legacy client to Unity 6000.3.8f1 and fixed music playback. [PR #70](https://github.com/MobileUO/MobileUO/pull/70) [PR #73](https://github.com/MobileUO/MobileUO/pull/73)
* ***Feature:*** Backported character profile import/export and preservation when deleting game data, editable supported server configurations, and the updated splash screen and wiki links. [PR #74](https://github.com/MobileUO/MobileUO/pull/74)
* ***Feature:*** Backported the large chat input option, in-game FPS slider, world map zoom controls, Grid Loot close button and optional double-click looting, and the debug console with error reporting. [PR #74](https://github.com/MobileUO/MobileUO/pull/74)
* ***Fix:*** Backported fixes for pet and skill-group renaming, organizer amounts, Assistant visibility, direct ZIP download links, and sound disposal. [PR #74](https://github.com/MobileUO/MobileUO/pull/74)
* ***Fix:*** Corrected Android fullscreen/status bar behavior. [PR #79](https://github.com/MobileUO/MobileUO/pull/79)
* ***Build:*** Added production Android builds under `net.mandaria.mobileuo` with a separate build-number offset and ARM64-only support. [PR #117](https://github.com/MobileUO/MobileUO/pull/117)
* ***Documentation:*** Updated licenses to include AGPLv3 coverage of the Assistant.

## 0.75 - 08/05/24
* ***Fix:*** Updated Unity to 2022.3.40f1 to address an Android bug.

## 0.70 - 07/15/24
* ***Change:*** Removed ClassicUO donation links from the login screen to address an App Store review rejection.

## 0.7 - 07/14/24
* ***Feature:*** Enabled iOS file sharing and document browsing so users can manage game files on-device or from a desktop.
* ***Feature:*** Added Unchained to the supported server list.
* ***Fix:*** Corrected Dropbox ZIP downloads and an iOS post-build compilation error.
* ***Update:*** Updated the UOAlive client configuration and upgraded the Unity engine to the 2022.3 LTS series.

## 0.6 - 10/02/23
* ***Feature:*** Added support for downloading updated supported server configurations.
* ***Fix:*** Corrected ZIP extraction when files already exist.
* ***Change:*** Disabled editing of supported server configurations.

## 0.53 - 08/12/23
* ***Feature:*** Added UOAlive to the supported server list.
* ***Change:*** Removed Unity Services and applied miscellaneous fixes.

## 0.51 - 08/11/23
* ***Fix:*** Recognize ZIP files when the download URL includes additional parameters, allowing Dropbox links to work.
* ***Update:*** Updated Unity and project packages.

## 0.5 - 04/27/23
* ***Update:*** Upgraded Unity through 2022.2.16f1 and added Unity Analytics and Cloud Diagnostics packages.
* ***Feature:*** Added support for downloading game data from ZIP archives (May 12, 2023).
* ***Improvement:*** Added touchscreen keyboard handling for editable books and upgraded Unity to 2022.2.19f1.
* ***Note:*** The version was first recorded as `.5` on April 27 and normalized to `0.5` on [May 12](https://github.com/MobileUO/MobileUO/commit/d52bab9a).

## 0.3 - 06/20/22
* ***Feature:*** Added a Joystick Cancels Follow preference.
* ***Fix:*** Corrected mobile joystick behavior on iPad Pro and joystick dragging at different UI scales.
* ***Fix:*** Applied a workaround for distorted or clicking sound effects.
* ***Update:*** Set Android target API to 30 and iOS architecture to ARM64.
* ***Update:*** Upgraded the Unity project and removed the old debug plugins.

## 0.28 - 08/30/20
* ***Update:*** Updated ClassicUO and Unity to 2019.4.8f1.
* ***Fix:*** Corrected SpriteFont rendering and handled exceptions when querying Android external storage.

## 0.27 - 07/18/20
* ***Feature:*** Added pinch-to-scale support for the game viewport.
* ***Feature:*** Added an Android option to store game data on external storage.
* ***Feature:*** Added an Add Button option to the Assistant Hotkeys tab and an on-screen Escape button.
* ***Improvement:*** Only show modifier key buttons while in game.
* ***Fix:*** Deleting server files no longer removes character profile data.

## 0.26 - 07/15/20
* ***Feature:*** Added a preference to enlarge small gump buttons, useful for runebooks.
* ***Feature:*** Added an advanced preferences toggle and an optional runtime inspector for debugging.
* ***Fix:*** Corrected two-finger closing of Grid Loot, joystick option color, and empty Assistant XML files.
* ***Improvement:*** The Assistant remembers its minimized state between sessions.
* ***Update:*** Allowed .rle and .txt client data files and upgraded ClassicUO and Unity to 2019.4.3f1.
* ***Change:*** Removed Outlands from supported configurations because MobileUO connections were blocked.

## 0.25 - 07/08/20
* ***Feature:*** Added the built-in Assistant and its default configuration files.
* ***Feature:*** Added optional on-screen modifier key buttons and the ability to disable the touchscreen keyboard when using a physical keyboard.
* ***Fix:*** Restored emotes, party chat, and other chat modes.
* ***Feature:*** Added a Show Debug Console preference.
* ***Improvement:*** Simplified two-finger tap detection and deferred iOS bottom-edge system gestures.
* ***Fix:*** Validated essential game files before launching the client, allowed empty download-server fields when files are already present, and made file-loading tasks sequential.
* ***Fix:*** Corrected rendering artifacts around undrawn areas, such as black tiles surrounding caves.
* ***Update:*** Updated ClassicUO.

## 0.24 - 07/02/20
* ***Feature:*** Added coarse/fine selection for items in containers.
* ***Feature:*** Added joystick dead-zone and run-threshold preferences, touch visualization, and additional scale sizes (50 and 75).
* ***Feature:*** Added a Back button during downloads and a Force Use XBR preference.
* ***Feature:*** Added UO Renaissance to the supported server configurations.
* ***Fix:*** Corrected Outlands shard-type detection, improved download request timeout handling, and addressed potential texture creation and world map crashes.
* ***Performance:*** Removed unnecessary scaling of the world viewport render texture and improved JSON loading.
* ***Update:*** Updated ClassicUO; attempted to improve XBR compatibility on GLES2 devices.

## 0.23 - 06/25/20
* ***Feature:*** Added a cellular data warning and support for obtaining server connection details and client version from CoreServer.
* ***Feature:*** Added preset supported server configurations, initially including Outlands.
* ***Feature:*** Added a Login button in the mobile menu and a two-finger tap gesture to close gumps.
* ***Fix:*** Restored XBR filtering, corrected world map colors and resizing, and moved map loading back to a background task.
* ***Fix:*** Improved touch dragging reliability and corrected the close-button preference and default custom joystick position.
* ***Update:*** Updated ClassicUO.

## 0.22 - 06/15/20
* ***Feature:*** Redesigned the top-right menu and added joystick opacity and Use Mouse on Mobile options.
* ***Feature:*** Added a Smooth/Sharp texture filtering toggle and displayed the app version on the server selection screen.
* ***Update:*** Updated ClassicUO.

## 0.21 - 06/07/20
* ***Fix:*** Improved hue rendering by correcting texture filtering, orientation, and pixel format.

## 0.20 - 06/06/20
* ***Feature:*** Added customizable movement joystick position and scale.
* ***Feature:*** Added a target FPS option and an in-game debug console that appears on errors.
* ***Feature:*** Added a Use Encryption toggle to server configuration.
* ***Change:*** Hid the Patreon button on iOS.

## 0.19 - 05/23/20
* ***Feature:*** Implemented mobile multi-touch support and optional close buttons on gumps.
* ***Fix:*** Corrected dragging of spellbook icons and other controls, and made scale changes apply immediately.
* ***Fix:*** Addressed a potential null-reference error.
* ***Update:*** Updated ClassicUO and Unity to 2019.3.14f1 and assigned Android app icons.

## 0.18 - 05/10/20
* ***Feature:*** Added Patreon and Discord buttons to the server configuration screens.
* ***Feature:*** Added support for HTTPS game-file downloads and port 443.
* ***Improvement:*** The login screen Quit button returns to server selection; improved detection of older shards for the legacy status gump.
* ***Fix:*** Reset download counters after exiting the download screen, improved server directory-listing compatibility, and allowed marking files as downloaded when files already exist.
* ***Improvement:*** Improved resource disposal when leaving the client.
* ***Update:*** Updated ClassicUO and Unity to 2019.3.13f1 and assigned iOS app icons.

## 0.17 - 04/27/20
* ***Fix:*** Improved hue accuracy and corrected desktop modifier-key handling.
* ***Fix:*** Prevented the screen from sleeping during downloads and addressed a potential touchscreen keyboard dismissal issue.
* ***Update:*** Replaced native zlib with a managed implementation, restored UltimaLive changes, and updated ClassicUO.

## 0.16 - 04/22/20
* ***Update:*** Updated the ClassicUO development base.

## 0.15 - 04/17/20
* ***Fix:*** Corrected a texture allocation memory leak while resizing the game viewport.
* ***Fix:*** Addressed a download issue related to .app files in the game directory on macOS.
* ***Improvement:*** Enlarged the viewport resize control on mobile.

## 0.14 - 04/17/20
* ***Improvement:*** The download screen shows all requested files and their progress; failed downloads are retried up to three times.
* ***Fix:*** Reduced concurrent downloads to improve download stability.

## 0.13a - 04/15/20
* ***Feature:*** Added configurable ports for the game server and game-file download server.
* ***Fix:*** Corrected port labels intercepting input clicks and removed download timeouts that could interrupt large files.
* ***Fix:*** Improved cleanup when running the client multiple times and displayed client launch exceptions with an option to return to server configuration.
* ***Change:*** Removed the Razor plugin path from default plugin settings.

## 0.11 - 04/10/20
* ***Feature:*** Added a Mark Files as Downloaded button and options to invert or disable scissoring on mobile devices.
* ***Feature:*** Added support for older ARMv7 Android devices.
* ***Change:*** Deleting a server configuration also deletes its associated files.
* ***Feature:*** Added a Patreon button and project documentation updates.

## 0.1 - 04/05/20
* ***Feature:*** Initial intentionally versioned MobileUO build, based on the Unity port of ClassicUO.
* ***Feature:*** Added native touchscreen keyboard input and automatic submission of mobile chat.
* ***Fix:*** Improved sound disposal, Outlands shard detection, and mobile movement input.
* ***Fix:*** Displayed download failures with a Back button to return to server configuration.
* ***Update:*** Updated ClassicUO and enabled engine-code stripping for builds.
