using Poker.Api.Dtos.Requests;
using Poker.Api.Services;
using Poker.Core.Models;
using Poker.Engine.Models;

namespace Poker.Api.Mappers;

public static class EquityMapper
{
    public static EquityRequest ToEngineRequest(EquityRequestDto dto)
    {
        var heroCards = CardParser.ParseMany(dto.HeroHand);

        var heroHand = new Hand(heroCards[0], heroCards[1]);

        var opponentHands = dto.OpponentHands
            .Select(cards =>
            {
                var parsedCards = CardParser.ParseMany(cards);
                return new Hand(parsedCards[0], parsedCards[1]);
            })
            .ToArray();

        var communityCards = CardParser.ParseMany(dto.CommunityCards);

        return new EquityRequest(
            heroHand,
            opponentHands,
            dto.UnknownOpponents,
            communityCards
        );
    }
}