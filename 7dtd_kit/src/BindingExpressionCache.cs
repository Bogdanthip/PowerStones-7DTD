using System;
using System.Collections.Generic;
using NCalc;
using NCalc.Domain;

public static class BindingExpressionCache
{
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<string, LogicalExpression> parsedExpressions = new Dictionary<string, LogicalExpression>(StringComparer.Ordinal);

	public static Expression GetExpression(string _expressionString, EvaluateOptions _options)
	{
		if (!parsedExpressions.TryGetValue(_expressionString, out var value))
		{
			value = compile(_expressionString);
			parsedExpressions[_expressionString] = value;
		}
		if (value != null)
		{
			return new Expression(value, _options);
		}
		return null;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static LogicalExpression compile(string _expressionString)
	{
		try
		{
			return Expression.Compile(_expressionString, nocache: true);
		}
		catch (Exception e)
		{
			Log.Exception(e, "[XUi] Binding expression can not be parsed: " + _expressionString, "Engine.XUi", SdtdErrorCodes.XUiBindingError);
			return null;
		}
	}
}
