using UnityEngine;

[CreateAssetMenu(fileName = "Animation Curve Data", menuName = "FX Data/Create Animation Curve Data", order = 3)]
public class AnimationCurveData : ScriptableObject
{
	public AnimationCurve curve = new AnimationCurve();
}
