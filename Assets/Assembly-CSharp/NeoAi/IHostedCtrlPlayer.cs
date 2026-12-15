using UnityEngine;

namespace NeoAi;

public interface IHostedCtrlPlayer
{
	void DoBehavior(float moveX, float moveY, bool jump, bool grab, bool punch, bool headPunch, bool kick, bool run);

	void EnablePathFinding(bool flag = true, bool clearBehavior = true);

	void Target(IPlayerContext target);

	void Target(IWeaponContext target);

	void Target(Vector3 targetPos, bool keepTarget = false);

	IPlayerContext GetAttackTarget();

	void SetSteeringScore(float score);
}
