namespace Poker.Engine.Models
{
    public sealed record EquityResult(IReadOnlyList<PlayerEquity> Players, int Simulations);
}