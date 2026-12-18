# Boss Fight – Mushroom King

2D boss fight made with **Unity 6 (6000.6.0f1)**, **2D URP** and **2D Physics**.

Open `Assets/Scenes/BossFight.unity` and press Play.

## Controls

| Key | Action |
|---|---|
| A / D (or Left / Right arrow) | Move |
| Space (or W / Up arrow) | Jump |
| J (or Left Mouse) | Sword attack (melee) |
| K (or Right Mouse, hold) | Block |

## Features

- **Player**: idle, run, jump, attack, block, hurt and death animations, health bar. Melee sword attack, and block that takes no damage.
- **Boss (Mushroom King)**: idle, run, attack (punch), throw, hurt and death animations, health bar.
  - Attacks again every few seconds until the player or the boss dies. When the player is far it throws spore projectiles, and when the player is close it punches.
  - **Phase 2**: when its health first drops to 0, the boss gets angry instead of dying. Its health refills, it turns red and catches fire, and it walks toward the player. It also throws 3 spores at once and attacks faster.
  - **Minions**: in phase 2 the boss summons Flying Eye minions. They chase and bite the player, and the player must kill them with the sword.
- **Particle effects** for every attack: sword slash, sword hit, player hurt, block aura and block hit, boss throw and punch, spore explosion, phase 2 explosion, fire aura, and boss and minion deaths.
- **Parallax background** with 10 layers, like Hollow Knight. The far layers move slowly and the front mist moves faster than the camera.
- **UI**: player and boss health bars, a "YOU WIN!" / "YOU LOSE" game over screen and a **Restart** button.
- **Background music** that loops.

## Animator parameters

- **Player**: `Speed` (float), `IsGrounded` (bool), `Attack` (trigger), `Block` (bool), `Hurt` (trigger), `Death` (bool)
- **Boss**: `IsMoving` (bool), `Attack` (trigger), `Throw` (trigger), `Hurt` (trigger), `Death` (bool)
- **Minion**: `Attack` (trigger), `Hurt` (trigger), `Death` (bool)

See [CREDITS.md](CREDITS.md) for the asset credits.
