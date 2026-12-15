using UnityEngine;

namespace NeoAi.CaptureFlag;

internal class SteamTrainTeamConfigStrategy : DefaultTeamConfigStrategy
{
	public override void GetProCounts(ICfSceneContext sceneContext, Zone myZone, int teamNum, ref int[] proCounts)
	{
		Vector3 position = sceneContext.GetCampContext(myZone).GetPosition();
		Vector3 position2 = sceneContext.GetCampContext(CfSceneController.GetOtherCampZoneByMyZone(myZone)).GetPosition();
		int num = teamNum;
		if (num > 0)
		{
			proCounts[GetProIndex(Profession.DeliverBoy)] = 1;
			num--;
		}
		if (num > 1 && (position - position2).x < -7f)
		{
			proCounts[GetProIndex(Profession.DeliverBoy)] = num - 1;
			num = 1;
		}
		if (num > 0)
		{
			proCounts[GetProIndex(Profession.Attacker)] = 1;
			num--;
		}
		if (num > 0)
		{
			proCounts[GetProIndex(Profession.Gatekeeper)] = 1;
			num--;
		}
		if (num > 0)
		{
			proCounts[GetProIndex(Profession.Gatekeeper)] += num;
			num = 0;
		}
	}
}
