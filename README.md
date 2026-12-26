# War Council AI · PoE 2

[Русская инструкция](README.ru.md) · [Download ZIP](https://github.com/Strazhzhizni/poe2-war-council/archive/refs/heads/main.zip) · [Report a problem](https://github.com/Strazhzhizni/poe2-war-council/issues)

**Which seven squads should you bring when the siege engine takes the eighth slot?** Compare a two-row formation against the enemy, then move the siege engine to its actual slot to recalculate the lineup using your reserve.

![War Council sample formation with a siege engine](preview.png)

## Try a battle in under a minute

1. Download and **extract the entire ZIP**. Keep the two JavaScript files beside the HTML files.
2. Open **Army.html** in Chrome or Edge. Open **Army.ru.html** for Russian.
3. Click **Try sample battle** to experiment without replacing your saved troops. Click again to return.
4. For a real fight, open **Reserve and screenshots**. Import overlapping PNGs, check names and counts, then apply. Repeated unit types replace earlier counts.
5. Under **Enemy and threats**, load the mission preview with two rows of enemy cards. Check the detected troops, siege requirement and minimum power against the game. A deployed battlefield view is a different screen.
6. Move the siege engine on the friendly board. Review swaps and counters, then deploy manually in game.

## Optional Windows capture

On Windows x64, with the .NET Framework compiler and Edge WebView2 Runtime, run **Start.cmd**. The first run downloads Microsoft.Web.WebView2 1.0.2903.40 from NuGet and builds Army.cs locally. The command uses a process-only PowerShell execution policy override for Build.ps1. Review the scripts before running. For Russian, click Русский inside the app.

**F6** captures the reserve and **F7** captures the enemy. Change or disable either key in the top bar. Capture uses fixed rectangles on a 1920×1080 primary display. Keep the window outside the capture area or minimize it. Other resolutions, UI scales and languages may affect recognition. Use manual entry when a portrait or count is uncertain.

## How it works

The planner uses local image matching and a rule-based score for power, traits, counters and placement. No AI service, account or API key is required. The name AI refers to the advisor. It cannot guarantee a win. The roster includes 77 unit types. Recognition has fewer reference examples and can miss unfamiliar units. Browser and desktop profiles save progress separately.

The app processes images locally. Folder watch reads new PNGs in the folder you choose, so use a dedicated folder and stop watching after import. It does not read game memory or issue game commands. Avoid sharing full screenshots with chat or account details in bug reports.

## Checks and credits

The included browser smoke test runs by appending `#test` to either local HTML URL. A passing tab is titled ARMY_PASS. A local Windows fixture test recognized 23 reserve entries and eight enemy groups totaling 991 power, and exercised all eight siege positions. Private test screenshots are excluded. Results on other layouts may differ.

Independent fan project, developed with AI assistance. Unaffiliated with Grinding Gear Games. Path of Exile and game art belong to their respective owners. [Unit reference and names](https://poe2db.tw/us/Conquerors_of_Wraeclast) · [Formation reference](https://poexile.com/factions/guide/your-army/).
