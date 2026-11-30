# Android port notes

This project targets Unity 2021.3.5f1. Open it with that editor version and install the Android Build Support module, including the Android SDK, NDK, and OpenJDK components.

## Build an APK

1. Open the project in Unity 2021.3.5f1.
2. Switch the active platform to Android in Build Settings.
3. Open **Build > Android > Build APK**.
4. The build script writes `Builds/Android/GachaLifeUnity.apk`.

The build helper uses IL2CPP with ARMv7 and ARM64, a unique application ID (`com.unknown1232199.gachalifeunity`) when the Android identifier is still blank, and the Internet permission needed by the Wi-Fi transfer feature. It includes the available playable scenes while excluding the test scenes. It also configures background music to stream on Android instead of decompressing each track fully into memory.

## Android storage

Save data is stored below `Application.persistentDataPath`. On Android this is the app-specific external files directory. Keep the same application ID between updates: Unity includes the bundle identifier in the persistent-data path, so changing it makes the previous save directory appear to be a different location.

## Current limitations

The project is configured for landscape use. The main menu CanvasScaler now uses the same height-based scaling mode as the other main screens. The first Android pass focuses on booting, touch input, save compatibility, and runtime stability. The Wi-Fi transfer server uses plain HTTP on the local network and has no authentication, so only start it on a trusted private Wi-Fi network and stop it after transferring.\n\nThe original menu references `Life` and `Studio` scenes that are not present in this repository. Navigation now avoids throwing a scene-load exception, but those two game areas still need to be implemented or restored. File-manager integration and full UI layout adaptation still require device testing and follow-up work.
