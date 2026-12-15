using Poker.Core.Models;
using Poker.Core.Models.Evaluation;
using Poker.Engine.Models;

namespace Poker.Engine
{

    public sealed class MonteCarloSimulator
    {
        private readonly HandEvaluationComparer _comparer = new();

        public EquityResult Simulate(EquityRequest request, int simulations)
        {
            var knownHands = new List<Hand>
            {
                request.HeroHand
            };

            knownHands.AddRange(request.OpponentHands);

            var wins = new int[knownHands.Count];
            var ties = new int[knownHands.Count];
            var equities = new double[knownHands.Count];

            var missingCommunityCards = 5 - request.CommunityCards.Count;

            for (var i = 0; i < simulations; i++)
            {
                var deck = CreateDeck(request);

                deck.Shuffle();

                // Deal unknown opponents.
                var allHands = new List<Hand>(knownHands);

                for (var j = 0; j < request.UnknownOpponents; j++)
                {
                    allHands.Add(new Hand(deck.Draw(), deck.Draw()));
                }

                // Complete the community board.
                var board = request.CommunityCards.ToList();

                for (var j = 0; j < missingCommunityCards; j++)
                {
                    board.Add(deck.Draw());
                }

                // Evaluate every player.
                var evaluations = allHands
                    .Select(hand =>
                        HandEvaluator.Evaluate(
                            hand.Cards.Concat(board).ToArray()
                        ))
                    .ToArray();

                // Find the strongest hand.
                var best = evaluations.Max(_comparer);

                var winners = Enumerable.Range(0, allHands.Count)
                    .Where(index =>
                        _comparer.Compare(evaluations[index], best) == 0)
                    .ToArray();

                var share = 1.0 / winners.Length;

                // Only accumulate results for known players.
                foreach (var winner in winners)
                {
                    if (winner >= knownHands.Count)
                        continue;

                    if (winners.Length == 1)
                        wins[winner]++;
                    else
                        ties[winner]++;

                    equities[winner] += share;
                }
            }

            var results = Enumerable.Range(0, knownHands.Count)
                .Select(index => new PlayerEquity(
                    knownHands[index],
                    (double)wins[index] / simulations * 100,
                    (double)ties[index] / simulations * 100,
                    equities[index] / simulations * 100
                ))
                .ToArray();

            return new EquityResult(results, simulations);
        }

        private static Deck CreateDeck(EquityRequest request)
        {
            var deck = new Deck();

            deck.RemoveRange(
                request.HeroHand.Cards
                    .Concat(request.OpponentHands.SelectMany(h => h.Cards))
                    .Concat(request.CommunityCards)
            );

            return deck;
        }
    }
}