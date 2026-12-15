namespace Poker.Api.Dtos.Responses;

public sealed record PlayerEquityDto(string[] Hand, double WinPercentage, double TiePercentage, double EquityPercentage);