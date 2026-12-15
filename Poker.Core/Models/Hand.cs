namespace Poker.Core.Models
{
    public sealed record Hand(Card FirstCard, Card SecondCard)
    {
        public IReadOnlyList<Card> Cards => [FirstCard, SecondCard];
    }
}