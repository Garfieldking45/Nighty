namespace Nighty.Models;

public sealed record ChangelogEntry(string Version, string Date, string[] Changes)
{
    public string Header => $"{Version}  ·  {Date}";
    public string Body => string.Join("\n", Changes.Select(c => "•  " + c));
}

/// <summary>What changed in each release, newest first. Add a new entry at the top for every version bump.</summary>
public static class Changelog
{
    public static readonly IReadOnlyList<ChangelogEntry> Entries = new ChangelogEntry[]
    {
        new("2.5.2", "2026-12-21", new[]
        {
            "Fixed: the Auto Clicker with HitFix no longer costs Roblox frames. It used to raise all of Nighty above Roblox, put its clicker into Windows' real-time multimedia class, lock it to one core and busy-wait through every press, using about a quarter of a CPU core and dropping Roblox from 120 to about 60-75 FPS while clicking. It now uses about a twentieth of a core with the same timing (every click still within 1 ms of its moment)",
            "Fixed: Roblox launched through a Froststrap that installs into AppData\\Roaming is now recognised. Before, Nighty ignored it, so Roblox priority and \"no Windows throttling\" from the FPS boost were never applied, the log filled with a line every 3 seconds, and the FPS cap check, cursor and font mods looked in the wrong folder",
            "Fixed: if something resets Roblox's priority or throttling after the FPS boost set it, Nighty now notices within a few seconds and puts it back (and writes it in the log). Closing Nighty still restores Roblox's original values",
        }),
        new("2.5.1", "2026-11-02", new[]
        {
            "Fixed: Aim assist > Apply no longer slows your mouse everywhere. It used to write the pointer speed to Windows for good, ignoring \"only in Roblox\" and the slot-1 slowdown. Now, with \"only in Roblox\" on, Apply changes nothing in Windows until Roblox is in front, and with the slot-1 slowdown on it never touches your normal pointer speed. If an earlier Apply left your mouse slow, pressing Apply again puts your original speed back",
        }),
        new("2.5.0", "2026-11-01", new[]
        {
            "Gaming is now one page with one button: \"Click to boost FPS\". It switches on only what measurably helps Roblox on your PC (dedicated graphics card, no 60 FPS cap, maximum-performance power, no Windows throttling, Roblox priority, Windows Game Mode, Game DVR off), shows what each one did or why it was skipped, and \"Undo everything\" puts it all back",
            "Fixed: the FPS cap and graphics-card settings are now written before Roblox starts and kept while the boost is on, and rewritten when Roblox updates. Before, they were applied after Roblox had already launched and removed when it closed, so with automatic Game Mode they never took effect",
            "Removed things that did nothing for Roblox or made it worse: slowing other programs (it could lag mouse software and make browser music choppy), trimming memory, the 1 ms timer request, keep-awake, the Windows comfort tweaks, and the Plan, Overview, Benchmark and Cleaner screens. The shader-cache cleaner option is no longer ticked by default because deleting those caches causes stutter",
            "New look: the sidebar is replaced by a top bar of pills (Combat, Gaming, Tools, Media, Settings) with a second row for the pages inside Tools and Media, a search box (Ctrl K) and a status bar at the bottom that always shows Roblox, the FPS boost and the clicker",
            "Combat now has an Aim assist tab: the pointer controls that used to be on Utility > Tracking Helper (slow pointer in slot 1 while clicking, pointer speed, acceleration, scroll and double-click speed, sensitivity calculator, mouse test pad). The aim shake was removed",
            "Removed the whole Utility page (Brightness, Best DNS, QoS Policy, Stretched resolution; the Movement Helper went with it). Nighty no longer changes any of them. If you had applied a DNS, QoS policy or resolution from it, undo it in Windows settings; the Movement Helper's keyboard changes are put back at the next start",
            "Combat: removed Auto stop, Clicks per hit and Presets. Randomize stays, and bursts, time limits and start delays are switched off so nothing keeps running unseen",
            "Utility: removed the Movement Helper (left+right / forward+back handling, the Sticky/Filter/Toggle Keys shortcuts and fast key repeat); anything it had changed in Windows is put back at start. Pointer is now part of the Tracking Helper tab, under the aim shake",
            "Extras: Auto fish and every hotbar macro are now drop-downs, closed by default, with the on/off tick in the header",
            "The boost is off on a fresh install and starts only when you press the button. If it was on when Nighty last closed, it switches itself back on at start",
        }),
        new("2.4.0", "2026-10-31", new[]
        {
            "New Editor page: a simple video editor with a timeline for videos, pictures, title cards and music, trim and split, and export to a video file",
            "New Music page: play songs from your PC or YouTube, with a library, shuffle, repeat and volume",
            "New overlays: Picture, Video (loops, can be muted), Music (what is playing) and Server (Roblox server address, region and your ping to it, read from Roblox's own log)",
            "Tracking Helper: new aim shake, small hand-like mouse movements that always return to where they started, with strength, speed and smoothness, optionally only while clicking or on a key",
            "Stretched resolution for the main display: lower or different-shaped resolutions fill the whole screen with no black bars",
            "The sidebar now keeps Settings pinned at the bottom, and many pages got a tidier layout",
        }),
        new("2.3.1", "2026-10-13", new[]
        {
            "Tracking Helper now works like Lyre's: with \"Only while Roblox is in front\" on, your pointer settings switch in the moment Roblox gets focus and Windows' own come back the moment it loses it, with no waiting. These automatic switches are not saved to Windows, so a crash can no longer leave your mouse changed",
            "New: \"Slow down in slot 1 while clicking\". The pointer uses a slow speed only while Roblox is in front, the Auto Clicker is clicking and hotbar slot 1 is selected; in any other slot, or when you are not clicking, it stays at your normal Windows speed. A live line on the tab shows the slot, Roblox focus, clicker and pointer state, so you can see why it is or is not slowing. Press the slot's number key once after starting Nighty so it knows your slot",
            "Closing Nighty puts your pointer speed, acceleration, scroll lines and double-click time back to what Windows had",
            "Removed the mouse-wheel reset of the remembered hotbar slot (camera zoom made the slot unknown and silently switched the slot-1 slowdown off)",
        }),
        new("2.3.0", "2026-10-13", new[]
        {
            "HitFix now follows Lyre's approach: the click timer adapts how long it spins to your PC's real timer overshoot, runs on the fastest processor core (the best-performing cores on hybrid CPUs), and opts out of Windows power throttling so a minimised or background app does not get slowed",
            "The CPS and duty-cycle numbers on the Combat page can now be typed directly (CPS 1 to 100 with one decimal, duty 5 to 95)",
        }),
        new("2.2.0", "2026-10-12", new[]
        {
            "Gaming is now hardware-aware. Nighty reads this PC (processor, every graphics card, memory, storage, displays, Windows, laptop or desktop, power state), measures it live, and builds a personal plan: what would help here, why, how sure it is, what it costs and how it is undone. Things that do not apply to your PC are left out with the reason",
            "Nothing changes until you approve: the new Plan tab has Balanced, Performance and Custom, lets you tick items one by one, and shows the evidence for each. A fresh install applies nothing until a plan is approved; an existing setup keeps its Game Mode choices",
            "New Overview tab: live processor, graphics, memory, disk and power readings with history, which graphics card and display Roblox is really using, and a list of what is measured, what is only a possible cause, and what Nighty cannot see (for example processor temperature). Graphics temperature, clocks and heat slowdown come from the NVIDIA driver when present",
            "Game Mode is safer: every change saves the real original value to disk first, is read back to confirm, and is undone exactly, including after a crash or a restart. If you change a setting yourself while Game Mode is on, Nighty leaves your value alone and says so. Only the Roblox client that is really running is touched (Bloxstrap, Fishstrap, Voidstrap, Froststrap and the official launcher are recognised), and background apps are limited to a short list that never includes Windows, security software, drivers or accessibility tools",
            "Game Mode now skips what would not help or could hurt: no power change on battery, memory trimming only when memory is short, and the 1 ms timer is marked unverified because Windows applies it per program. Windows power mode (Best performance) is used where the High performance plan does not exist",
            "New Benchmark tab: real frame times from Roblox (average FPS, median and 95th-percentile frame time, 1% low), several runs per side, and a comparison that calls a change an improvement only when it is larger than normal run-to-run variation. Runs made under different conditions are flagged as not comparable. Results from PresentMon or CapFrameX can be imported, and typed-in figures are labelled unverified",
            "The FPS cap tweak now explains when a launcher such as Froststrap rewrites Roblox's flag file at each start and would undo it",
            "Diagnostics can be copied or saved with names, folders, e-mail and network addresses removed. Switching a PC tweak off no longer overwrites a value you changed yourself afterwards",
        }),
        new("2.1.1.1", "2026-10-11", new[]
        {
            "Fixed a burst of repeated sound when a page loaded: switches now only make a sound when you use them, and sounds can no longer stack on top of each other",
        }),
        new("2.1.1", "2026-10-11", new[]
        {
            "Seasonal themes: Halloween (now), Thanksgiving (from 1 November) and Christmas (from 1 December) each become the default theme while their season runs, with their own background picture, loading screen and, for Halloween and Christmas, their own sounds (turn on Settings > Sound effects). When a season ends, everyone goes back to the theme they had before. Times are US Eastern",
            "Cursors: a crosshair now shows right away in Roblox, with no restart. Nighty draws it over Roblox until Roblox restarts and loads the picture itself",
            "Game Mode: if Nighty is closed unexpectedly, the next start puts slowed background apps and Roblox back to normal",
            "Settings: new Owner tab for the person who runs Nighty (sign-in; unlocks the seasonal themes at any time and an Owner page with live details, logs and tools)",
        }),
        new("2.1.0", "2026-10-11", new[]
        {
            "Game Mode: new \"Stop Windows throttling Roblox\" option keeps Roblox off efficiency cores and stops Windows coarsening its timers; background apps that wait while you play now also go into efficiency mode, and the list of apps that wait is longer",
            "Tracking Helper: \"Slow down only while swinging\" now goes back to your original Windows pointer speed (not the tracking speed) the moment you stop swinging. Turn on \"Slow down in slot 1\" as well to slow only while swinging in slot 1",
        }),
        new("2.0.9", "2026-10-11", new[]
        {
            "Overlays are rounder: the default corner radius is now 16 px (the Corners setting goes up to 32 px), boxes have a little more padding, and keycaps have softer corners. Existing overlays keep their saved corner setting until you change it or press Reset style",
        }),
        new("2.0.8", "2026-10-11", new[]
        {
            "Discord status now works out of the box: Nighty uses its own Discord application, so there is no application id to enter (you can still enter your own under Settings > Discord)",
            "Updates no longer start a hidden PowerShell window: Nighty swaps its own file and restarts itself, which also avoids false antivirus warnings",
            "Added proper version details to Nighty.exe",
        }),
        new("2.0.7", "2026-10-11", new[]
        {
            "Gaming > Cleaner: nine new things to clean: Chrome, Edge, Brave and Firefox caches, Discord cache, NVIDIA / AMD shader caches, Steam web cache, Windows error reports and Windows Update downloads (needs administrator). Only caches are touched, never passwords, history, cookies or messages. Each one shows what it will remove before anything is deleted",
            "Gaming > PC tweaks: five new tweaks, each revertible: instant menus, skip the startup app delay, no Windows suggestions and tips, Start search on this PC only, and the best-performance visual-effects preset",
        }),
        new("2.0.6", "2026-10-11", new[]
        {
            "Tracking Helper: new \"Slow down only while swinging\" option. The pointer drops to the slow speed only while the Auto Clicker is swinging in Roblox, and returns to your normal speed the moment it stops",
            "Auto Crossbow: the automatic cooldown is now 1350 ms (was 1300). A slightly longer reload gap gave the best hit counts in testing; set your own value with the Cooldown box on the Extras page",
            "Combat: the click duty cycle slider and its + / - buttons now move in steps of 1 instead of 5",
            "Overlays: new Ping adapter option. Pick which network adapter (for example Ethernet or Wi-Fi) the Ping overlay measures through, or leave it on Automatic",
            "Fixed Bow Switch (Auto mode) typing slot numbers and clicking into other windows: it now checks that Roblox is in front before every switch, even while the Auto Clicker is paused behind another window",
            "Fixed Auto Crossbow and Auto Whim running together letting the Auto Clicker click into a shot: shots are now counted, so one finishing no longer clears the other",
        }),
        new("2.0.5", "2026-10-10", new[]
        {
            "Calibrate now aims for 34-35 CPS (it only goes lower if your PC cannot deliver that evenly) and also picks the click duty cycle your PC releases most accurately",
            "New Ms's tab: every millisecond timing in one place - the clicker's time between clicks, button held and released (live from CPS and duty cycle), the crossbow / whim shot timings and the fishing cast hold",
            "JinxyClicker's 12 presets (Measured, Ish, Snoopy and more) are on the Ms's tab: one click sets CPS, duty cycle and mode. Speeds above 100 CPS are limited to 100",
        }),
        new("2.0.4", "2026-10-10", new[]
        {
            "Stop in a screen corner: a new failsafe on the Combat page. Throw the mouse into any corner of the desktop and the Auto Clicker stops (on by default; also stops if you start it while the mouse is already in a corner)",
            "New PC tweak \"Remove Roblox's 60 FPS cap\" on the Gaming page: raises Roblox's frame-rate target using its allowed FastFlag, keeps your other flags, is re-applied after Roblox updates and can be reverted",
        }),
        new("2.0.3", "2026-10-10", new[]
        {
            "Auto Crossbow: the Auto Clicker now pauses only until the shot is released, not through the sword swap, so hit reg stays faster while the crossbow is held",
            "Updates are more reliable: the swap retries while Windows or antivirus still holds the file, Nighty always reopens, and the download is checked for size and checksum first",
        }),
        new("2.0.2", "2026-10-10", new[]
        {
            "Fixed Auto Crossbow shots randomly not firing when the Auto Clicker shares its button: the clicker now holds still during the shot instead of clicking into it",
            "Auto Crossbow no longer adds its own swings while the Auto Clicker is already swinging",
            "Crossbow default cooldown raised to 1400 ms, and a new Cooldown setting (Extras page, 0 = automatic) for shots that are swallowed while the weapon is still reloading",
        }),
        new("2.0.1", "2026-10-10", new[]
        {
            "Auto clicker reliability: Stop now waits until the clicker has really stopped, so no click can arrive after you turn it off and a button can never be left held down",
            "Fixed a hold-mode race where a clicker run that was already finishing could stop the next run you had just started",
            "Fixed letting go of the hold key during the gap between two clicks still sending one more click (most noticeable at low CPS)",
            "Waits now wake the moment the clicker is stopped instead of finishing a sleep of up to 15 ms",
            "Removed HitFix's blocking garbage-collection step at every start, which could stall the UI and delay the first click",
            "Auto Crossbow and Auto Whim: the shot now waits longer for the weapon to equip, is held for at least two frames, and pauses before swapping to the sword, so it fires more reliably. Equip delay, Shot hold and Swap delay are adjustable on the Extras page",
            "Added an automated test suite for the clicker (tests folder)",
        }),

        new("2.0.0", "2026-10-10", new[]
        {
            "New shell: custom top bar (breadcrumb, live Clicker / Roblox / Game Mode status, pin, window buttons), a loading screen that reports each real start-up step, and smooth motion everywhere: animated page changes with cards rising in, hover glow and press squish on buttons, sliding switches, an animated sidebar indicator",
            "8 themes (Midnight, Light, Cyberpunk, Monochrome, Ocean, Forest, Sunset, Sakura) that fade into each other, accent swatches, your own colors for every part of the interface that survive theme changes, a contrast warning, a font picker, a background picture (PNG, JPG or animated GIF), optional sound effects, and an Animations switch",
            "Auto clicker, better hit registration: HitFix (time-critical thread pinned to its own core, no long garbage-collection pauses while clicking, exact final wait before every click), Efficient / Balanced / Precise timing, clicks are checked and you are told when Windows blocks them (a game running as administrator), a timing test that reports measured CPS, jitter, average and 99th-percentile error, and the process CPU it used",
            "Auto stop: stop after a number of clicks or a time limit, and a start delay",
            "Gaming: Calm background apps (browsers, launchers and updaters wait while Roblox runs) and Free up memory, with live counters; everything is put back when Game Mode ends",
            "Utility: software brightness boost and dimming, a mouse test pad (real pointer multiplier, acceleration check, polling rate), and QoS 'use on home Wi-Fi and Ethernet'",
            "Mods: change Roblox's cursor and font (Roblox, Bloxstrap, Fishstrap, Voidstrap and Froststrap; originals are saved and restored; put back after updates), a cursor library with 15 designs, brightness and size, a Cursor Builder with layers, glow, outline and rotation, and turning any picture into a cursor with background removal; export PNG and .cur",
            "Macros: record keys and clicks, duplicate, Hold mode, new steps (key combo, auto-click, double click, button down and up, go to a spot with a spot picker), and share macros as a code, a .nightymacro file or a link",
            "Overlays: ready-made and saved presets, show only while Roblox is in front or open, positions inside the Roblox window, per-overlay colors, opacity, corners, border, shadow and labels, CPS layouts (compact, big, graph) and counting source, frame time, ping colors, space and shift on the WASD overlay, side buttons and CPS on the mouse overlay, key press counter",
            "Record: Instant Replay (the last 10 seconds to 2 minutes, kept in memory only) and full screen or Roblox-window recording to H.264 MP4 using GPU screen capture, a clip library, hotkeys, an on-screen note and sound when a clip is saved. Sound is not recorded yet",
            "Settings: Discord status (your own application id), start where you left off, remember window position, support info, plus the Performance tab",
        }),
        new("1.7.0", "2026-10-10", new[]
        {
            "New look matching Lyre: darker palette, rounded cards with icon tiles, accent-bar page titles, a sidebar with version badge, GitHub button and live clicker status",
            "Combat page redone: status card with Start clicking button and live TARGET / MEASURED / DUTY / BUTTON / MODE / CLICKS numbers, big CPS and duty readouts with sliders, Exact / Range switch, and Left / Right / Middle option cards",
            "Settings page now has tabs (Appearance, Startup, Safety, Configuration, Changelog) and accent color swatches that recolour the whole app live",
            "Fixed dropdowns showing raw text such as CrosshairStyleChoice { ... } instead of the option name",
        }),
        new("1.6.2", "2026-10-10", new[]
        {
            "Hotbar macros now follow Nexus's sequences and timings: keys are sent as hardware scancodes, the sword is swung the instant its key goes down, and Lasso places five blocks",
            "Auto Crossbow: block slot (does nothing while your blocks are selected), plus Toggle / Hold / Press modes on every hotbar macro",
            "Hold macros stop the moment you let go of the key",
            "Auto clicker timing reworked like Nexus: clicks per hit share the period, holds are at least 4 ms, a Randomize option varies the gaps, and a stall resyncs instead of bursting",
        }),
        new("1.6.1", "2026-10-10", new[]
        {
            "Auto Crossbow replaces Bow Switch: a hold-key hotbar macro that fires the crossbow, swaps to the sword, clicks through the cooldown and repeats",
        }),
        new("1.6.0", "2026-10-10", new[]
        {
            "Hotbar macros on the Extras tab: Auto Whim, Auto Lasso, Auto Build Up, Auto Melody and Auto GingerBread Man, each with its own key and slots",
            "Macro HUD overlay lists every macro you have switched on with its key and shows which are running",
            "Settings: export and import your whole setup as a plain JSON profile",
            "Settings: UI presets recolour the accent across the app",
            "Auto clicker: Clicks per hit for bursts",
            "Macros: scroll, mouse move, random wait and typed-text steps, repeat delay, speed and Only in Roblox",
            "Overlays: save, load and undo layouts as .nightyoverlay files",
            "Utility: scroll speed and double-click speed, and your own DNS resolvers (up to 6)",
            "Settings: Start minimized (also --minimized)",
        }),
        new("1.5.0", "2026-10-09", new[]
        {
            "Calibrate button on the Combat tab: tests how evenly your PC delivers clicks and sets the highest steady CPS",
            "Auto clicker CPS limit raised from 35 to 50",
            "Bow Switch simplified: timings are built in (1.32 s cooldown) and no delay settings to tune; sword clicks pause during the shot",
            "Bow Switch toggle key: turn the bow switch on or off from anywhere",
            "Notifications in the bottom-right corner, over the game, when you toggle something (can be turned off in Settings)",
            "Game Mode turns on automatically when Roblox starts and restores when it closes",
            "Tracking Helper (Roblox only): your pointer settings apply only while Roblox is in front",
            "Slow down in slot 1: lower pointer speed while hotbar slot 1 is selected",
            "Fixed random clicker lag caused by repeated Roblox focus lookups",
            "Tweaks now find Roblox when launched through Bloxstrap, Fishstrap or Froststrap",
        }),
        new("1.4.2", "2026-10-08", new[]
        {
            "Faster bow switch, block slot, and return to your previous slot",
            "Clicker hook runs on its own thread",
            "Fixed a crash when launching a second instance",
        }),
    };
}
