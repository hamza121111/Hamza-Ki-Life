# Hamza Ki Life — Unity Android Prototype

## Included in this update
- Procedurally built village, school, college and university areas.
- Dar-e-Arqam school exterior approximation based on the supplied reference photo.
- Three simple classroom spaces with blackboards, teacher desks and student desks.
- School-life NPC population: assembly students, classroom pupils, roaming students, teachers, Efham and Mubasher.
- Basic NPC waypoint walking (simple placeholder movement, not full character animation).
- Simulated school-day phases: assembly, periods, break, sports/free time and dispersal.
- Classroom interaction, a sample teacher question, lesson completion and level counter.
- On-screen movement, run, jump, interact, answer and location-travel controls.

## Open and build
1. Install Unity Hub and Unity **2022.3.22f1** with Android Build Support (SDK/NDK + OpenJDK).
2. Extract this project ZIP.
3. In Unity Hub choose **Add > Add project from disk** and select the extracted project folder.
4. Open the project and wait for import/compilation.
5. Use **Hamza Ki Life > Create Main Scene** if `Assets/Scenes/Main.unity` does not exist.
6. Open `Assets/Scenes/Main.unity`, then use **File > Build Settings > Android > Switch Platform**.
7. Build an APK, or connect the repository to a correctly configured Unity-capable CI runner.

## Important limitations
This is an expanded playable prototype, not a finished commercial-quality open-world game. People are capsule placeholders, movement is simple waypoint motion, classroom interiors are basic procedural geometry, and the school model is an approximation based on one reference photo. It does not yet contain realistic human models, lip-sync, full teaching animations, voice/dialogue, real timetable persistence, traffic, or polished mini-map/vehicle systems.

The supplied school reference image is stored at:
`Assets/Reference/Dar_e_Arqam_Chichawatni_Main_Campus.jpg`

## GitHub upload
Upload the **contents** of the extracted project folder (Assets, Packages, ProjectSettings, codemagic.yaml, README_URDU.md, etc.) to the repository root. Do not upload only the ZIP as a repository file.

## CodeMagic
The included `codemagic.yaml` is a starting workflow template. A Unity license and a CodeMagic build image with the requested Unity editor version and Android modules must be configured. Verify the Unity build environment before relying on a remote APK build.
