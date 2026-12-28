# Coast Rush 3D

Collect water, dodge obstacles and explore five locations in this endless runner.

[Play on GitHub Pages](https://manish-sys-km.github.io/coast-rush/) · [Download the 3D Android APK](https://github.com/Manish-sys-KM/coast-rush/raw/refs/heads/main/CoastRush3D.apk)

Swipe or use the arrow keys to move left or right, jump up or slide down. Press P to pause.

<img src="CoastRush3D-preview.png" width="260" alt="Running along the Amalfi Coast">

## Development

Serve the repository with `python3 -m http.server 8000` and visit http://localhost:8000. The Three.js game, audio and artwork are embedded in index.html. GitHub Pages can serve the root of main.

CoastRush3D.apk wraps the WebGL game for Android 7+ with a WebGL-capable WebView. The wrapper sources are under android. Place index.html in the Android assets directory when rebuilding. CoastRush.apk is the earlier edition.

[UnityRush](UnityRush/README.md) is a separate Unity 2022.3 prototype. Neither APK is a Unity build.

## Contributing

Fork the repository, test your changes and open a pull request describing the change and the device or browser tested. Include a screenshot for visual changes.
