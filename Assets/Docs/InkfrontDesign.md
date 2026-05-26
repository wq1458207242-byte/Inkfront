# Inkfront Prototype

## One Sentence

A war roguelite where cards define orders and drawing defines tactics: the player sketches routes, artillery lines, and temporary fortifications on a sci-fi command table while enemy waves pressure the base.

## Why This Can Be Fun

- Play: the card tells the player what kind of order they are giving, but the drawn stroke decides where and how it happens. This keeps each click from feeling solved.
- Difficulty curve: enemy spawn rate and health rise by wave; kill thresholds open roguelite doctrine choices so power growth and pressure grow together.
- Narrative: the player is a field commander inside a space-station war room, using unstable "ink orders" to redirect squads and orbital systems.
- Impact: routes leave glowing lines, artillery hits everything near the stroke, units flash or jitter on contact, and later Kenny impact/sci-fi audio can make card plays feel physical.
- Interface: Kenny space UI, playing cards, rank icons, and input prompts fit a diegetic command-console style.

## Current Vertical Slice

- Home screen:
  - Full-screen command-console entry.
  - Uses space UI plates for primary actions, board-game icons for rules/strategy symbols, fantasy border panels for framed rule text, rank badge for campaign identity, and a crosshair motif for combat readiness.
- Operation cards are stable tactical orders, not normal playing cards:
  - Troop Deployment: draw a route and spawn a friendly unit that follows it, then holds the end point.
  - Orbital Strike: draw a ballistic line and damage enemies close to it.
  - Fortification: draw a wall or zone and place temporary slowing blocks.
  - Field Device: draw a device path. If the stroke is closed, it creates a translucent yellow filled area and damages enemies inside the drawn polygon.
  - Tactical Directive: draw a closed loop. It creates a translucent purple filled area; later orders whose path center is inside the polygon get doubled effects while the directive lasts.
- Resources:
  - Ink regenerates continuously and limits stroke length.
  - Command points regenerate slowly and limit card tempo.
- Playing-card boost loop:
  - The player always chooses from the independent operation cards.
  - The player has five poker cards in hand.
  - The player may optionally select one `kenney_playing-cards-pack` card as a boost before drawing the order line.
  - The playing card is consumed and redrawn; operation cards remain available.
  - Rank adds direct effect value.
  - Suit creates resonance with one operation family:
    - Spades: Troop Deployment.
    - Clubs: Orbital Strike.
    - Hearts: Fortification.
    - Diamonds: Field Device.
  - Tactical Directive does not have a suit resonance.
- Poker pattern sequence:
  - The five-card hand can be triggered as a full sequence by spending 5 command.
  - Implemented patterns include pair, two pair, three of a kind, straight, flush, full house, and straight flush.
  - A successful sequence starts a timed global effect. The HUD shows the pattern name, countdown bar, and the five triggering cards with a pulsing/floating animation.
  - Sequence effects expire cleanly and clear their visual state.
- Trace synesthesia:
  - If an operation is played without attaching a poker card, the stroke shape is analyzed.
  - Closed loop maps to Diamonds, zigzag to Clubs, long straight line to Spades, and arc to Hearts.
  - The first matching-suit poker card in hand is charged, making its later use stronger.
- Roguelite loop:
  - Enemy wave escalates.
  - Kills advance toward the next doctrine choice.
  - Losing the base restarts the run.
- Unit feedback:
  - Units flash on impact.
  - Damage feedback uses slight rotation jitter instead of scale growth, so continuous Field Device damage no longer makes enemies grow.
- HUD:
  - Top-left sci-fi resource dock for ink, command, core HP, and kills.
  - Top-right wave/boost dock.
  - Bottom operation-card rail remains stable.
  - Right-side poker boost rack consumes and redraws five playing-card modifiers.
  - A poker deck button uses `card_back.png` and displays the remaining draw-pile count.
  - Clicking the deck button opens a full 52-card browser arranged in four suit rows; discarded/used cards are dimmed.
  - Runtime HUD fallback creates missing sequence/deck controls in older scenes.

## Current Implementation Notes

- Poker card art is loaded from `Assets/2D/kenney_playing-cards-pack/PNG/Cards (medium)`.
- The deck button uses `Assets/2D/kenney_playing-cards-pack/PNG/Cards (medium)/card_back.png`.
- Ongoing Fortification, Field Device, and Tactical Directive effects are represented by timed effect records.
- Timed effects now own both their gameplay body/fill and the stroke line visual, so green/yellow/purple effects disappear when their timers end.
- Closed yellow/purple areas are generated as transparent meshes from the drawn loop instead of opaque primitive models.
- Closed-area gameplay checks use a point-in-polygon test against the drawn path rather than a small sphere radius.

## Kenny Asset Mapping

- 3D:
  - `kenney_modular-space-kit_1.0`: command room shell and battlefield dressing.
  - `kenney_space-station-kit`: computers, rails, containers, displays, table props.
  - `kenney_animated-characters-protagonists`: later replace capsule squad placeholders.
- UI:
  - `kenney_playing-cards-pack`: boost-card art for suit/rank modifiers.
  - `kenney_emotes-pack`: readable battlefield status and emotion pips over units.
  - `kenney_ui-pack-space-expansion`: command-console buttons, bars, and panels.
  - `kenney_ranks-pack` and `kenney_game-icons`: doctrine/reward icons.
- Audio:
  - `kenney_sci-fi-sounds`: card activation, cannon, shield, alarm.
  - `kenney_impact-sounds`: unit contact and destruction.
  - `kenney_ui-audio` / `kenney_interface-sounds`: hover/click/reward.

## Next Validation Targets

- Convert the prototype card list into data assets so rewards can add/remove cards safely.
- Let rewards add new operation cards or inject special poker cards into the boost deck.
- Replace primitive units with Kenny models and add simple team colors.
- Add audio feedback on card select, stroke commit, hit, and wave escalation.
- Tune enemy lanes, filled-area readability, and rewards until each wave asks a different tactical question.
