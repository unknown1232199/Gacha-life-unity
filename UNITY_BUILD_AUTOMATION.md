# Unity Build Automation setup

This repository is public, so Unity Build Automation does not need an SSH deploy key to clone it. Use the HTTPS repository URL or the GitHub provider authorization flow.

## Repository

- Repository: `unknown1232199/Gacha-life-unity`
- Clone URL: `https://github.com/unknown1232199/Gacha-life-unity.git`
- Branch: `android/port-stability`
- Unity Editor: `2021.3.5f1`
- Project root: repository root (the `Assets` and `ProjectSettings` folders are at the root)
- Target platform: Android

## Connect it in Unity Build Automation

1. Open the Unity Dashboard and select the Unity project associated with this game.
2. Open **Development > Build Automation > Settings > Source Control**.
3. If using the GitHub provider, authorize the GitHub account that can access this repository, then select `unknown1232199/Gacha-life-unity`.
4. If the repository does not appear in the provider list, choose **Manual setup > Git** and enter:
   `https://github.com/unknown1232199/Gacha-life-unity.git`
5. Save the source-control settings. Because the repository is public, an SSH key is not required. Do not add a private SSH key to the repository.
6. Open **Development > Build Automation > Configurations** and create an Android target:
   - Target name: `Gacha Life Android`
   - Branch: `android/port-stability`
   - Unity version: `2021.3.5f1`
   - Project subfolder: leave blank
   - Platform: Android
   - Build output: APK
7. Save the target and start a manual build first. Keep auto-build disabled until the first successful build is verified.

## Important

- This file documents the dashboard settings; Unity Build Automation stores its source-control connection and build target in the Unity Cloud project, not in this Git repository. A repository commit cannot create or authorize that cloud connection.
- The branch contains an initial Android adaptation that has not yet been compiled or device-tested. Treat the first build as a validation run, not a release.
- If Unity cannot find the repository, confirm that the Unity Dashboard project is selected and that the GitHub account authorization is valid. For a public repository, use the HTTPS URL above rather than troubleshooting SSH keys.
