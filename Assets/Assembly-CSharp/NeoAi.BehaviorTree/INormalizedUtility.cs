using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public interface INormalizedUtility
{
	float DistanceUtility(float v);

	float VelocityUtility(Vector3 v);

	float HpUtility(float v);

	float PowerUtility(float v);

	float TowardsUtility(Vector3 v1, Vector3 v2);

	float DeadCornerUtility(int v);

	float SafeZoneUtility(Vector3 v, IEnumerable<Bounds> boundBoxs, ref Bounds box);

	float SafeZoneUtility(float v);

	float DurationUtility(BehaviorType behavior, ref bool isUsing, float offset = 0f, BehaviorActivationUntility.Activation activation = BehaviorActivationUntility.Activation.Active);

	float JumpKickDisUtility(float v);

	float DirectThrowDisUtility(float v);

	float PinwheelThrowDisUtility(float v);

	float AfkUtility();

	float ScoreUtility(int v1, int v2);

	void CacheBehaviorUtility(BehaviorType behaivor, float value);

	void CacheDurationUtility(BehaviorType behavior, bool isUsing, float duration);

	void CacheBehaviorExecute(string behaivor, float preBehaviorDur = 0f);
}
