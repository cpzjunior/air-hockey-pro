using System.Collections.Generic;

namespace AirHockeyPro.Core.Events;

/// <summary>A point started: the pucks are free to be hit.</summary>
/// <param name="Possession">Side that has the puck on its half.</param>
public sealed record PuckServed(Side Possession);

/// <summary>A mallet hit a puck.</summary>
/// <param name="Side">Whose mallet.</param>
/// <param name="Speed">Puck speed after the hit.</param>
/// <param name="Impact">How hard the contact was (closing speed between mallet and puck).</param>
/// <param name="Boosted">True if this hit used the boost.</param>
public sealed record PuckHitMallet(Side Side, float Speed, float Impact, bool Boosted = false);

/// <summary>A side's boost meter just became full.</summary>
/// <param name="Side">Whose meter.</param>
public sealed record BoostReady(Side Side);

/// <summary>A side armed its boost: its next hit will be a boosted shot.</summary>
/// <param name="Side">Who armed it.</param>
public sealed record BoostArmed(Side Side);

/// <summary>A puck bounced on a wall.</summary>
/// <param name="Speed">Speed of the puck at the bounce.</param>
public sealed record PuckHitWall(float Speed);

/// <summary>A puck stayed too long on one half: it goes to the other side, no goal.</summary>
/// <param name="Offender">Side that held the puck too long.</param>
public sealed record PossessionFoul(Side Offender);

/// <summary>A puck went into a goal.</summary>
/// <param name="Scorer">Who won the point.</param>
/// <param name="Outcome">Whether the goal also closed a set or the match.</param>
/// <param name="ShotSpeed">Speed of the puck as it crossed the goal line.</param>
public sealed record PointScored(Side Scorer, PointOutcome Outcome, float ShotSpeed);

/// <summary>A set ended and the match continues.</summary>
/// <param name="Result">Final score of the set.</param>
/// <param name="LeftSets">Sets won by the left side so far.</param>
/// <param name="RightSets">Sets won by the right side so far.</param>
public sealed record SetWon(SetResult Result, int LeftSets, int RightSets);

/// <summary>The match is over.</summary>
/// <param name="Winner">Who won.</param>
/// <param name="Sets">Score of every set, in order.</param>
public sealed record MatchWon(Side Winner, IReadOnlyList<SetResult> Sets);
