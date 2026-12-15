using UnityEngine;

[CreateAssetMenu(fileName = "RedOctoberMechanicsConfig", menuName = "MechanicsConfig/RedOctoberMechanicsConfig", order = 1)]
public class RedOctoberMechanicsConfig : ScriptableObject
{
	[Tooltip("Missile will stop rising at this height, and wait for cover to be completely closed before reset position")]
	[Header("Max height for missile rising")]
	[Range(200f, 300f)]
	public float missileMaxHeight;

	[Tooltip("Normalized speed curve for missile rising")]
	[Header("Missile rising speed")]
	public AnimationCurve missileSpeed;

	[Tooltip("Speed is evaluated forward when closing and vice versa when opening")]
	[Header("Cover opening speed")]
	public AnimationCurve coverSpeed;

	[Header("Time interval for automatic launching missiles")]
	[Range(1f, 30f)]
	public float missileLaunchCd;

	[Header("Missile launch delay time after cover opens")]
	public float missileLaunchDelay;

	[Header("Cover close delay time after missile exits")]
	public float coverCloseDelay;

	[Header("Waterflow velocity")]
	public Vector3 waterVelocity;

	[Header("Power lost per second in water")]
	public float powerLostPerSecInWater;

	[Header("Floating force of water")]
	[Range(0f, 1000f)]
	public float floatingForce;

	[Header("Water resistance force")]
	[Range(0f, 10f)]
	public float waterResistance;

	[Header("Light intensity of missile tail")]
	[Range(0f, 100f)]
	public float lightIntensity;

	[Header("Turn on/off shadow casting")]
	public bool castShadow;
}
