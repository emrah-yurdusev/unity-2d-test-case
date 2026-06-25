# Unity 2D Test Case

This project is a 2D game prototype made with Unity 2D URP.

The project includes player movement, animations, bullet shooting with object pooling, enemy damage system, score system, player health bar UI, enemy respawn, and saved score system.

---

## Project Features

- 2D scene with static ground
- Player character with left and right movement
- Idle, walk, run, jump, and shoot animations
- Jumping only works when the player is on the ground
- Player direction changes when moving left or right
- Bullet shooting with left mouse click
- Object pooling system for bullets
- Enemy character
- Enemy follows the player
- Enemy damages the player when touching
- Enemy dies with one bullet
- Enemy respawns after death
- `IDamageable` interface for damage system
- Singleton `GameManager`
- Score system
- Score UI on Canvas
- Player health system
- Player health bar UI
- Reset score button
- Score saving with PlayerPrefs

---

## Controls

| Key / Button | Action |
|---|---|
| A / D | Move left and right |
| Left Arrow / Right Arrow | Move left and right |
| Left Shift | Run |
| Space | Jump |
| Left Mouse Click | Shoot |
| Reset Score Button | Reset saved score |

---

## Used Assets

The character sprite sheets and bullet sprite were provided with the test case.

Used sprite sheets:

- Idle
- Walk
- Run
- Jump
- Shot
- Bullet

---

## Used Resources

I used public Unity resources to understand and apply the required systems.

### Unity Manual - 2D Physics

Used for understanding:

- `Rigidbody2D`
- `Collider2D`
- Trigger colliders
- 2D collision detection
- Kinematic Rigidbody2D

### Unity Manual - Animator Controller

Used for understanding:

- Animation states
- Animation transitions
- Animator parameters
- Trigger parameters
- Idle, walk, run, jump, and shoot animation setup

### Unity Manual - Sprite Editor

Used for:

- Setting sprite mode to Multiple
- Slicing sprite sheets
- Creating animation frames from sprite sheets

### Unity Manual - UI Image

Used for:

- Creating the player health bar
- Using Image Type as Filled
- Updating the health bar with Fill Amount

### Unity Manual - PlayerPrefs

Used for:

- Saving the score
- Loading the saved score when the game starts again
- Resetting the saved score

### Unity Learn / Unity Documentation - Object Pooling

Used for understanding:

- Bullet pooling logic
- Reusing inactive bullet objects
- Avoiding continuous instantiate and destroy operations

---

## Main Scripts

### PlayerMovement

Controls the player movement system.

Main responsibilities:

- Walking
- Running
- Jumping
- Ground check
- Sprite direction flipping
- Shooting
- Animator parameter updates

---

### BulletPool

Controls the bullet object pool.

Main responsibilities:

- Creating bullet objects at the start of the game
- Keeping bullets inactive until needed
- Returning an inactive bullet when the player shoots

---

### Bullet

Controls bullet behavior.

Main responsibilities:

- Moving the bullet
- Setting bullet direction
- Flipping bullet sprite direction
- Deactivating the bullet after lifetime
- Damaging objects that use `IDamageable`

---

### IDamageable

An interface for objects that can take damage.

Used by:

- Enemy
- Player

---

### EnemyHealth

Controls enemy health and death.

Main responsibilities:

- Taking damage
- Calling death logic
- Increasing score through GameManager
- Destroying or disabling the enemy

---

### EnemyMovement

Controls enemy movement and attack behavior.

Main responsibilities:

- Finding the player
- Following the player on the X axis
- Damaging the player when touching
- Using damage cooldown

---

### PlayerHealth

Controls player health.

Main responsibilities:

- Setting max health
- Taking damage
- Updating the health bar
- Handling player death

---

### GameManager

Controls general game systems.

Main responsibilities:

- Singleton system
- Score tracking
- Score UI update
- Enemy respawn
- Score saving with PlayerPrefs
- Reset score button function

---

## Notes

This project was developed step by step in Unity.

The main goal was to understand the systems and implement them correctly instead of only copying ready-made code.

All main systems were tested inside the Unity scene.