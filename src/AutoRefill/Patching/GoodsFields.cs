using Bloodborne.Formats;

namespace AutoRefill.Patching;

/// <summary>EQUIP_PARAM_GOODS_ST fields the mod reads or writes (names from the game's own PARAMDEF).</summary>
internal static class GoodsFields
{
    public const string Table = "EquipParamGoods.param";

    /// <summary>自動補充するか: refilled from storage when vials and bullets are.</summary>
    public const string IsAutoReplenish = "isAutoReplenish";

    /// <summary>預けれるか: can be put in storage.</summary>
    public const string IsDeposit = "isDeposit";

    /// <summary>最大所持数: most the character carries.</summary>
    public const string MaxNum = "maxNum";

    /// <summary>最大倉庫数: most the storage holds.</summary>
    public const string MaxRepositoryNum = "maxRepositoryNum";

    /// <summary>
    /// Whether the mod can make <paramref name="row"/> refill from storage: it goes to storage and is carried in more
    /// than one copy. The patcher refuses any other item; <c>list</c> and <c>config/README.txt</c> show these.
    /// </summary>
    public static bool CanRefill(ParamRow row) =>
        row.GetFlag(IsDeposit) && row.GetInteger(MaxRepositoryNum) > 0 && row.GetInteger(MaxNum) > 1;

    /// <summary>The goods the game itself refills from storage: Quicksilver Bullets and Blood Vial.</summary>
    public static readonly IReadOnlyDictionary<int, string> GameRefilledItems = new Dictionary<int, string>
    {
        [900] = "Quicksilver Bullets",
        [1000] = "Blood Vial",
    };
}
