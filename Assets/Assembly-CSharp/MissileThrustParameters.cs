using System;
using UnityEngine;

[Serializable]
public class MissileThrustParameters
{
	public AnimationCurve LiftForceOnTime;

	public AnimationCurve LiftForceOnRadius;

	public AnimationCurve SideForce1OnTime;

	public AnimationCurve SideForce2OnTime;

	public AnimationCurve SideForceOnHeight;

	public AnimationCurve ThrustForceOnAngle;

	public AnimationCurve ThrustForceOnTime;
}
