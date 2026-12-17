using UnityEngine.Scripting;

[Preserve]
public class RewardSkillPoints : BaseReward
{
	public override void SetupReward()
	{
		string text = Localization.Get("RewardSkillPoint_keyword");
		Description = text;
		ValueText = $"+{Value}";
		Icon = "ui_game_symbol_skills";
	}

	public override void GiveReward(EntityPlayer player)
	{
		player.Progression.SkillPoints += StringParsers.ParseSInt32(Value);
	}

	public override BaseReward Clone()
	{
		RewardSkillPoints rewardSkillPoints = new RewardSkillPoints();
		CopyValues(rewardSkillPoints);
		return rewardSkillPoints;
	}

	public override string GetRewardText()
	{
		return $"{Description} {ValueText}";
	}
}
