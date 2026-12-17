using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class ShowIfAttribute : PropertyAttribute
{
	public readonly string ConditionField;

	public readonly object CompareValue;

	public ShowIfAttribute(string conditionField, object compareValue)
	{
		ConditionField = conditionField;
		CompareValue = compareValue;
	}
}
