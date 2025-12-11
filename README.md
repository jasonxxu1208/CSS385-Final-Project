# CSS385-A-FinalProject

# Final Submission
 # List of contributions
 This is a solo project.
 # Video Demonstration
 https://youtu.be/58N_40_6WPs
 # One completed "stage" or "level"
 The player can start a new game and collect components to upgrade their spaceship, and return to the space again after upgrade. Each time of entering the portal will slightly increase the game difficulty. Score will increase as the player's survive time increase.
 # Next step
 - Import more sound effect on components collection, click buttons
 - Add some visual effect to make the GameScene more like space
 - Adding enemy into the game
 - Polish the UI

# Game Pitch

Pilot a recovery rocket through drifting debris and mechanical ruins in orbit — collect lost ship components, manage your cargo weight, and return through a space-time portal before being destroyed.

Your ship’s thrusters weaken as cargo increases, forcing you to balance risk and reward: collect more parts for a higher score, or head home before debris tears you apart.

# Splash Screen 
/SplashScreen.png
# Game Synopsis

You control a small salvage rocket navigating a zero-gravity junkfield.
Your goal is to collect scattered mechanical components floating through space while avoiding or destroying dangerous obstacles.
The rocket’s movement speed is affected by the cargo it carries — the more components collected, the heavier and slower it becomes.
A portal appears periodically, serving as your return point to base and completing the mission.

# Objective

Collect components and return to base to upgrade your space ship.

Avoid or destroy incoming obstacles.

Reach the portal to finish the mission.

Survive long enough to bring back your cargo!

# Core Mechanics
Mechanic	Description
Movement	Control the rocket with WASD.
Shooting	Fire bullets using Spacebar to clear obstacles.
Shield	Press J to activate a temporary shield (cooldown-based).
Cargo Collection	Fly into gear components to collect them — cargo bar fills up.
Speed Reduction	Movement speed decreases up to 50% at full cargo.
Portal	Spawns every 60 seconds, drifts downward — entering it ends the mission.
Obstacles	Randomly drift across the screen; collisions cause game over.
# Controls
Key	Action
W, A, S, D	Move the rocket
Spacebar	Fire bullets
J	Activate shield
Esc	Pause / Resume
Mouse	(Optional future aiming)
# UI and Systems

Splash Screen / Pause Menu:
Includes Start, Continue, Restart, and Exit options.
Serves as both a splash screen and pause system.

Cargo Capacity:
Shows collected components (0–10).
Updates dynamically and displays Cargo: X / 10.

Visuals:
Portal and gears visually rotate and drift to simulate space motion.
