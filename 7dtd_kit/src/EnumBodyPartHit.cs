using System;

[Flags]
public enum EnumBodyPartHit
{
	None = 0,
	Torso = 1,
	Head = 2,
	LeftUpperArm = 4,
	RightUpperArm = 8,
	LeftUpperLeg = 0x10,
	RightUpperLeg = 0x20,
	LeftLowerArm = 0x40,
	RightLowerArm = 0x80,
	LeftLowerLeg = 0x100,
	RightLowerLeg = 0x200,
	Special = 0x400,
	UpperArms = LeftUpperArm | RightUpperArm,
	LowerArms = LeftLowerArm | RightLowerArm,
	Arms = UpperArms | LowerArms,
	UpperLegs = LeftUpperLeg | RightUpperLeg,
	LowerLegs = LeftLowerLeg | RightLowerLeg,
	Legs = UpperLegs | LowerLegs,
	BitsUsed = Torso | Head | RightUpperArm
}
