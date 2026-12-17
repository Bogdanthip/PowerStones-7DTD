using System;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_ToolbeltWindow : XUiController
{
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityPlayer localPlayer;

	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime updateTime;

	[PublicizedFrom(EAccessModifier.Private)]
	public float lmpPositionAdjustment = 0.05f;

	[PublicizedFrom(EAccessModifier.Private)]
	public float lastValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public float currentValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public float lastDeficitValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public float deltaTime;

	[PublicizedFrom(EAccessModifier.Private)]
	public string standardXPColor = "255,255,255,255";

	[PublicizedFrom(EAccessModifier.Private)]
	public string updatingXPColor = "255,255,255,255";

	[PublicizedFrom(EAccessModifier.Private)]
	public string expDeficitColor = "255,255,255,255";

	[PublicizedFrom(EAccessModifier.Private)]
	public float xpFillSpeed = 2.5f;

	[PublicizedFrom(EAccessModifier.Private)]
	public CachedStringFormatterFloat bindingXp = new CachedStringFormatterFloat();

	public override void Init()
	{
		base.Init();
		for (int i = 0; i < ToolbeltConfig.CurrentConfig.BarsPerPage; i++)
		{
			XUiController childById = GetChildById("btnClearInventory" + i);
			if (childById != null)
			{
				int barIdx = i;
				childById.OnPress += [PublicizedFrom(EAccessModifier.Internal)] (XUiController _sender, int _mouseButton) =>
				{
					BtnClearInventory_OnPress(barIdx);
				};
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnClearInventory_OnPress(int idx)
	{
		XUiC_Toolbelt childByType = xui.playerUI.entityPlayer.PlayerUI.xui.GetChildByType<XUiC_Toolbelt>();
		if (childByType != null)
		{
			int num = childByType.CurrentPage * ToolbeltConfig.CurrentConfig.SlotsPerPage + idx * ToolbeltConfig.CurrentConfig.SlotsPerBar;
			int end = num + ToolbeltConfig.CurrentConfig.SlotsPerBar;
			xui.playerUI.entityPlayer.EmptyToolbelt(num, end);
		}
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		deltaTime = _dt;
		if ((DateTime.Now - updateTime).TotalSeconds > 0.5)
		{
			updateTime = DateTime.Now;
		}
		RefreshBindings();
		GUIWindowManager windowManager = xui.playerUI.windowManager;
		ViewComponent.IsVisible = (!(localPlayer.AttachedToEntity != null) || !(localPlayer.AttachedToEntity is EntityVehicle)) && !localPlayer.IsDead() && (windowManager.IsHUDEnabled() || (xui.DragAndDropWindow.InMenu && windowManager.IsHUDPartialHidden()));
		if (CustomAttributes.ContainsKey("standard_xp_color"))
		{
			standardXPColor = CustomAttributes["standard_xp_color"].ToString();
		}
		else
		{
			standardXPColor = "128,4,128";
		}
		if (CustomAttributes.ContainsKey("updating_xp_color"))
		{
			updatingXPColor = CustomAttributes["updating_xp_color"].ToString();
		}
		else
		{
			updatingXPColor = "128,4,128";
		}
		if (CustomAttributes.ContainsKey("deficit_xp_color"))
		{
			expDeficitColor = CustomAttributes["deficit_xp_color"].ToString();
		}
		else
		{
			expDeficitColor = "222,20,20";
		}
		if (CustomAttributes.ContainsKey("xp_fill_speed"))
		{
			xpFillSpeed = StringParsers.ParseFloat(CustomAttributes["xp_fill_speed"].ToString());
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (localPlayer == null)
		{
			localPlayer = xui.playerUI.entityPlayer;
		}
		currentValue = (lastValue = XUiM_Player.GetLevelPercent(localPlayer));
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		switch (bindingName)
		{
		case "xp":
			value = "0";
			if (localPlayer != null)
			{
				if (localPlayer.Progression.ExpDeficit > 0)
				{
					float v = Math.Max(lastDeficitValue, 0f) * 1.01f;
					value = bindingXp.Format(v);
					currentValue = (float)localPlayer.Progression.ExpDeficit / (float)localPlayer.Progression.GetExpForNextLevel();
					if (currentValue != lastDeficitValue)
					{
						lastDeficitValue = Mathf.Lerp(lastDeficitValue, currentValue, Time.deltaTime * xpFillSpeed);
						if (Mathf.Abs(currentValue - lastDeficitValue) < 0.005f)
						{
							lastDeficitValue = currentValue;
						}
					}
				}
				else
				{
					float v2 = Math.Max(lastValue, 0f) * 1.01f;
					value = bindingXp.Format(v2);
					currentValue = XUiM_Player.GetLevelPercent(localPlayer);
					if (currentValue != lastValue)
					{
						lastValue = Mathf.Lerp(lastValue, currentValue, Time.deltaTime * xpFillSpeed);
						if (Mathf.Abs(currentValue - lastValue) < 0.005f)
						{
							lastValue = currentValue;
						}
					}
				}
			}
			return true;
		case "xpcolor":
			if (localPlayer != null)
			{
				if (localPlayer.Progression.ExpDeficit > 0)
				{
					value = expDeficitColor;
				}
				else
				{
					value = ((currentValue == lastValue) ? standardXPColor : updatingXPColor);
				}
			}
			else
			{
				value = standardXPColor;
			}
			return true;
		case "showxp":
			if (localPlayer != null)
			{
				value = ((Progression.ShowXPType == Progression.ShowXPTypes.All || Progression.ShowXPType == Progression.ShowXPTypes.BarOnly) && Progression.XPGain > 0f).ToString();
				return true;
			}
			value = "false";
			return true;
		case "creativewindowopen":
			value = xui.playerUI.windowManager.IsWindowOpen("creative").ToString();
			return true;
		default:
			return base.GetBindingValueInternal(ref value, bindingName);
		}
	}
}
