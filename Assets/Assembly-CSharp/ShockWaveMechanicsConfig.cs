using UnityEngine;

[CreateAssetMenu(fileName = "ShockWaveMechanicsConfig", menuName = "MechanicsConfig/ShockWaveMechanicsConfig", order = 2)]
public class ShockWaveMechanicsConfig : ScriptableObject
{
	[Tooltip("Scaled with time")]
	[Header("Intensity of wind bursting")]
	public AnimationCurve burstIntensityCurve;

	[Tooltip("Time interval between wind bursts")]
	[Header("CoolDownTimer")]
	[Range(20f, 60f)]
	public float coolDownTimer;

	[Tooltip("Multiplier for wind burst intensity")]
	[Header("Burst intensity tweak")]
	[Range(300f, 1000f)]
	public float burstIntensityTweak;

	[Tooltip("Time duration for wind bursting")]
	[Header("Bursting duration")]
	[Range(10f, 40f)]
	public float burstingDuration;

	[Header("Front door drag")]
	public float frontDoorDrag;

	[Header("Back door drag")]
	public float backDoorDrag;
}
