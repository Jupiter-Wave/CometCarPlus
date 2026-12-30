# Comet Car

<img src="docs/preview.jpg" alt="Comet Car title screen" width="280">

Comet Car is a Jupiter Wave arcade game. Drive a car around a small planet,
dodge falling meteors, and chase a high score. Higher scores unlock more cars.

## How to play

- Tap **Start**.
- Drag around the planet. The car follows your finger or mouse.
- Open **Settings** to switch controls from touch to tilt.
- Score a point when a meteor hits the planet.
- The run ends if a meteor hits your car.
- Open **Cars** to pick an unlocked car.

## Requirements

- **Unity:** 6000.7.1f1
- **Editor:** Windows 10 21H1+, macOS Ventura 13+, or Ubuntu 24.04/26.04;
  8 GB RAM
- **Android build:** Android 8.0 (API 26)+
- **iOS build:** iOS 16+

## Develop

1. Install [Unity Hub](https://unity.com/download) and Unity **6000.7.1f1**.
   Add the Android and/or iOS modules if you plan to build for those
   platforms.
2. Clone this repo and add the folder in Unity Hub.
3. Open `Assets/Scenes/StartMenu.unity`.
4. Press Play. The Game view opens as **Portrait Phone 1080x1920**.
   Drag with the mouse, or use Device Simulator, Unity Remote, or a
   device for touch.
5. Build from **File > Build Profiles**.

## Release

Push `v2.0.1-web` to build and deploy only to itch.io. Push
`v2.0.2` to also build for App Store Connect. Web and mobile share
one version line. Play Store deploys stay paused until the Android
signing key is confirmed. Setup, environment secrets, and store prerequisites
are in [docs/CICD.md](docs/CICD.md).
