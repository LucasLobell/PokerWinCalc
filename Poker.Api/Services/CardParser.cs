using Poker.Core.Models;

namespace Poker.Api.Services;

public static class CardParser
{
    public static Card Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Card cannot be empty.");

        value = value.Trim().ToLowerInvariant();

        if (value.Length < 2)
            throw new ArgumentException($"Invalid card notation: '{value}'.");

        var suit = ParseSuit(value[^1]);
        var rank = ParseRank(value[..^1]);

        return new Card(rank, suit);
    }

    public static IReadOnlyList<Card> ParseMany(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        return values.Select(Parse).ToArray();
    }

    private static Suit ParseSuit(char value)
    {
        return value switch
        {
            's' => Suit.Spades,
            'h' => Suit.Hearts,
            'd' => Suit.Diamonds,
            'c' => Suit.Clubs,
            _ => throw new ArgumentException($"Invalid suit: '{value}'.")
        };
    }

    private static Rank ParseRank(string value)
    {
        return value switch
        {
            "2" => Rank.Two,
            "3" => Rank.Three,
            "4" => Rank.Four,
            "5" => Rank.Five,
            "6" => Rank.Six,
            "7" => Rank.Seven,
            "8" => Rank.Eight,
            "9" => Rank.Nine,
            "10" => Rank.Ten,
            "t" => Rank.Ten,
            "j" => Rank.Jack,
            "q" => Rank.Queen,
            "k" => Rank.King,
            "a" => Rank.Ace,
            _ => throw new ArgumentException($"Invalid rank: '{value}'.")
        };
    }
}