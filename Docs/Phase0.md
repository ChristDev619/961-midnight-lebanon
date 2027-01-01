# Foundation acceptance

Use the exact Unity patch on a fresh checkout. Record the Git revision for every result. Keep logs, screenshots with device details, certificates, signing profiles and local credentials outside the public repository.

## First import

1. Run the configuration and both test suites. The script checks for Unity completion markers and parses the test XML. A green process exit with zero discovered tests fails the check.
2. In **Window → Package Manager**, confirm Input System 1.20.2, Cinemachine 3.1.8, Splines 2.9.2 and Addressables 2.10.4. Verify the editor-resolved URP, uGUI and Test Framework versions in the log. The manifest seeds the core packages. Unity owns the final resolution.
3. Inspect **Project Settings → Graphics** for the default Coast30 pipeline. In **Quality**, Coast 30 should reference Coast30 and Coast 60 should reference Coast60. Both use CoastForward. In **Player**, confirm Input System, Linear color, landscape in both directions, and Optimize Mesh Data disabled.
4. Play Boot at phone and tablet aspect ratios. Verify one camera, a complete title, no stretched image and a readable button inside the safe area. Confirm no Console errors. Record a screenshot in the run folder.
5. Inspect the generated changes with `git status --short`. Review and track the genuine `Packages/packages-lock.json`, generated URP and global settings assets with their metadata, and required project settings once verified. Confirm a second clean checkout reproduces the run. Do not commit the package cache.

This checkout uses a small hand-authored scene and an editor setup command for Universal 3D. The renderer, pipelines and lockfile are generated during import and configuration. Use the built-in Android and iOS platform profiles for initial development builds. Save any custom Build Profiles in Unity after installing the matching modules.

## Device checks

| Check | Expected evidence |
| --- | --- |
| Android | ARM64 IL2CPP APK installed. Record the device, OS, memory, Vulkan or GLES3 and a cold launch. Test the fallback on suitable hardware. |
| iPhone | ARM64 IL2CPP and Metal. Sign the exported Xcode project locally, install it and record model, OS and a cold launch. |
| Offline | With airplane mode enabled, force-close and relaunch. Reach the garage with the car artwork and working Device Check. |
| Touch | Press three fingers away from the button. Peak touches reaches at least three. Confirm a normal tap still closes the panel. |
| Safe area | Rotate between landscape orientations. The panel fits on both sides of the notch or display cutout. |
| Interruption | Open diagnostics, leave the app and return. Resumes increases once per full interruption. The scene and button still respond. |
| Rendering | Confirm the reported Coast profile and target. Check Android Logcat around each rotation and resume for render pass errors. Record any failure and its timestamp. |

The frame counter samples the startup scene. It cannot establish driving performance or thermal stability. The 20-minute driving run belongs to the handling prototype. There are no Addressables groups yet. Check mesh UVs, normals and tangents when adding the first real content build.

## Evidence ledger

| Gate | State at handoff |
| --- | --- |
| Source integrity and report reader | Passed locally |
| Unity import and dependency lock | Pending editor |
| EditMode, 8 cases | Authored, pending editor |
| PlayMode, 3 cases | Authored, pending editor |
| Android development build and launch | Pending Android tools and device |
| Xcode export and iPhone launch | Pending iOS tools, signing and device |
| Clean reimport after generated files are tracked | Pending first import |

Record each remaining result with the revision, device or editor version, observed behavior and evidence location. Keep Phase 0 open until the gaps have been reviewed. Driving work begins with the next approved milestone.

## Reference

[Unity 6000.3.31f1 release notes](https://unity.com/releases/editor/whats-new/6000.3.31f1) list the mesh stripping and Android rotation issues to watch. The project pins the four candidate packages from the [Input System](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.inputsystem.html), [Cinemachine](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.cinemachine.html), [Splines](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.splines.html) and [Addressables](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.addressables.html) entries.
