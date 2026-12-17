using UnityEngine.Scripting;

[Preserve]
public class XUiC_CollectorFuelWindow : XUiController
{
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CollectorFuelGrid fuelGrid;

	public override void Init()
	{
		base.Init();
		fuelGrid = GetChildByType<XUiC_CollectorFuelGrid>();
		if (fuelGrid != null)
		{
			fuelGrid.Owner = this;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshBindings();
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (IsDirty)
		{
			IsDirty = false;
			RefreshBindings();
			xui.RecenterWindowGroup(windowGroup);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "fuel_row_count")
		{
			_value = ((fuelGrid == null) ? "0" : fuelGrid.GetHeight().ToString());
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}
}
