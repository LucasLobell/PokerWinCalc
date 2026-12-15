using Poker.Api.Dtos.Requests;

namespace Poker.Api.Endpoints.Handlers
{
    public class Handler
    {
        public string? ValidateRequest(EquityRequestDto request)
        {
            if (request.HeroHand is null || request.HeroHand.Length != 2)
                return "Hero hand must contain exactly two cards.";

            if (request.OpponentHands is null)
                return "Opponent hands cannot be null.";

            if (request.OpponentHands.Any(hand => hand is null || hand.Length != 2))
                return "Each opponent hand must contain exactly two cards.";

            if (request.CommunityCards is null || request.CommunityCards.Length > 5)
                return "Community cards must contain between zero and five cards.";

            if (request.UnknownOpponents < 0)
                return "Unknown opponents cannot be negative.";

            if (request.OpponentHands.Length + request.UnknownOpponents > 9)
                return "There cannot be more than nine opponents.";

            if (request.Simulations <= 0)
                return "Simulations must be greater than zero.";

            return null;
        }

        public string FormatCard(Poker.Core.Models.Card card)
        {
            var rank = card.Rank switch
            {
                Poker.Core.Models.Rank.Ten => "10",
                Poker.Core.Models.Rank.Jack => "J",
                Poker.Core.Models.Rank.Queen => "Q",
                Poker.Core.Models.Rank.King => "K",
                Poker.Core.Models.Rank.Ace => "A",
                _ => ((int)card.Rank).ToString()
            };

            var suit = card.Suit switch
            {
                Poker.Core.Models.Suit.Spades => "s",
                Poker.Core.Models.Suit.Hearts => "h",
                Poker.Core.Models.Suit.Diamonds => "d",
                Poker.Core.Models.Suit.Clubs => "c",
                _ => throw new ArgumentOutOfRangeException(nameof(card.Suit))
            };

            return rank + suit;
        }
    }
}