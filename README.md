# Think Outside The Box

A fast-paced, chaotic 2D retro-style platformer and stealth game built using **Unity 6 (6000.3.10f1)**. Navigate trap-filled school corridors, dodge erratic physics hazards, survive deceptive layouts, and master rhythmic stealth mechanics to survive the ultimate school gauntlet.

---

## 🎮 Game Overview
You play as Jose, navigating through highly dangerous, unpredictable school environments to retrieve a dropped phone. The game blends high-speed obstacle evasion and trial-and-error platforming with intense "freeze-or-die" stealth elements.

* **Engine:** Unity 6 LTS
* **Art Style:** 16-Bit Retro Pixel Art
* **Platform:** Windows PC Standalone (`.exe`)

---

## 📂 Level Breakdown

* **Level 1: Lobby**  
  Introduces the core chaotic survival mechanics. Players must dodge unpredictable flying chairs and avoid tracking thumbtacks that hunt down the player, all while navigating a misleading elevating platform designed to trick your movements.
  
* **Level 2: Canteen**  
  A cafeteria-themed gauntlet that ramps up the environmental hazards. Players must cross a floor slicked with slippery banana peels and water puddles, navigate collapsing tables, and dodge erratic projectile hazards like stray cats and flying hotdogs.
  
* **Level 3: RM.220**  
 A classroom setting designed around visual traps and quick reflexes. Players must navigate deceptive fake floor holes, dodge stationary thumbtacks and expanding chairs that cut off safe pathways, and outrun an angry professor riding a rocket-powered chair.
  
* **Level 4: OSAS (Office of Student Affairs)**  
  The ultimate high-stakes final exam. A brutal gauntlet combining rapid-fire speaker systems that shoot deadly projectiles with a strict, tense "Red Light, Green Light" style scanning teacher mechanic where any movement during an active scan results in immediate execution.

---

## ⚙️ Core Mechanics & Systems Implemented
* **Linear 2D Side-Scrolling Movement:** Responsive physics-calculated tile alignment and platforming built to handle fast-paced evasion.
* **Forgiving Hitbox Tuning:** Custom-fitted `BoxCollider2D` boundaries on hazardous objects (like chairs and tables) ensuring satisfying dodging tolerances.
* **Audio Cue Stealth Logic:** Features an audio-driven warning chime for the scanning professor in the final level, giving players a rhythmic cue to freeze position before the *Moving = Death* check activates.
* **Persistent Save System:** Utilizes a local registry pipeline (`PlayerPrefs`) to log game progress, dynamically updating checkmarks, padlocks, and dimmers on the Main Menu UI clipboard.
* **Camera Bounds Transition:** Cross-boundary spatial triggers seamlessly track and center the player viewport upon advancing to new sections of a map.

---

## 🛠️ Installation & Execution
To play the standalone build of the game:
1. Download or clone this repository.
2. Navigate to your build directory.
3. Launch `Think Outside The Box.exe`.

