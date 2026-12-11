# Jaws of Death

A 3D third-person survival game set at night. Collect the fire orb, get through the zombie horde, enter the boss arena and beat the boss to escape.

Built with Unity 6 (6000.4.6f1), C# and URP, with an ASP.NET Core backend for player stats and a leaderboard.

## Features

- **Zombie AI (NavMesh):** zombies appear when you get close, chase, attack, wander when they lose you and flee while you are in a safe zone
- **Spawner:** 120 zombies placed with hot and cold density zones
- **Boss fight:**
  - A sealed glass arena that you can enter only while holding fire
  - The boss runs, teleports and stops to throw boulders when you look away
  - He is most vulnerable while resting, and heals part of the recent damage as he rests
  - Zombies attack the glass from outside, and now and then one gets through
- **Shooting:** raycast shooting with ammo, reload and a dynamic crosshair. Fire doubles your damage
- **Movement:** sprint, dodge roll, stamina, aim zoom and look-behind
- **Atmosphere:** lantern lighting, real-time shadows, wind effects and post-processing

## Controls

| Action | Input |
| --- | --- |
| Move | W A S D |
| Look | Mouse |
| Sprint | Left Shift |
| Jump | Space |
| Dodge roll | Alt + W/A/S/D |
| Aim | Right mouse button |
| Shoot | Left mouse button |
| Reload | F |
| Look behind | Hold R |
| Enter boss arena | E |
| End run | Esc |
| Play again (end screen) | R |

## How to run the game

1. Clone the repository.
2. In Unity Hub, open `GameClient/JawsOfDeath` with Unity 6000.4.6f1.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.
4. Type your name and press Enter.

The game runs without the backend, but scores are not saved.

## How to run the backend (optional)

Requires the .NET 10 SDK.

```bash
cd Backend/JawsOfDeath.Backend/JawsOfDeath.Backend
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

The server runs at `http://localhost:5153`.

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/api/players` | Create or fetch a player |
| GET | `/api/players/{id}/stats` | Player stats |
| POST | `/api/scores` | Submit a run |
| GET | `/api/leaderboard` | Top 10 scores |

Score = seconds survived + zombies killed.

## Credits

The player controller is based on Unity's Starter Assets (Third Person) and extended for this game. Art, effects and models come from third-party asset packs.
