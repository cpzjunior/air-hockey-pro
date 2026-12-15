namespace AirHockeyPro.Core.Controllers;

/// <summary>
/// Anything that can drive a mallet: keyboard, mouse, gamepad or CPU.
/// The match never knows which one is behind each side, so they are interchangeable.
/// </summary>
public interface IMalletController
{
    /// <summary>Decides what the mallet should do in this step.</summary>
    /// <param name="match">Read-only view of the match (pucks, mallets, phase...).</param>
    /// <param name="side">Which mallet this controller drives.</param>
    /// <param name="deltaSeconds">Duration of the step.</param>
    MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds);
}
