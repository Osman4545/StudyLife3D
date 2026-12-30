# STUDY LIFE 3D (first playable version; not yet compiled or tested)

## Build and install
1. In Unity Hub install Unity 2022.3 LTS with Android Build Support (SDK, NDK, OpenJDK).
2. Add this folder as a project and open it.
3. Menu: Study Life > APK Oluştur. StudyLife3D.apk appears in the project root.
4. Copy it to an Android 9+ phone, allow "install unknown apps", open it. Or: adb install StudyLife3D.apk
To test in the editor, run the menu build once or open an empty scene, then press Play (WASD moves).

## Architecture
Save.cs (profile, persistence), World.cs (neighbourhood, cafes, seats), Game.cs (player, camera, Pomodoro, rewards, UI), Editor/Build.cs (APK).
Next split Game.cs into those systems, and put social features behind an ISocialService backed by Firebase Auth + Firestore, with a server-authoritative room: {cafe, table, members, endsAtServerTime}.

## Not yet included
Multiplayer and friends, NPCs, shop, weekly challenges, achievements, leaderboards, animations, outfits/accessories, weather, ambient audio, background notifications, URP, detailed art.
