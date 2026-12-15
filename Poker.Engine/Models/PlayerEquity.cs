using Poker.Core.Models;

namespace Poker.Engine.Models
{
    public sealed record PlayerEquity(Hand Hand, double WinPercentage, double TiePercentage, double EquityPercentage);
}