using System;
using System.Reflection;
using UniLinq;

public static class EnumExtensions
{
	public static string GetDocumentation(this Enum enumValue)
	{
		MemberInfo memberInfo = enumValue.GetType().GetMember(enumValue.ToString()).FirstOrDefault();
		return (((object)memberInfo == null) ? null : memberInfo.GetCustomAttribute<Documentation>()?.Text) ?? enumValue.ToString();
	}
}
