using UnityEngine;

namespace NeoAi.CaptureFlag;

internal class DefaultTeamConfigStrategy : ICooperationStrategy
{
	protected static int s_TeamMaxCount = 4;

	public virtual void GetProCounts(ICfSceneContext sceneContext, Zone myZone, int teamNum, ref int[] proCounts)
	{
		int possessedAssessment = sceneContext.GetCampContext(myZone).GetPossessedAssessment();
		int possessedAssessment2 = sceneContext.GetCampContext(CfSceneController.GetOtherCampZoneByMyZone(myZone)).GetPossessedAssessment();
		int possessedAssessment3 = sceneContext.GetCampContext(Zone.MiningArea).GetPossessedAssessment();
		int num = Mathf.Max(possessedAssessment, possessedAssessment2, possessedAssessment3);
		int num2 = teamNum;
		if (possessedAssessment3 > 0 && num2 > 0)
		{
			proCounts[GetProIndex(Profession.DeliverBoy)] = 1;
			num2--;
		}
		if (possessedAssessment2 > 0 && num2 > 0)
		{
			proCounts[GetProIndex(Profession.ThrowBoy)] = 1;
			num2--;
		}
		if (possessedAssessment > 0 && num2 > 0)
		{
			proCounts[GetProIndex(Profession.Gatekeeper)] = 1;
			num2--;
		}
		if (num2 > 0)
		{
			if (num == possessedAssessment3)
			{
				int num3 = num2 / 2 + 1;
				proCounts[GetProIndex(Profession.DeliverBoy)] += num3;
				num2 -= num3;
			}
			else if (num == possessedAssessment)
			{
				int num4 = num2 / 2 + 1;
				proCounts[GetProIndex(Profession.Gatekeeper)] += num4;
				num2 -= num4;
			}
			else if (num == possessedAssessment2)
			{
				int num5 = num2 / 2 + 1;
				proCounts[GetProIndex(Profession.ThrowBoy)] += num5;
				num2 -= num5;
			}
		}
		if (num2 > 0)
		{
			proCounts[GetProIndex(Profession.Attacker)] += num2;
		}
	}

	protected int GetProIndex(Profession pro)
	{
		return pro switch
		{
			Profession.Attacker => 3, 
			Profession.None => 4, 
			Profession.DeliverBoy => 1, 
			Profession.Gatekeeper => 2, 
			Profession.ThrowBoy => 0, 
			_ => 5, 
		};
	}

	float ICooperationStrategy.GetSteerDegree(CfSceneController scene)
	{
		return float.MaxValue;
	}
}
