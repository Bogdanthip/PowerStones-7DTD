using System;

public class DictionaryChangedEventArgs<TKey, TValue> : EventArgs
{
	[field: PublicizedFrom(EAccessModifier.Private)]
	public TKey Key { get; }

	[field: PublicizedFrom(EAccessModifier.Private)]
	public TValue Value { get; }

	[field: PublicizedFrom(EAccessModifier.Private)]
	public ObservableDictionary<TKey, TValue>.EChangeType Action { get; }

	public DictionaryChangedEventArgs(TKey key, TValue value, ObservableDictionary<TKey, TValue>.EChangeType action)
	{
		Key = key;
		Value = value;
		Action = action;
	}
}
