using BookHeaven.Models;

namespace BookHeaven.Services;

public static class PointsCalculator
{
    public static decimal Calculate(int pageCount, BookCondition condition, CoverType cover)
    {
        var conditionFactor = condition switch
        {
            BookCondition.LikeNew     => 1.0m,
            BookCondition.MinorDamage => 0.8m,
            BookCondition.WornOut     => 0.5m,
            _ => throw new ArgumentOutOfRangeException(nameof(condition))
        };

        var coverFactor = cover switch
        {
            CoverType.Hard => 1.0m,
            CoverType.Soft => 0.8m,
            _ => throw new ArgumentOutOfRangeException(nameof(cover))
        };

        return Math.Round(pageCount * conditionFactor * coverFactor, 2);
    }
}
