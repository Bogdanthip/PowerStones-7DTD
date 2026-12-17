public class BindingItemStandard : BindingItem
{
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiController dataContext;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XuiBindingDelegate bindingDelegate;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XuiBindingBoxWriterDelegate boxWriter;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object reusableBox;

	public BindingItemStandard(BindingInfo _parent, string _sourceText)
		: base(_sourceText)
	{
		for (XUiController xUiController = _parent.View.Controller; xUiController != null; xUiController = xUiController.Parent)
		{
			if (xUiController.GetType() != typeof(XUiController))
			{
				dataContext = xUiController;
				string _value = "";
				if (dataContext.GetBindingValue(ref _value, fieldName))
				{
					dataContext.Bindings.AddBinding(_parent);
					return;
				}
				if (BindingMethodCache.Instance.TryGetBindingData(xUiController, fieldName, out var _data))
				{
					bindingDelegate = _data.Delegate;
					if (_data.BoxWriter != null)
					{
						boxWriter = _data.BoxWriter;
						reusableBox = _data.CreateBox();
					}
					dataContext.Bindings.AddBinding(_parent);
					return;
				}
			}
		}
		if (XUiFromXml.DebugXuiLoading == XUiFromXml.DebugLevel.Verbose)
		{
			Log.Warning("[XUi] Binding name '" + fieldName + "' not found! Hierarchy: " + _parent.View.GetXuiHierarchy());
		}
	}

	public override string GetValue()
	{
		if (bindingDelegate != null)
		{
			object obj = bindingDelegate(dataContext);
			if (obj == null)
			{
				Log.Warning("[XUi] Binding '" + SourceText + "' returned null, should always return appropriate non-null value of same data type. Hierarchy: " + dataContext.GetXuiHierarchy());
				obj = "";
			}
			return obj.ToString();
		}
		string _value = "";
		dataContext.GetBindingValue(ref _value, fieldName);
		return _value;
	}

	public override bool TryGetTypedValue(out object _value)
	{
		if (boxWriter != null)
		{
			boxWriter(dataContext, reusableBox);
			_value = reusableBox;
			return true;
		}
		if (bindingDelegate != null)
		{
			_value = bindingDelegate(dataContext);
			return _value != null;
		}
		_value = null;
		return false;
	}
}
