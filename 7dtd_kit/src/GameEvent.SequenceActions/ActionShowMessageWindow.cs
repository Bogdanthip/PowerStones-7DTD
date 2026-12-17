using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionShowMessageWindow : ActionBaseClientAction
{
	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropMessage = "message";

	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropTitle = "title";

	[PublicizedFrom(EAccessModifier.Private)]
	public string message = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public string title = "";

	public override void OnClientPerform(Entity target)
	{
		if (target is EntityPlayerLocal)
		{
			XUiC_MessageBoxWindowGroup.ShowOk(LocalPlayerUI.GetUIForPrimaryPlayer().xui, Localization.Get(title), Localization.Get(message), "ui_game_symbol_pen");
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(PropMessage, ref message);
		properties.ParseString(PropTitle, ref title);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionShowMessageWindow
		{
			targetGroup = targetGroup,
			message = message,
			title = title
		};
	}
}
