using UnityEngine;

namespace NeoAi.CaptureFlag;

public interface ICfHostedCtrlPlayer
{
	void SetProfession(Profession pro);

	void GuardingTarget(ICfPlayerContext target);

	void GuardingTarget(Vector3 pos, float guardRadius, float trailRadius);

	void AttackTarget(ICfPlayerContext target);

	void TransportingTarget(ICfTreasureContext target);

	void InterfereTarget(ICfSceneContext scene, ICfTreasureContext target);

	void ThrowingTarget(ICfTreasureContext target);
}
