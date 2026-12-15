using UnityEngine;

namespace Impact.Interactions.Particles;

[AddComponentMenu("Impact/Impact Particles")]
public class ImpactParticles : ImpactParticlesBase
{
	[SerializeField]
	private int _poolSize = 50;

	private ParticleSystem[] particles;

	public override int Priority { get; set; }

	public override int PoolSize
	{
		get
		{
			return _poolSize;
		}
		set
		{
			_poolSize = value;
		}
	}

	private void Awake()
	{
		particles = GetComponentsInChildren<ParticleSystem>();
	}

	public override void EmitParticles(ParticleInteractionResult interactionResult, Vector3 point, Vector3 normal, int priority)
	{
		Priority = priority;
		UpdateTransform(point, normal);
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i].Play();
		}
	}

	public override void UpdateTransform(Vector3 point, Vector3 normal)
	{
		base.transform.position = point;
		base.transform.rotation = Quaternion.LookRotation(normal);
	}

	public override void Stop()
	{
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i].Stop();
		}
	}

	private void Update()
	{
		if (IsAvailable())
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < particles.Length; i++)
		{
			if (particles[i].IsAlive())
			{
				flag = true;
			}
		}
		if (!flag)
		{
			MakeAvailable();
		}
	}
}
