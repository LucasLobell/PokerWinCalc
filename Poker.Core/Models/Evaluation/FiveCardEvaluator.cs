namespace Poker.Core.Models.Evaluation
{
    public static class FiveCardEvaluator
    {
        public static HandEvaluation Evaluate(IReadOnlyList<Card> cards)
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(cards.Count, 5, "Exactly five cards are required.");

            var ranks = cards
                .Select(c => (int)c.Rank)
                .OrderByDescending(r => r)
                .ToArray();

            var groups = ranks
                .GroupBy(r => r)
                .Select(g => new
                {
                    Rank = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .ThenByDescending(g => g.Rank)
                .ToArray();

            var isFlush = cards.All(c => c.Suit == cards[0].Suit);

            var uniqueRanks = ranks.Distinct().OrderDescending().ToArray();

            var straightHighCard = GetStraightHighCard(uniqueRanks);

            // Straight Flush
            if (isFlush && straightHighCard > 0)
            {
                return new HandEvaluation(
                    HandRank.StraightFlush,
                    [straightHighCard]);
            }

            // Four of a Kind
            if (groups[0].Count == 4)
            {
                return new HandEvaluation(
                    HandRank.FourOfAKind,
                    [groups[0].Rank, groups[1].Rank]);
            }

            // Full House
            if (groups[0].Count == 3 && groups[1].Count == 2)
            {
                return new HandEvaluation(
                    HandRank.FullHouse,
                    [groups[0].Rank, groups[1].Rank]);
            }

            // Flush
            if (isFlush)
            {
                return new HandEvaluation(HandRank.Flush, ranks);
            }

            // Straight
            if (straightHighCard > 0)
            {
                return new HandEvaluation(
                    HandRank.Straight,
                    [straightHighCard]);
            }

            // Three of a Kind
            if (groups[0].Count == 3)
            {
                return new HandEvaluation(
                    HandRank.ThreeOfAKind,
                    [
                        groups[0].Rank,
                    .. groups.Skip(1).Select(g => g.Rank)
                    ]);
            }

            // Two Pair
            if (groups[0].Count == 2 && groups[1].Count == 2)
            {
                return new HandEvaluation(
                    HandRank.TwoPair,
                    [
                        groups[0].Rank,
                    groups[1].Rank,
                    groups[2].Rank
                    ]);
            }

            // One Pair
            if (groups[0].Count == 2)
            {
                return new HandEvaluation(
                    HandRank.OnePair,
                    [
                        groups[0].Rank,
                    .. groups.Skip(1).Select(g => g.Rank)
                    ]);
            }

            // High Card
            return new HandEvaluation(HandRank.HighCard, ranks);
        }

        private static int GetStraightHighCard(int[] ranks)
        {
            if (ranks.Length != 5)
                return 0;

            // A-2-3-4-5 (wheel)
            if (ranks.SequenceEqual([14, 5, 4, 3, 2]))
                return 5;

            for (var i = 0; i < ranks.Length - 1; i++)
            {
                if (ranks[i] - 1 != ranks[i + 1])
                    return 0;
            }

            return ranks[0];
        }
    }
}