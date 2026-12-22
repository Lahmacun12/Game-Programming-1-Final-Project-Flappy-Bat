# Flappy Bat (MonoGame)

Flappy Bat is a cave-themed obstacle avoidance game developed in C# using MonoGame for Game Programming 1.

## How to Run
Extract FlappyBat_Game.zip and run FlappyBat.exe.

To build the source code, open FlappyBat.csproj in Visual Studio, or run: dotnet tool restore, then dotnet run.

## Objective

Fly the bat through the gaps between the dripstones. Each pair of dripstones you pass gives 1 point.

- **Win:** reach 15 points.
- **Lose:** hit a dripstone or fall below the screen.
- After winning or losing, you can restart the game.

## Controls

- **SPACE:** start the game, flap and restart after a win or loss.
- **ESC:** quit.

## Code Structure

| File | What it does |
|---|---|
| Program.cs | Starts the game |
| Game1.cs | Manages game states, input and score |
| Bat.cs | Handles movement, hitbox and animations |
| Dripstone.cs | Handles an obstacle pair, collision and scoring |
| DripstoneManager.cs | Spawns, moves and removes obstacles |
| UIManager.cs | Draws the menu, score and end screens |
| Sounds.cs | Plays music and sound effects |

## Particular Details

- Animations: three-frame wing flapping and a full 360-degree spin when a point is earned.
- Audio: background music, flap, hit and win sounds.

## Credits

### Artwork
Background, bat and dripstone sprites created by Efe Güder and Kaan Öz.

### Audio
- Background music: Diana Boncheva feat. BanYa — Beethoven Virus Full Version , uploaded by Gbduende.
- Flap sound: created by Kaan Öz.
- Hit sound: Sound Effect Library — Plankton Aughhhhh - Funny MEME Sound Effect.
- Win sound: Der Test — Victory Sound Effect.

### Font
- Google Fonts - Permanent Marker Regular

### Developers
- Efe Güder
- Kaan Öz
