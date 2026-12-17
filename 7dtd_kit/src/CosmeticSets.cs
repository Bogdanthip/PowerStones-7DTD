public static class CosmeticSets
{
	public static readonly (EntitlementSetEnum Set, string Prefix, (string Name, int Id)[] Items)[] All = new (EntitlementSetEnum, string, (string, int)[])[13]
	{
		(EntitlementSetEnum.CreepyTheSnowman, "dlc/christmascosmetics/creepythesnowman", new (string, int)[5]
		{
			("armorCreepyTheSnowmanHelmet", 1057),
			("armorCreepyTheSnowmanOutfit", 1058),
			("armorCreepyTheSnowmanGloves", 1059),
			("armorCreepyTheSnowmanBoots", 1060),
			("armorCreepyTheSnowman02Helmet", 1061)
		}),
		(EntitlementSetEnum.MolassesMarauder, "dlc/christmascosmetics/molassesmarauder", new (string, int)[6]
		{
			("armorMolassesMarauderHelmet", 1034),
			("armorMolassesMarauderOutfit", 1035),
			("armorMolassesMarauderGloves", 1036),
			("armorMolassesMarauderBoots", 1037),
			("armorMolassesMarauder02Helmet", 1046),
			("armorMolassesMarauder03Helmet", 1047)
		}),
		(EntitlementSetEnum.NaughtyList, "dlc/christmascosmetics/naughtylist", new (string, int)[4]
		{
			("armorNaughtyListHelmet", 1030),
			("armorNaughtyListOutfit", 1031),
			("armorNaughtyListGloves", 1032),
			("armorNaughtyListBoots", 1033)
		}),
		(EntitlementSetEnum.PopNPillsStore, "twitchdrops/popnpillsstoregearhat", new (string, int)[1] { ("armorPopNPillsHelmet", 1015) }),
		(EntitlementSetEnum.PopNPillsStore, "twitchdrops/popnpillsstoregearoutfit", new (string, int)[1] { ("armorPopNPillsOutfit", 1016) }),
		(EntitlementSetEnum.RedRidingRogue, "dlc/halloweencosmetic/redridingrogue", new (string, int)[4]
		{
			("armorRedRidingRogueHelmet", 1008),
			("armorRedRidingRogueOutfit", 1009),
			("armorRedRidingRogueGloves", 1010),
			("armorRedRidingRogueBoots", 1011)
		}),
		(EntitlementSetEnum.ScarletScoundrel, "dlc/halloweencosmetic/scarletscoundrel", new (string, int)[4]
		{
			("armorScarletScoundrelHelmet", 1000),
			("armorScarletScoundrelOutfit", 1001),
			("armorScarletScoundrelGloves", 1002),
			("armorScarletScoundrelBoots", 1003)
		}),
		(EntitlementSetEnum.ShotgunMessiahStore, "twitchdrops/shotgunmessiahstoregearhat", new (string, int)[1] { ("armorShotgunMessiahHelmet", 1014) }),
		(EntitlementSetEnum.ShotgunMessiahStore, "twitchdrops/shotgunmessiahstoregearoutfit", new (string, int)[1] { ("armorShotgunMessiahOutfit", 1017) }),
		(EntitlementSetEnum.Watcher02, "dlc/watcher02cosmetic", new (string, int)[1] { ("armorWatcher02Helmet", 1048) }),
		(EntitlementSetEnum.WorkingStiffsStore, "twitchdrops/workingstiffsstoregearhat", new (string, int)[1] { ("armorWorkingStiffsHelmet", 1012) }),
		(EntitlementSetEnum.WorkingStiffsStore, "twitchdrops/workingstiffsstoregearoutfit", new (string, int)[1] { ("armorWorkingStiffsOutfit", 1013) }),
		(EntitlementSetEnum.WraithWoodWitch, "dlc/halloweencosmetic/wraithwoodwitch", new (string, int)[4]
		{
			("armorWraithWoodWitchHelmet", 1004),
			("armorWraithWoodWitchOutfit", 1005),
			("armorWraithWoodWitchGloves", 1006),
			("armorWraithWoodWitchBoots", 1007)
		})
	};
}
