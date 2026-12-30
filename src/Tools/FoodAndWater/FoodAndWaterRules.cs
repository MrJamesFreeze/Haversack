using Haversack.Shared;

namespace Haversack.Tools.FoodAndWater;

/// <summary>Food and water needs, and how long a creature lasts without them.</summary>
public static class FoodAndWaterRules
{
    /// <summary>A creature dies at this exhaustion level.</summary>
    private const int DeadlyExhaustion = 6;

    /// <summary>5.5e: pounds of food, and equally gallons of water, a creature needs per day.</summary>
    public static double RevisedDailyNeed(CreatureSize size) => size switch
    {
        CreatureSize.Tiny => 0.25,
        CreatureSize.Large => 4,
        CreatureSize.Huge => 16,
        CreatureSize.Gargantuan => 64,
        _ => 1
    };

    /// <summary>5e: days a character can go without food before exhaustion sets in.</summary>
    public static int OriginalDaysWithoutFood(int constitutionModifier) => Math.Max(1, 3 + constitutionModifier);

    /// <summary>The days at whose end the first exhaustion level and death come, when eating nothing.</summary>
    public static (int FirstLevel, int Death) Starvation(int firstLevelDay) => (firstLevelDay, firstLevelDay + DeadlyExhaustion - 1);

    /// <summary>
    /// The day at whose end a creature dies when drinking nothing, starting with no exhaustion.
    /// In 5e, a character that is already exhausted takes two levels a day instead of one.
    /// </summary>
    public static int ThirstDeathDay(bool isRevised)
    {
        var day = 0;
        for (var level = 0; level < DeadlyExhaustion; day++)
        {
            level += !isRevised && level > 0 ? 2 : 1;
        }

        return day;
    }
}
