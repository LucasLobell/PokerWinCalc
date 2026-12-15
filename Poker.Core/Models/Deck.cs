namespace Poker.Core.Models
{
    public sealed class Deck
    {
        private readonly List<Card> _cards;

        public IReadOnlyList<Card> Cards => _cards;

        public int Count => _cards.Count;

        public Deck()
        {
            _cards =
            [
                .. from Suit suit in Enum.GetValues<Suit>()
               from Rank rank in Enum.GetValues<Rank>()
               select new Card(rank, suit)
            ];
        }

        public void Remove(Card card)
        {
            if (!_cards.Remove(card))
                throw new InvalidOperationException(
                    $"Card {card} is not available in the deck.");
        }

        public void RemoveRange(IEnumerable<Card> cards)
        {
            foreach (var card in cards)
                Remove(card);
        }

        public Card Draw()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("The deck is empty.");

            var card = _cards[^1];
            _cards.RemoveAt(_cards.Count - 1);

            return card;
        }

        public void Shuffle(Random? random = null)
        {
            random ??= Random.Shared;

            for (var i = _cards.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
            }
        }
    }

}
