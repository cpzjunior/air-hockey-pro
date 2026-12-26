// Entry point. "using var" disposes the game (and its GPU/audio resources) when the window closes.
using var game = new AirHockeyPro.AirHockeyGame(new AirHockeyPro.Platform.DesktopPlatform());
game.Run();
