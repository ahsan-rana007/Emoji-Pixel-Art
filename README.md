# Simple Pixel Art

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Simple-Pixel-Art/)**

A color-by-number pixel-art coloring game built in Unity. Pick a picture from the categories, tap the numbered cells with the matching color, and complete emoji-style artwork — with hints, progress tracking and sharing when you finish.

## Gameplay / Features

- Color-by-number gameplay: texture-to-grid mapping, numbered cells and per-color completion checks (`GameManager`, `ColorCompletion`)
- Home, main coloring and voxel scenes (`Home`, `Main`, `Voxel`)
- Category browsing, continue-coloring for in-progress pictures, and delete/restart options (`ListManager`)
- Hints, achievements, appreciation/completion panels and level-completion flow
- Screenshot capture and sharing of finished artwork, plus invite and rating prompts
- Music/sound controls, in-app purchase (remove ads) and banner/interstitial/rewarded ads

## Tech Stack

- Unity (see Notes — no ProjectSettings in this archive)
- C#
- TextMesh Pro, uGUI, Unity Purchasing
- Google Mobile Ads (AdMob), GameAnalytics

## Project Structure

- `Assets/Scripts — coloring logic, list/category UI, ads and sharing`
- `Assets/Scenes — Home, Main and Voxel scenes`
- `Assets/Art, Assets/Resources, Assets/StreamingAssets — pictures and level data`
- `Assets/Prefabs, Assets/Audio — UI prefabs and audio`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/Emoji-Pixel-Art.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/Home.unity` and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- This archive contains `Assets` and `Packages` but no `ProjectSettings` folder, so Unity will generate default project settings on first open — set the product name, orientation and build scene list (Home first) before building, and use a Unity version compatible with the packages in `Packages/manifest.json`.
- AdMob/Google IDs are replaced with placeholders — add your own before publishing.
- No signing keystore is included.
