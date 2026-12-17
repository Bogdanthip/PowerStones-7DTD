using System;
using UnityEngine.Scripting;

[Preserve]
public class DialogActionCompleteQuest : BaseDialogAction
{
	public override ActionTypes ActionType => ActionTypes.CompleteQuest;

	public override void PerformAction(EntityPlayer player)
	{
		if (ID != "")
		{
			Quest quest = player.QuestJournal.FindQuest(ID, OwnerDialog.CurrentOwner.NPCInfo.QuestFaction);
			Convert.ToInt32(Value);
			if (quest != null && quest.Active)
			{
				QuestEventManager.Current.NPCInteracted(OwnerDialog.CurrentOwner);
				quest.RefreshQuestCompletion(QuestClass.CompletionTypes.TurnIn);
			}
		}
	}
}
