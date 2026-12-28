# Coast Rush Unity prototype

Extract the archive and add the UnityRush folder to Unity Hub. Use Unity 2022.3 LTS with the built-in render pipeline. Open a new empty scene and press Play. Rush.cs creates the camera, lights, articulated athlete, road, location props, audio and HUD at runtime. No scene wiring is needed. Keep Active Input Handling set to Input Manager (Old) or Both.

Swipe or press arrows. Follow the water trail or jump over upward chevrons, slide under downward chevrons and avoid red crosses. II pauses the run. SFX toggles sound. The route changes every 1000 metres.

For Android, install Android Build Support with SDK, NDK and OpenJDK through Unity Hub. Switch platform to Android in Build Settings, then choose Coast Rush > Build Android APK. The command creates Assets/Rush.unity and writes CoastRushUnity.apk at the project root. It has its own package ID and uses development signing by default. Use your own release signing settings before distribution.

This is an untested Unity source prototype. Scenery and obstacles are procedural 3D models. The original trees and props sheets are included as optional art references. The separate 1.1 APK uses the original WebView engine.
