namespace Poker.Core.Models.Evaluation
{
    public sealed record HandEvaluation(HandRank Rank, IReadOnlyList<int> Kickers);
}