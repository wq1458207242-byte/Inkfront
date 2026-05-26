# Scene Dressing Plan

## Asset Roles

- `kenney_modular-space-kit_1.0`
  - Room shell, back walls, side walls, gates, and sci-fi corridor structure.
- `kenney_space-station-kit`
  - Command tables, displays, computers, rails, containers, chairs, station floors, doors, and windows.
- `kenney_factory-kit_3.0`
  - Overhead pipes, robot arms, diagnostics screens, and industrial backline dressing.
- `kenney_prototype-kit`
  - Low walls, round/square target markers, start pads, spawn pads, and simple readable gameplay markers.
- `kenney_animated-characters-protagonists`
  - Reserved for replacing capsule/cylinder unit placeholders later.
- `kenney_mini-arcade` and `kenney_mini-dungeon`
  - Not used in the command-room pass because their arcade/dungeon style does not match the space-war tabletop fantasy.

## Composition

- Center remains clear for the command table, drawn routes, barriers, and moving units.
- Decoration is pushed to the back wall, side walls, foreground corners, and overhead layer.
- Blue lighting supports the alliance command side; red lighting marks the enemy gate.
- Target markers clarify base/spawn areas without becoming gameplay blockers.

## Editor Workflow

Use:

- `Inkfront/Apply 3D Command Room Dressing`
  - Rebuilds `Kenney Asset Dressing`.
  - Adds the command room shell, floors, command stations, readable markers, industrial backline, and foreground depth props.
- `Inkfront/Clear 3D Command Room Dressing`
  - Removes the generated dressing root.

This is an editor-time layout tool. It does not create 3D decoration at runtime.
