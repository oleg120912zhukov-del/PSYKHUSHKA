# ПСИХУШКА — Android horror prototype

Unity 6 project targeting Android. The initial playable slice is a greybox canteen with first-person movement, a key pickup, a locked exit, touch joystick, camera-look area and interaction button.

## Build from a phone using GitHub Actions

1. Run **Actions → Request Unity Personal License → Run workflow**.
2. Download the `Unity-Activation-Request` artifact (`.alf`) from that run.
3. Open Unity's manual activation page at https://license.unity3d.com/manual, upload the `.alf`, and download the returned `.ulf` license file.
4. In the repository open **Settings → Secrets and variables → Actions → New repository secret**. Name it `UNITY_LICENSE` and paste the complete contents of the `.ulf` file.
5. Run **Actions → Build PSYKHUSHKA Android APK → Run workflow**. The APK will appear under the run's **Artifacts** section as `PSYKHUSHKA-Android-APK`.

The workflow creates the canteen scene automatically in CI if it does not exist.

## Local project

Unity version: `6000.0.32f1`. Open the project in Unity 6 with Android Build Support installed. The generated scene is `Assets/Scenes/Canteen.unity`.

## Current limitations

This is an early greybox prototype, not the complete horror quest. The scene uses primitive placeholder geometry and has no final art, story progression, save system, or enemy AI yet. Unity compilation and the first remote Android build still need to be verified by GitHub Actions.
