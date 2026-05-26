# Static UI Workflow

## Main Menu Scene

Use `Inkfront/Create Main Menu Scene` in the Unity editor.

This creates `Assets/Scenes/MainMenu.unity` with:
- A Canvas.
- Start and Quit buttons.
- `MainMenuController`.
- The Start button wired to load `InkfrontPrototype`.

After uploading your final UI images, replace the placeholder `Image` sprites directly in the scene. The menu script does not generate UI at runtime.

## Battle HUD

Open `Assets/Scenes/InkfrontPrototype.unity`, then use `Inkfront/Create Battle HUD Skeleton In Current Scene`.

This creates:
- A Canvas if one does not exist.
- `Battle HUD` with `InkfrontBattleHud`.
- Operation card slots.
- Poker boost slots.
- Status, wave, deck, hint, ink, and command references.
- A gameplay object with `InkfrontPrototype` if the scene does not already have one.

The HUD is now scene-authored. The gameplay controller only refreshes text, sliders, selected states, icons, and card sprites through serialized references.

For the current fantasy-border pass, prefer:

- `Inkfront/Create Fantasy Battle HUD In Current Scene`

This rebuilds `Battle HUD` using `kenney_fantasy-ui-borders` as sliced panels:
- Top-left resource panel.
- Top-right wave and boost state panel.
- Top-center hint panel.
- Bottom operation-card panel.
- Bottom-right poker boost panel.

The tool configures the selected fantasy panel sprites as 9-sliced sprites so the small source tiles stretch as full UI containers.

## Image Replacement

When new UI images are uploaded:
- Put homepage images under a stable folder such as `Assets/UI/Custom/MainMenu`.
- Put HUD images under `Assets/UI/Custom/HUD`.
- Assign sprites to the existing scene `Image` components.
- Keep button `Button` components on the clickable GameObjects.
- Keep `InkfrontBattleHud` references assigned in the Inspector.

## Scene List

Add these scenes to Build Settings:
- `Assets/Scenes/MainMenu.unity`
- `Assets/Scenes/InkfrontPrototype.unity`
