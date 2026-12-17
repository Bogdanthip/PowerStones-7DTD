using System;
using UnityEngine.Scripting;

[Preserve]
public class RewardLevel : BaseReward
{
	public override void SetupReward()
	{
		Description = string.Format("{0}", Localization.Get("RewardLevel_keyword"));
		ValueText = Value;
		Icon = "ui_game_symbol_trophy";
	}

	public override void GiveReward(EntityPlayer player)
	{
		int num = Convert.ToInt32(Value);
		float levelProgressPercentage = player.Progression.GetLevelProgressPercentage();
		for (int i = 0; i < num; i++)
		{
			player.Progression.AddLevelExp(player.Progression.ExpToNextLevel);
		}
		player.Progression.AddLevelExp((int)(levelProgressPercentage * (float)player.Progression.GetExpForNextLevel()));
	}

	public override BaseReward Clone()
	{
		RewardLevel rewardLevel = new RewardLevel();
		CopyValues(rewardLevel);
		return rewardLevel;
	}
}
