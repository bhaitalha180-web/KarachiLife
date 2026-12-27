# Karachi Life — Baldia Town demo (v0.3.1 cloud-build fix)

**Status:** source package only. It has not been compiled or tested in Unity, and no APK is included.

## What is fixed
- The Unity Build Automation pre-export hook now creates the demo scene without asking interactive save/confirmation questions.
- Android build settings and the scene list are prepared by the pre-export hook.
- Added a Unity `.gitignore`.

## Important limitations
- This is a small prototype, not a finished open-world Karachi game. The street, buildings, player and motorcycle are primitive demo objects.
- Traffic, pedestrians, real Karachi map data, detailed vehicle models, missions and sound are not included yet.
- Unity 6000.3.8f1 is specified in `ProjectSettings/ProjectVersion.txt`. The cloud builder must have this editor version (or a compatible version) and Android Build Support installed.
- Build Automation availability, free minutes, license requirements and payment requirements depend on the Unity account. Check the displayed terms before enabling a paid service.

## GitHub upload from a phone
1. Create a repository named `KarachiLife` and add a README.
2. Upload this ZIP file to the repository root and commit it.
3. Open Codespaces and create a codespace on `main`.
4. In its terminal, run the command below, changing the ZIP filename if you renamed it:

```bash
unzip -o KarachiLife_Phase1_v0.3_FIXED.zip && rm KarachiLife_Phase1_v0.3_FIXED.zip && git add -A && git commit -m "Add Karachi Life Unity project" && git push
```

Afterward, the repository root should contain `Assets`, `Packages`, `ProjectSettings`, `.gitignore` and `README.md`.

## Unity Build Automation
- Connect the GitHub repository and select branch `main`.
- Set the Unity version to `6000.3.8f1` if available.
- Select Android, APK (not Android App Bundle), and a debug signing option if offered.
- Set the pre-export method to `DemoBuilder.PreExport` only if the Build Automation UI exposes that exact method field.
- Start the build and inspect the first error in the build log if it fails.

The pre-export hook creates `Assets/BaldiaDemo.unity` and registers it as the build scene. Do not assume the APK is ready until the cloud build reports success and the APK is tested on an Android phone.

## Controls in the demo
- Left joystick: walk / run.
- Drag open screen: rotate camera.
- RIDE / GET OFF near the placeholder motorcycle.
- GAS and BRAKE while riding.
- PAUSE menu: resume or change graphics quality.
