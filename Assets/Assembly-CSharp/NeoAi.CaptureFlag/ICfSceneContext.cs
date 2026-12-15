using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfSceneContext
{
	ICfZoneAdministorContext GetCampContext(Zone zone);

	ISceneContext GetNativeContext();

	void GetTreasures(ICfPlayerContext checker, float radius, List<ICfTreasureContext> res);

	void GetValidTreasures(ICfPlayerContext checker, float radius, List<ICfTreasureContext> res);

	ICfTreasureContext GetNearestTreasure(ICfPlayerContext checker, bool checkValid = false, ICfTreasureContext exclude = null);

	IPlayerContext GetHatchGrabberForMe(IPlayerContext playerContext);

	IPlayerContext GetEnemyHatchGrabberForMe(IPlayerContext playerContext);

	void DoneGrabbingHatch(IPlayerContext playerContext);

	ICfPlayerContext GetCfPlayer(IPlayerContext player);

	void GetBoundBoxResults(Zone zone, Vector3 hostPos, ref BoundBoxCheckResult coreRe, ref BoundBoxCheckResult coreRange, ref ICfZoneAdministorContext agent);

	void GetBoundBoxResults(Zone zone, Vector3 hostPos, ref bool inside, ref float dis);

	void GetNearestTransportingResult(Zone campZone, Vector3 hostPos, ref BoundBoxCheckResult coreRe, ref BoundBoxCheckResult coreRange, ref ICfZoneAdministorContext agent);

	IThrowObjContext GetMyNearestThrowPos(IPlayerContext checker);
}
