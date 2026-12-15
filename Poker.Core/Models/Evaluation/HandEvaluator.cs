namespace Poker.Core.Models.Evaluation
{
    public static class HandEvaluator
    {
        private static readonly HandEvaluationComparer Comparer = new();

        public static HandEvaluation Evaluate(IReadOnlyList<Card> cards)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(cards.Count, 5, "At least five cards are required.");
            ArgumentOutOfRangeException.ThrowIfGreaterThan(cards.Count, 7, "At most seven cards are allowed.");

            HandEvaluation? best = null;

            for (var a = 0; a < cards.Count - 4; a++)
                for (var b = a + 1; b < cards.Count - 3; b++)
                    for (var c = b + 1; c < cards.Count - 2; c++)
                        for (var d = c + 1; d < cards.Count - 1; d++)
                            for (var e = d + 1; e < cards.Count; e++)
                            {
                                Card[] combination =
                                [
                                    cards[a],
                                    cards[b],
                                    cards[c],
                                    cards[d],
                                    cards[e]
                                ];

                                var evaluation = FiveCardEvaluator.Evaluate(combination);

                                if (best is null || Comparer.Compare(evaluation, best) > 0)
                                {
                                    best = evaluation;
                                }
                            }

            return best!;
        }
    }
}