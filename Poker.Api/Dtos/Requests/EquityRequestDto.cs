namespace Poker.Api.Dtos.Requests;

public sealed record EquityRequestDto
{
    public required string[] HeroHand { get; init; }

    public string[][] OpponentHands { get; init; } = [];

    public int UnknownOpponents { get; init; }

    public string[] CommunityCards { get; init; } = [];

    public int Simulations { get; init; } = 100_000;
}