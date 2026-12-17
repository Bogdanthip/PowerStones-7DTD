using System;

public static class EquipmentSlotExtensions
{
	public static EquipmentSlotType SlotType(this EquipmentSlots slot)
	{
		return slot switch
		{
			EquipmentSlots.Head => EquipmentSlotType.Armor, 
			EquipmentSlots.Chest => EquipmentSlotType.Armor, 
			EquipmentSlots.Hands => EquipmentSlotType.Armor, 
			EquipmentSlots.Feet => EquipmentSlotType.Armor, 
			EquipmentSlots.Backpack => EquipmentSlotType.Armor, 
			EquipmentSlots.BiomeBadge => EquipmentSlotType.BiomeGear, 
			EquipmentSlots.BiomeBadge2 => EquipmentSlotType.BiomeGear, 
			EquipmentSlots.BiomeBadge3 => EquipmentSlotType.BiomeGear, 
			EquipmentSlots.BiomeBadge4 => EquipmentSlotType.BiomeGear, 
			EquipmentSlots.ClothingHead => EquipmentSlotType.Clothing, 
			EquipmentSlots.ClothingChest => EquipmentSlotType.Clothing, 
			EquipmentSlots.ClothingHands => EquipmentSlotType.Clothing, 
			EquipmentSlots.ClothingFeet => EquipmentSlotType.Clothing, 
			EquipmentSlots.Count => EquipmentSlotType.None, 
			_ => throw new ArgumentOutOfRangeException("slot", slot, null), 
		};
	}
}
