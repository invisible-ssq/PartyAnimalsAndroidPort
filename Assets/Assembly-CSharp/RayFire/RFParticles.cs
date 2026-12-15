using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RayFire;

[Serializable]
public class RFParticles
{
	public enum ParticleType
	{
		Debris,
		Dust
	}

	public enum BurstType
	{
		None,
		TotalAmount,
		PerOneUnitSize,
		FragmentAmount
	}

	[HideInInspector]
	public ParticleType particleType;

	[HideInInspector]
	public ParticleSystem particleSystem = null;

	[HideInInspector]
	public Transform tmDemolition = null;

	[HideInInspector]
	public Transform tmActivation = null;

	public bool onDemolition = false;

	public bool onActivation = false;

	public bool onImpact = false;

	[Header("Emitting")]
	public BurstType burstType = BurstType.PerOneUnitSize;

	[Range(0f, 500f)]
	public int burstAmount = 20;

	[Range(0f, 5f)]
	public float distanceRate = 1f;

	[Header("Lifetime")]
	[Range(1f, 60f)]
	public float lifeMin = 10f;

	[Range(1f, 60f)]
	public float lifeMax = 15f;

	[Header("Size")]
	[Range(0.1f, 10f)]
	public float sizeMin = 0.5f;

	[Range(0.1f, 10f)]
	public float sizeMax = 1.5f;

	[Header("Other")]
	[Range(0f, 10f)]
	public float rotationSpeed = 4f;

	[Range(0.1f, 2f)]
	public float collisionRadiusScale = 1f;

	[Header("Filters")]
	[Range(10f, 100f)]
	public int percentage = 100;

	[Range(0.05f, 5f)]
	public float sizeThreshold = 0.5f;

	[Header("Shadows")]
	public bool castShadows = true;

	public bool receiveShadows = true;

