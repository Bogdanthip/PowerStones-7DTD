using System;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("QuestReward")]
public class QuestRewardEventData : BaseEventData
{
	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public struct RewardData
	{
		public string reward_type;

		public string reward_id;

		public int? reward_count;
	}

	[JsonProperty(PropertyName = "server_id")]
	public string ServerId;

	[JsonProperty(PropertyName = "save_id")]
	[Description("Save/world identity")]
	public string SaveId;

	[JsonProperty(PropertyName = "quest_reward_ts")]
	[DateTimeFormat]
	public string QuestRewardTimestamp;

	[JsonProperty(PropertyName = "quest_instance_id")]
	[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_removed.")]
	public string QuestInstanceId;

	[JsonProperty(PropertyName = "quest_id")]
	[Description("Quest ID")]
	public string QuestId;

	[JsonProperty(PropertyName = "quest_name")]
	[Description("English localization of the quest name")]
	public string QuestName;

	[JsonProperty(PropertyName = "quest_group")]
	[Description("The quest group (will most likely be used when story mode gets more fleshed out).)")]
	public string QuestGroup;

	[JsonProperty(PropertyName = "quest_category")]
	[Description("The category of the quest.")]
	public string QuestCategory;

	[JsonProperty(PropertyName = "quest_tier")]
	[Description("Quest difficulty tier.")]
	public int? QuestTier;

	[JsonProperty(PropertyName = "items")]
	[Description("The list of items awarded automatically. Typically XP and Dukes.")]
	public object Items;

	[JsonProperty(PropertyName = "available_rewards")]
	[Description("The list of rewards the player must choose from.")]
	public object AvailableRewards;

	[JsonProperty(PropertyName = "count_choices")]
	[Description("The number of choices the player gets. ie if Choose 2 it should return 2.")]
	public int CountChoices;

	[JsonProperty(PropertyName = "rewards_chosen")]
	[Description("The reward(s) chosen by the player")]
	public object RewardsChosen;

	public override string EventType => "quest_reward";

	public static RewardData BaseRewardToRewardData(BaseReward reward)
	{
		ItemStack rewardItem = reward.GetRewardItem();
		if (!(reward is RewardExp))
		{
			if (!(reward is RewardItem) && !(reward is RewardLootItem) && !(reward is RewardTreasureItem))
			{
				if (!(reward is RewardLevel))
				{
					if (!(reward is RewardQuest))
					{
						if (!(reward is RewardRecipe))
						{
							if (!(reward is RewardShowMessageWindow))
							{
								if (!(reward is RewardSkill))
								{
									if (reward is RewardSkillPoints)
									{
										return new RewardData
										{
											reward_type = "SkillPoint",
											reward_id = null,
											reward_count = Convert.ToInt32(reward.Value)
										};
									}
									throw new ArgumentOutOfRangeException("reward");
								}
								return new RewardData
								{
									reward_type = "Skill",
									reward_id = reward.ID,
									reward_count = null
								};
							}
							return new RewardData
							{
								reward_type = "MessageWindow",
								reward_id = null,
								reward_count = null
							};
						}
						return new RewardData
						{
							reward_type = "Recipe",
							reward_id = reward.ID,
							reward_count = null
						};
					}
					return new RewardData
					{
						reward_type = "Quest",
						reward_id = reward.ID,
						reward_count = null
					};
				}
				return new RewardData
				{
					reward_type = "Level",
					reward_id = null,
					reward_count = Convert.ToInt32(reward.Value)
				};
			}
			return new RewardData
			{
				reward_type = "Item",
				reward_id = rewardItem.itemValue.ItemClass.Name,
				reward_count = rewardItem.count
			};
		}
		return new RewardData
		{
			reward_type = "XP",
			reward_id = null,
			reward_count = Convert.ToInt32(reward.Value)
		};
	}
}
