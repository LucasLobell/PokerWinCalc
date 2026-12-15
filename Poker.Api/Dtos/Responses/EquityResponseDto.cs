namespace Poker.Api.Dtos.Responses;

public sealed record EquityResponseDto(PlayerEquityDto[] Players, int Simulations);