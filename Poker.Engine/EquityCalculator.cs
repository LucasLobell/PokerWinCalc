using Poker.Engine.Models;

namespace Poker.Engine;

public sealed class EquityCalculator
{
    private readonly MonteCarloSimulator _simulator;

    public EquityCalculator(MonteCarloSimulator simulator)
    {
        _simulator = simulator;
    }

    public EquityResult Calculate(EquityRequest request, int simulations = 100_000)
    {
        ArgumentNullException.ThrowIfNull(request);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(simulations);

        ArgumentNullException.ThrowIfNull(request.HeroHand);
        ArgumentNullException.ThrowIfNull(request.OpponentHands);
        ArgumentNullException.ThrowIfNull(request.CommunityCards);

        ArgumentOutOfRangeException.ThrowIfNegative(request.UnknownOpponents);

        if (request.CommunityCards.Count > 5)
            throw new ArgumentException(
                "The board cannot contain more than five cards.");

        var totalOpponents = request.OpponentHands.Count + request.UnknownOpponents;

        if (totalOpponents > 9)
            throw new ArgumentException(
                "There cannot be more than nine opponents.");

        ValidateCards(request);

        return _simulator.Simulate(request, simulations);
    }

    private static void ValidateCards(EquityRequest request)
    {
        var cards = request.HeroHand.Cards
            .Concat(request.OpponentHands.SelectMany(h => h.Cards))
            .Concat(request.CommunityCards)
            .ToArray();

        if (cards.Length != cards.Distinct().Count())
        {
            throw new ArgumentException(
                "The same card cannot appear more than once.");
        }
    }
}