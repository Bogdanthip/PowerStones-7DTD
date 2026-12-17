using System;
using UnityEngine.Scripting;

[Preserve]
public class RewardQuest : BaseReward
{
	public static string PropQuest = "quest";

	public static string PropChainQuest = "chainquest";

	public bool IsChainQuest = true;

	public override void SetupReward()
	{
		Description = Localization.Get("RewardQuest_keyword");
		ValueText = QuestClass.GetQuest(ID).Name;
		Icon = "ui_game_symbol_quest";
	}

	public override void GiveReward(EntityPlayer player)
	{
		Quest quest = QuestClass.CreateQuest(ID);
		if (OwnerQuest != null)
		{
			quest.PreviousQuest = QuestClass.GetQuest(OwnerQuest.ID).Name;
		}
		player.QuestJournal.AddQuest(quest, Quest.QuestSource.QuestSystem);
	}

	public override BaseReward Clone()
	{
		RewardQuest rewardQuest = new RewardQuest();
		CopyValues(rewardQuest);
		rewardQuest.IsChainQuest = IsChainQuest;
		return rewardQuest;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropQuest))
		{
			ID = properties.Values[PropQuest];
		}
		if (properties.Values.ContainsKey(PropChainQuest))
		{
			IsChainQuest = Convert.ToBoolean(properties.Values[PropChainQuest]);
		}
	}
}
