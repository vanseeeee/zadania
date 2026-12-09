# Modules A and B — UI improvements

Base revision: `ba35111f591494a659b5849424f994f4e68d974b`.

## Scope
Only module B interface code and its scene builder have changed. Module A's existing organized asset structure is retained. Modules C and later remain untouched.

## Changes
- Move the six crafting category buttons into the toggleable craft UI so the category controls follow the anvil / C-key visibility state.
- Open the Tools section each time the crafting UI is reopened, while resetting previous detail panels.
- Toggle the crafting UI with **C**; preserve anvil button behavior.
- Toggle a selected crafting item detail panel on repeated clicks.
- Prevent pause from being toggled over the game-over overlay; F11 game-over remains supported.
- Restrict integer-valued map sliders to whole numbers.
- Save UI key binding selections across restarts using PlayerPrefs and cancel a pending rebind with Escape. Actual gameplay input remapping is not part of module B.
- Prevent click-through on settings, map configuration and crafting panels.
- Offer 720p, 900p, 1080p, 1440p and 4K (all 16:9) resolution choices.

## How to regenerate and test
1. Open the project with the Unity editor version in `ProjectSettings/ProjectVersion.txt`.
2. Run **Tools > Build Competition Project**. This regenerates the two scenes and attempts a Windows build and Unity package export.
3. Open **MainMenu**: verify Play -> map configuration -> Game; Settings sliders, drop-downs, localization and 16:9 scaling.
4. In **Game**, click the anvil and press **C** to open/close crafting; switch between the six categories, click an item twice, and reopen to see Tools selected.
5. Check Pause/Escape, then F11 for Game Over. Confirm Escape does not open pause over Game Over.
6. Rebind a key in Settings, reopen the scene and verify the selected key is restored. Press Escape during selection to cancel.
7. Check that clicking on a modal background does not activate hidden controls underneath.
8. Test 1280×720, 1920×1080 and 3840×2160 aspect layouts.

**Limitations:** The Unity editor/build pipeline was not available in the connected chat environment; changes are source-level, not runtime-verified. No claim is made that modules A and B meet every scoring criterion yet.
