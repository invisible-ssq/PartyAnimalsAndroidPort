using OC;
using UnityEngine;

public class MoveCloudAndParticle : NetworkBehaviour
{
	[SyncField]
	public Vector3 planeVelocity;

	public ParticleSystem particleSystem;

	private ParticleSystem.VelocityOverLifetimeModule volm;

	private ParticleSystem.EmissionModule em;

	private float defaultEmission;

	private void Awake()
	{
		volm = particleSystem.velocityOverLifetime;
		em = particleSystem.emission;
		defaultEmission = em.rateOverTimeMultiplier;
	}

	private void Update()
	{
		Vector3 vector = OverCloud.currentOriginOffset + planeVelocity * 0.01f;
		OverCloud.currentOriginOffset = new Vector3(vector.x, Mathf.Clamp(vector.y, -550f, 2000f), vector.z);
		float magnitude = planeVelocity.magnitude;
		if (magnitude < 100f)
		{
			Vector3 vector2 = -planeVelocity.normalized * (Mathf.Pow(magnitude * 0.01f, 3f) * 100f * 0.5f);
			volm.x = vector2.x;
			volm.y = vector2.y;
			volm.z = vector2.z;
		}
		else
		{
			volm.x = (0f - planeVelocity.x) * 0.5f;
			volm.y = (0f - planeVelocity.y) * 0.5f;
			volm.z = (0f - planeVelocity.z) * 0.5f;
		}
		em.rateOverTimeMultiplier = Mathf.SmoothStep(1.1f, 0.4f, (OverCloud.currentOriginOffset.y - -250f) / 1000f) * defaultEmission * Mathf.Min(Mathf.PerlinNoise(Time.timeSinceLevelLoad * 0.15f, 0f), Mathf.PerlinNoise(Time.timeSinceLevelLoad * 0.03f, 0f));
	}
}