	public static void SetMain(ParticleSystem.MainModule main, float lifeMin, float lifeMax, float sizeMin, float sizeMax, float gravityMin, float gravityMax, float speedMin, float speedMax)
	{
		main.duration = 3f;
		main.loop = false;
		main.simulationSpace = ParticleSystemSimulationSpace.World;
		main.maxParticles = 500;
		main.emitterVelocityMode = ParticleSystemEmitterVelocityMode.Transform;
		main.startDelay = new ParticleSystem.MinMaxCurve(0.02f, 0.1f);
		main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
		main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
		main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
		main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.25f);
		main.gravityModifier = new ParticleSystem.MinMaxCurve(gravityMin, gravityMax);
	}

	public static void SetEmission(ParticleSystem.EmissionModule emissionModule, float distanceRate, short burstAmount)
	{
		emissionModule.enabled = true;
		emissionModule.rateOverTimeMultiplier = 0f;
		emissionModule.rateOverDistanceMultiplier = distanceRate;
		if (burstAmount > 0)
		{
			ParticleSystem.Burst burst = new ParticleSystem.Burst(0f, burstAmount, burstAmount, 1, 999f);
			ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[1] { burst };
			emissionModule.SetBursts(bursts);
		}
	}

	public static void SetShapeMesh(ParticleSystem.ShapeModule shapeModule, RayfireRigid scrSource, Mesh mesh)
	{
		shapeModule.normalOffset = 0f;
		shapeModule.shapeType = ParticleSystemShapeType.Mesh;
		shapeModule.meshShapeType = ParticleSystemMeshShapeType.Triangle;
		shapeModule.mesh = mesh;
		if (scrSource.interior.innerMaterial != null)
		{
			shapeModule.useMeshMaterialIndex = true;
			shapeModule.meshMaterialIndex = 1;
		}
	}

	public static void SetShapeObject(ParticleSystem.ShapeModule shapeModule)
	{
		shapeModule.shapeType = ParticleSystemShapeType.Hemisphere;
		shapeModule.radius = 0.2f;
		shapeModule.radiusThickness = 0f;
	}

	public static void SetVelocity(ParticleSystem.InheritVelocityModule velocity)
	{
		velocity.enabled = true;
		velocity.mode = ParticleSystemInheritVelocityMode.Initial;
		velocity.curve = new ParticleSystem.MinMaxCurve(0.75f, 1f);
	}

	public static void SetSizeOverLifeTime(ParticleSystem.SizeOverLifetimeModule sizeOverLifeTime, ParticleSystem.MinMaxCurve curveSizeTime)
	{
		sizeOverLifeTime.enabled = true;
		sizeOverLifeTime.size = curveSizeTime;
	}

	public static ParticleSystem.MinMaxCurve GetCurveSizeOverLifeTime()
	{
		float time = 0.01f;
		AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(time, 1f), new Keyframe(0.95f, 1f), new Keyframe(1f, 0f));
		return new ParticleSystem.MinMaxCurve(1f, curve);
	}

	public static void SetRotationBySpeed(ParticleSystem.RotationBySpeedModule rotationBySpeed, ParticleSystem.MinMaxCurve curveRotationBySpeed)
	{
		rotationBySpeed.enabled = true;
		rotationBySpeed.range = new Vector2(1f, 0f);
		rotationBySpeed.z = curveRotationBySpeed;
	}

	public static ParticleSystem.MinMaxCurve GetCurveRotationBySpeed(float rotationSpeed)
	{
		Keyframe keyframe = new Keyframe(0f, rotationSpeed);
		Keyframe keyframe2 = new Keyframe(0.5f, 0f);
		AnimationCurve curve = new AnimationCurve(keyframe, keyframe2);
		return new ParticleSystem.MinMaxCurve(1f, curve);
	}

	public static void SetColorOverLife(ParticleSystem.ColorOverLifetimeModule colorLife, float opacity)
	{
		colorLife.enabled = true;
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(opacity, 0.1f),
			new GradientAlphaKey(opacity, 0.2f),
			new GradientAlphaKey(0f, 1f)
		};
		Gradient gradient = new Gradient();
		gradient.alphaKeys = alphaKeys;
		colorLife.color = new ParticleSystem.MinMaxGradient(gradient);
	}

	public static void SetNoise(ParticleSystem.NoiseModule noise)
	{
		noise.enabled = true;
		noise.strength = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
		noise.frequency = 0.3f;
		noise.scrollSpeed = 0.7f;
		noise.quality = ParticleSystemNoiseQuality.Medium;
	}

	public static void SetCollision(ParticleSystem.CollisionModule collision, float radius, ParticleType particleType)
	{
		collision.enabled = true;
		collision.type = ParticleSystemCollisionType.World;
		collision.radiusScale = radius;
		switch (particleType)
		{
		case ParticleType.Debris:
			collision.dampen = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
			collision.bounce = new ParticleSystem.MinMaxCurve(0.2f, 0.4f);
			break;
		case ParticleType.Dust:
			collision.dampenMultiplier = 0f;
			collision.bounceMultiplier = 0f;
			collision.enableDynamicColliders = false;
			break;
		}
	}

	public static void SetParticleRendererDebris(ParticleSystemRenderer renderer, RayfireRigid scrSource, List<Mesh> meshList, bool cast, bool receive)
	{
		renderer.renderMode = ParticleSystemRenderMode.Mesh;
		renderer.alignment = ParticleSystemRenderSpace.World;
		if (meshList.Count <= 4)
		{
			renderer.SetMeshes(meshList.ToArray());
			renderer.mesh = meshList[0];
		}
		else
		{
			List<Mesh> list = new List<Mesh>();
			for (int i = 0; i < 4; i++)
			{
				list.Add(meshList[UnityEngine.Random.Range(0, meshList.Count)]);
			}
			renderer.SetMeshes(list.ToArray());
			renderer.mesh = list[0];
		}
		SetMaterialDebris(scrSource, renderer);
		if (cast)
		{
			renderer.shadowCastingMode = ShadowCastingMode.On;
		}
		else
		{
			renderer.shadowCastingMode = ShadowCastingMode.Off;
		}
		renderer.receiveShadows = receive;
	}

	public static void SetParticleRendererDust(ParticleSystemRenderer renderer, RayfireRigid scrSource, List<Material> dustMaterials, bool cast, bool receive)
	{
		renderer.renderMode = ParticleSystemRenderMode.Billboard;
		renderer.alignment = ParticleSystemRenderSpace.World;
		renderer.normalDirection = 1f;
		SetMaterialDust(renderer, dustMaterials);
		if (cast)
		{
			renderer.shadowCastingMode = ShadowCastingMode.On;
		}
		else
		{
			renderer.shadowCastingMode = ShadowCastingMode.Off;
		}
		renderer.receiveShadows = receive;
		renderer.sortMode = ParticleSystemSortMode.OldestInFront;
		renderer.minParticleSize = 0.0001f;
		renderer.maxParticleSize = 999999f;
		renderer.alignment = ParticleSystemRenderSpace.Facing;
	}

	public static void SetMaterialDebris(RayfireRigid scrSource, ParticleSystemRenderer renderer)
	{
		if (scrSource.debris.material != null)
		{
			renderer.sharedMaterial = scrSource.debris.material;
		}
		else if (scrSource.interior.innerMaterial == null)
		{
			renderer.sharedMaterial = scrSource.meshRenderer.sharedMaterial;
		}
		else
		{
			renderer.sharedMaterial = scrSource.interior.innerMaterial;
		}
	}

	public static void SetMaterialDust(ParticleSystemRenderer renderer, List<Material> dustMaterials)
	{
		if (dustMaterials.Count == 0)
		{
			Debug.Log("Define dust material");
		}
		else if (dustMaterials.Count == 1)
		{
			renderer.sharedMaterial = dustMaterials[0];
		}
		else
		{
			renderer.sharedMaterial = dustMaterials[UnityEngine.Random.Range(0, dustMaterials.Count - 1)];
		}
	}

	public static ParticleSystem CreateParticleSystem(RayfireRigid scr, float lifeMax, ParticleType particleType)
	{
		string text = "_debris";
		if (particleType == ParticleType.Dust)
		{
			text = "_dust";
		}
		GameObject gameObject = new GameObject(scr.name + text);
		gameObject.transform.position = scr.transform.position;
		gameObject.transform.rotation = scr.transform.rotation;
		gameObject.transform.parent = scr.transForm;
		gameObject.transform.localScale = Vector3.one;
		ParticleSystem particleSystem = gameObject.AddComponent<ParticleSystem>();
		switch (particleType)
		{
		case ParticleType.Debris:
			scr.debris.particleSystem = particleSystem;
			scr.debris.tmDemolition = gameObject.transform;
			break;
		case ParticleType.Dust:
			scr.dust.particleSystem = particleSystem;
			scr.dust.tmDemolition = gameObject.transform;
			break;
		}
		UnityEngine.Object.Destroy(gameObject, lifeMax + particleSystem.main.duration);
		particleSystem.Stop();
		return particleSystem;
	}

	public static void SetBurstAmount(RayfireRigid scrSource, List<RayfireRigid> scrList, ParticleType particleType)
	{
		if (particleType == ParticleType.Debris && (scrSource.debris.burstType == BurstType.TotalAmount || scrSource.debris.burstType == BurstType.FragmentAmount))
		{
			float magnitude = scrSource.bound.size.magnitude;
			foreach (RayfireRigid scr in scrList)
			{
				scr.debris.burstAmount = (int)(scr.bound.size.magnitude / magnitude * (float)scrSource.debris.burstAmount);
			}
		}
		if (particleType != ParticleType.Dust || (scrSource.dust.burstType != BurstType.TotalAmount && scrSource.dust.burstType != BurstType.FragmentAmount))
		{
			return;
		}
		float magnitude2 = scrSource.bound.size.magnitude;
		foreach (RayfireRigid scr2 in scrList)
		{
			scr2.dust.burstAmount = (int)(scr2.bound.size.magnitude / magnitude2 * (float)scrSource.dust.burstAmount + 5f);
		}
	}

	public static bool AmountCheck(RayfireRigid scrSource, ParticleType particleType)
	{
		if (particleType == ParticleType.Debris && scrSource.debris.burstType == BurstType.None && scrSource.debris.distanceRate == 0f)
		{
			Debug.Log(scrSource.name + " has debris enabled but has no amount");
			return false;
		}
		if (particleType == ParticleType.Dust && scrSource.dust.burstType == BurstType.None && scrSource.dust.distanceRate == 0f)
		{
			Debug.Log(scrSource.name + " has dust enabled but has no amount");
			return false;
		}
		return true;
	}

	public static List<Mesh> GetDebrisMeshList(List<Mesh> debrisList)
	{
		List<Mesh> list = new List<Mesh>();
		foreach (Mesh debris in debrisList)
		{
			if (debris != null && debris.vertexCount > 3)
			{
				list.Add(debris);
			}
		}
		if (list.Count == 0)
		{
			Debug.Log("Define debris mesh");
		}
		return list;
	}

	public static List<RayfireRigid> GetParticlesHosts(List<RayfireRigid> scrList, float sizeThreshold, int percentage)
	{
		List<RayfireRigid> list = new List<RayfireRigid>();
		int num = scrList.Count;
		if (percentage < 100)
		{
			num = scrList.Count * percentage / 100;
		}
		foreach (RayfireRigid scr in scrList)
		{
			if (list.Count >= num)
			{
				break;
			}
			if (!(scr.bound.size.magnitude < sizeThreshold) && UnityEngine.Random.Range(0, 100) <= percentage)
			{
				list.Add(scr);
			}
		}
		return list;
	}

	public static List<int> GetBurstAmountList(List<RayfireRigid> particleHosts, BurstType burstType, int burstAmount)
	{
		List<int> list = new List<int>();
		if (burstType == BurstType.None)
		{
			foreach (RayfireRigid particleHost in particleHosts)
			{
				list.Add(0);
			}
		}
		switch (burstType)
		{
		case BurstType.FragmentAmount:
			foreach (RayfireRigid particleHost2 in particleHosts)
			{
				list.Add(burstAmount);
			}
			break;
		case BurstType.PerOneUnitSize:
			foreach (RayfireRigid particleHost3 in particleHosts)
			{
				list.Add((int)((float)burstAmount * particleHost3.bound.size.magnitude));
			}
			break;
		case BurstType.TotalAmount:
		{
			float num = 0f;
			foreach (RayfireRigid particleHost4 in particleHosts)
			{
				num += particleHost4.bound.size.magnitude;
			}
			float num2 = num / (float)burstAmount;
			foreach (RayfireRigid particleHost5 in particleHosts)
			{
				list.Add((int)(particleHost5.bound.size.magnitude / num2));
			}
			break;
		}
		}
		return list;
	}
}
