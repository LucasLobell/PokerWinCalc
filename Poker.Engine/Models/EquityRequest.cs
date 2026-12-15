using Poker.Core.Models;

namespace Poker.Engine.Models
{
    public sealed record EquityRequest(Hand HeroHand, IReadOnlyList<Hand> OpponentHands, int UnknownOpponents, IReadOnlyList<Card> CommunityCards);
}