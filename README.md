# 961 · Midnight Lebanon

An original, offline-first mobile racing game set along Lebanon’s coast.

![Jounieh garage concept art](Assets/Midnight961/Art/Jounieh.jpg)

**Phase 0** starts at the Jounieh garage. The startup scene shows the title, an illustrated backdrop and a working device diagnostic panel. The car in this image is artwork. Driving, the 3.6 km route to Dbayeh and the rival belong to later milestones.

## First run on Windows

Use Unity **6000.3.31f1** with an activated editor. The first import needs access to Unity Package Manager. This branch is a Unity project. Add its root folder to Hub instead of creating a nested project.

1. Clone the foundation branch into an empty folder.
2. With this project closed in Unity, double-click **Check-Phase0.cmd**. The runner uses Node.js 18+ and has no npm dependencies. It prints progress every 10 seconds and keeps the window open when it finishes.
3. In Unity Hub, add the cloned folder and open it. In the Project window double-click **Assets/Midnight961/Scenes/Boot.unity** and press **Play**.
4. Select **Device Check** by click, tap or gamepad submit. Inspect the display information, touch the screen with three fingers, background and resume the app, then select **Back to Title**.

```powershell
git clone --branch feature/phase-0-foundation https://github.com/ChristDev619/961-midnight-lebanon.git D:\projects\games\MidnightLebanon961
Set-Location D:\projects\games\MidnightLebanon961
.\Check-Phase0.cmd
```

If your editor is outside the default Hub location, set the `UNITY_EDITOR` environment variable to the full path of Unity.exe before running the command. The runner never closes an open project. For later updates on a clean tracking branch use `git pull --ff-only`.

### Unity menu alternative

Without Node, open the folder directly in Hub. After the first import select **961 → Phase 0 → Configure and verify**. Run both tabs in **Window → General → Test Runner**. In Boot, select **Jounieh Boot**. Its Game Boot component should already reference **Jounieh** and its Camera should be tagged MainCamera. All UI is created in Play Mode. No manual component wiring is needed.

### Automation

Run these from the repository root with the project closed. Editor runs save the Git revision, logs, test XML and a summary under `Logs/Phase0/<run>/`. Inspect the first error in the relevant log if a step fails.

| Command | What it checks or produces |
| --- | --- |
| `node Tools/phase0.mjs inspect` | Source, Unity metadata, assembly boundaries and the boot scene without launching Unity |
| `node --test Tools/check-project.test.mjs` | Local checks for the project and the test report reader |
| `node Tools/phase0.mjs check` | Import, create Forward URP assets, verify package resolution, then run EditMode and PlayMode |
| `node Tools/phase0.mjs android` | Run those checks on the Android target and build a development APK |
| `node Tools/phase0.mjs ios` | Run the checks on the iOS target and export a development Xcode project |

Android requires Android Build Support with SDK, NDK and OpenJDK. Use iOS Build Support and a Mac with Xcode and local signing for the iPhone run. Build outputs go into new timestamped folders under `Builds/`. The editor also has build commands under **961 → Phase 0** after switching the active platform.

## Current verification status

This source was prepared outside Unity. The first editor import, package lock, generated render assets, compilation, Unity tests, mobile builds and physical launches still need evidence. [Phase 0 verification](Docs/Phase0.md) covers the remaining work. The test app ID is `com.midnight961.foundation` on both platforms. No accounts, ads, paid packages or network services are used in the scene.

[Architecture](Docs/Architecture.md) · [Asset provenance](SourceArt/README.md)
