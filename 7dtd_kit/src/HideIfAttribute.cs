using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class HideIfAttribute : PropertyAttribute
{
	public readonly string ConditionField;

	public readonly object CompareValue;

	public HideIfAttribute(string conditionField, object compareValue)
	{
		ConditionField = conditionField;
		CompareValue = compareValue;
	}
}
