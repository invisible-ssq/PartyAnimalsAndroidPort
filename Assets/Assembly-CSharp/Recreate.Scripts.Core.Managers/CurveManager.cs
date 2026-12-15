using UnityEngine;

namespace Recreate.Scripts.Core.Managers;

public class CurveManager : SingletonMonoBehaviour<CurveManager>
{
	public AnimationCurve SimulateHeadMoveCurve;

	public AnimationCurve staminaLerpSpeedCurve;

	public AnimationCurve poisonShrinkCurve;
}
