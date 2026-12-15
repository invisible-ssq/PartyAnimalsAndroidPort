using UnityEngine;

[CreateAssetMenu(fileName = "LoopMechanicsConfig", menuName = "MechanicsConfig/LoopMechanicsConfig", order = 1)]
public class LoopMechanicsConfig : ScriptableObject
{
	[Tooltip("Time intercal will be randomly calculated between 28s and max time.")]
	[Range(28f, 100f)]
	[Header("Max time interval between subways")]
	public float maxTimeInterval = 50f;
}
