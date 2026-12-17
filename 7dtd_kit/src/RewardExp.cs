using System;
using UnityEngine.Scripting;

[Preserve]
public class RewardExp : BaseReward
{
	public static string PropExp = "xp";

	[PublicizedFrom(EAccessModifier.Private)]
	public static FastTags<TagGroup.Global> questTag = FastTags<TagGroup.Global>.Parse("quest");

	public override void SetupReward()
	{
		Description = Localization.Get("RewardExp_keyword");
		SetupValueText();
		Icon = "ui_game_symbol_trophy";
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetupValueText()
	{
		float num = Convert.ToSingle(Value) * Progression.XPGain;
		if (num > 214748370f)
		{
			num = 214748370f;
		}
		ValueText = num.ToString("{0}");
	}

	public override void GiveReward(EntityPlayer player)
	{
		int exp = Convert.ToInt32(Value);
		player.Progression.AddLevelExp(exp, "_xpFromQuest", Progression.XPTypes.Quest);
	}

	public override BaseReward Clone()
	{
		RewardExp rewardExp = new RewardExp();
		CopyValues(rewardExp);
		return rewardExp;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropExp))
		{
			Value = properties.Values[PropExp];
		}
	}
}
