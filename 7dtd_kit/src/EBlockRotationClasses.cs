using System;

[Flags]
public enum EBlockRotationClasses
{
	None = 0,
	Basic90 = 1,
	Headfirst = 2,
	Sideways = 4,
	Basic45 = 8,
	Basic90And45 = Basic90 | Basic45,
	No45 = Basic90 | Headfirst | Sideways,
	Advanced = 6,
	All = No45 | Basic45
}
