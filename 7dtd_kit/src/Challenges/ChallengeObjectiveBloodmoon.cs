using UnityEngine.Scripting;

namespace Challenges;

[Preserve]
public class ChallengeObjectiveBloodmoon : BaseChallengeObjective
{
	public override ChallengeObjectiveType ObjectiveType => ChallengeObjectiveType.Bloodmoon;

	public override string DescriptionText => Localization.Get("challengeObjectiveBloodMoonCompleted") + ":";

	public override string StatusText
	{
		get
		{
			if (!EntityFactory.EnemySpawnMode)
			{
				return "--";
			}
			return base.StatusText;
		}
	}

	public override void Init()
	{
	}

	public override void HandleAddHooks()
	{
		if (!EntityFactory.EnemySpawnMode)
		{
			Current = MaxCount;
			Complete = true;
			Owner.HandleComplete(showTooltip: false, forceComplete: true);
			if (Owner.ChallengeState == Challenge.ChallengeStates.Completed)
			{
				Owner.AutoCompleted = true;
				Owner.ChallengeState = Challenge.ChallengeStates.Redeemed;
			}
		}
		else
		{
			QuestEventManager.Current.BloodMoonSurvive += Current_BloodMoonSurvive;
		}
	}

	public override void HandleRemoveHooks()
	{
		QuestEventManager.Current.BloodMoonSurvive -= Current_BloodMoonSurvive;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_BloodMoonSurvive()
	{
		if (!CheckBaseRequirements())
		{
			Current++;
			CheckObjectiveComplete();
		}
	}

	public override BaseChallengeObjective Clone()
	{
		return new ChallengeObjectiveBloodmoon();
	}
}
