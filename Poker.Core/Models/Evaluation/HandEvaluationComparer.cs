namespace Poker.Core.Models.Evaluation
{
    public sealed class HandEvaluationComparer : IComparer<HandEvaluation>
    {
        public int Compare(HandEvaluation? x, HandEvaluation? y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x is null) return -1;
            if (y is null) return 1;

            // Compare hand categories first.
            var rankComparison = x.Rank.CompareTo(y.Rank);

            if (rankComparison != 0)
                return rankComparison;

            // Compare kickers in descending order.
            for (var i = 0; i < x.Kickers.Count; i++)
            {
                var comparison = x.Kickers[i].CompareTo(y.Kickers[i]);

                if (comparison != 0)
                    return comparison;
            }

            return 0;
        }
    }
}