# 🎮 Coin Catcher 2D Game (Unity & C#)

A beginner-friendly 2D arcade game built in Unity 6 using C#. The player controls a basket to catch falling coins, collect bonus hearts, dodge falling bombs, and compete for the highest score!

---

## 🌟 Features Added (Development Log - Nov 28, 2026)

Today's development added 6 core features:

1. **Dual Input Controller (Keyboard & Mouse Drag)**:
   - Full support for Unity 6's New Input System (`UnityEngine.InputSystem.Keyboard` & `Mouse`).
   - Move smoothly with **A / D**, **Left / Right Arrow keys**, or **click & drag with your mouse/trackpad** directly on the screen.
   - Screen boundary clamping prevents the basket from moving off-screen.

2. **Multi-Colored Falling Coin System**:
   - 🟡 **Yellow (Gold Coin)**: +1 Point (Normal Speed, 40% spawn rate)
   - ⚪ **White (Silver Coin)**: +2 Points (Fast, 20% spawn rate)
   - 🟢 **Green (Emerald Coin)**: +3 Points (Agile, 15% spawn rate)
   - 🔴 **Red (Ruby Coin)**: +5 Points (High Speed, 10% spawn rate)

3. **Hazard & Power-Up System**:
   - 💣 **Bomb Hazard**: Catching a falling bomb subtracts 1 life! Letting it fall safely is rewarded with no penalty.
   - 💖 **Extra Life Heart**: Rare falling heart that restores +1 lost life (up to 3 max).

4. **Persistent High Score & Statistics**:
   - Automatically tracks and saves the player's all-time **High Score** across restarts using Unity's `PlayerPrefs`.
   - Real-time on-screen counter showing:
     - Current Score
     - Best High Score
     - Total Coins Caught
     - Visual Heart Lives (`♥♥♥`)

5. **Dynamic Difficulty Scaling**:
   - As the player's score increases, the spawn interval dynamically accelerates, ramping up the challenge!

6. **Retro Chiptune Background Music & Sound FX**:
   - Synthesized 8-bit arcade looping background music track (`background_music.wav`).
   - Sound effects for coin catches (`coin_catch.wav`), missed coins / damage (`coin_miss.wav`), and game over (`game_over.wav`).

---

## 🪙 Items & Scoring Guide

| Item | Color / Visual | Effect | Falling Speed |
| :--- | :--- | :--- | :---: |
| **Gold Coin** | 🟡 Yellow | **+1 Point** | `5.0` |
| **Silver Coin** | ⚪ White | **+2 Points** | `6.0` |
| **Emerald Coin** | 🟢 Green | **+3 Points** | `5.5` |
| **Ruby Coin** | 🔴 Red | **+5 Points** | `7.5` |
| **Bomb** | 💣 Dark Charcoal | ⚠️ **-1 Life if caught!** | `5.8` |
| **Heart** | 💖 Pink / Red | ❤️ **+1 Extra Life** | `4.8` |

---

## 🕹️ Controls

| Control | Action |
| :--- | :--- |
| **A / Left Arrow** | Move Basket Left |
| **D / Right Arrow** | Move Basket Right |
| **Mouse / Trackpad Click & Drag** | Drag Basket Left and Right |
| **Restart Button** | Restart game after Game Over |

---

## 📁 Project Architecture & Scripts

All scripts are located in `Assets/Scripts/`:

- [`PlayerController.cs`](file:///Users/rajkumar/game%202/coin%20counter/Assets/Scripts/PlayerController.cs): Handles keyboard and mouse drag input, boundary clamping, and movement.
- [`Coin.cs`](file:///Users/rajkumar/game%202/coin%20counter/Assets/Scripts/Coin.cs): Handles multi-type coins, color tinting, point values, bomb damage, and heart life recovery.
- [`CoinSpawner.cs`](file:///Users/rajkumar/game%202/coin%20counter/Assets/Scripts/CoinSpawner.cs): Handles weighted procedural spawning and dynamic speed scaling.
- [`GameManager.cs`](file:///Users/rajkumar/game%202/coin%20counter/Assets/Scripts/GameManager.cs): Manages Score, High Score persistence, Coins Caught, Lives, Audio, and on-screen HUD.

---

## 🚀 How to Run the Project in Unity

1. Open **Unity Hub** and select the `coin counter` project.
2. Open the scene at `Assets/Scenes/CoinCatcherGame.unity`.
3. Press the **Play (▶)** button at the top center of Unity.
4. Catch coins and hearts, avoid bombs, and beat your best High Score!
