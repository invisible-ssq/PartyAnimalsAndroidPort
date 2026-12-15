using NeoAi.BehaviorTree;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfPlayerContext
{
	Profession GetProfession();

	bool IsOpenHatchGrabbed();

	bool IsTreasureGrabbed();

	bool IsTwoTreasureGrabbed();

	bool IsGrabbing(ICfTreasureContext target);

	bool IsGrabbingBothHands(ICfTreasureContext target);

	bool IsGrabbingDifferentObj();

	bool IsGrabbingObjs();

	bool IsGuarding(ICfPlayerContext target);

	bool IsGuarding(Vector3 target);

	bool IsAttacking(ICfPlayerContext target);

	Zone GetCurrentDestZone();

	ICfBaseCampContext GetMyCampContext();

	ICfBaseCampContext GetEnemyCampContext();

	Zone[] GetMyTransportingZones();

	ICfOpenHatchContext GetMyOpenHatchContext();

	IPlayerContext GetNativeContext();

	INormalizedUtility GetNativeUti();

	ICfTreasureContext GetGrabbedTreasure();
}
