using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFDust : RFParticles
{
	[Header("Dust materials")]
	[Range(0.01f, 1f)]
	public float opacity = 1f;

	public List<Material> dustMaterials = new List<Material>();

	public RFDust()
	{
		particleType = ParticleType.Dust;
		particleSystem = null;
		tmDemolition = null;
		onDemolition = false;
		onActivation = false;
		onImpact = false;
		burstType = BurstType.TotalAmount;
		burstAmount = 30;
		distanceRate = 3f;
		sizeMin = 2f;
		sizeMax = 7f;
		lifeMin = 3f;
		lifeMax = 7f;
		rotationSpeed = 0f;
		collisionRadiusScale = 1f;
		percentage = 50;
		sizeThreshold = 0.3f;
		castShadows = true;
		receiveShadows = true;
		opacity = 0.25f;
		dustMaterials = new List<Material>();
	}

	public void CopyFrom(RFDust dust)
	{
		particleType = ParticleType.Dust;
		onDemolition = dust.onDemolition;
		onActivation = dust.onActivation;
		onImpact = dust.onImpact;
		burstType = dust.burstType;
		burstAmount = dust.burstAmount;
		distanceRate = dust.distanceRate;
		sizeMin = dust.sizeMin;
		sizeMax = dust.sizeMax;
		lifeMin = dust.lifeMin;
		lifeMax = dust.lifeMax;
		rotationSpeed = dust.rotationSpeed;
		collisionRadiusScale = dust.collisionRadiusScale;
		sizeThreshold = dust.sizeThreshold;
		castShadows = dust.castShadows;
		receiveShadows = dust.receiveShadows;
		opacity = dust.opacity;
		dustMaterials = dust.dustMaterials;
	}

	public static void CreateDustRigidList(RayfireRigid source, List<RayfireRigid> hosts)
	{
		if (RFParticles.AmountCheck(source, ParticleType.Dust))
		{
			List<RayfireRigid> particlesHosts = RFParticles.GetParticlesHosts(hosts, source.dust.sizeThreshold, source.dust.percentage);
			List<int> burstAmountList = RFParticles.GetBurstAmountList(particlesHosts, source.dust.burstType, source.dust.burstAmount);
			RFParticles.SetBurstAmount(source, hosts, ParticleType.Dust);
			int num = 0;
			for (int i = 0; i < particlesHosts.Count; i++)
			{
				UnityEngine.Random.InitState(num++);
				CreateDustRigid(source, particlesHosts[i], burstAmountList[i]);
			}
		}
	}

	public static void CreateDustRigid(RayfireRigid source, RayfireRigid host, int amount)
	{
		float speedMin = 0f;
		float speedMax = 0.5f;
		float num = Physics.gravity.magnitude / 9.81f;
		float gravityMax = num * 0.7f;
		float gravityMin = num * -0.08f;
		ParticleSystem particleSystem = RFParticles.CreateParticleSystem(host, source.dust.lifeMax, ParticleType.Dust);
		RFParticles.SetMain(particleSystem.main, source.dust.lifeMin, source.dust.lifeMax, source.dust.sizeMin, source.dust.sizeMax, gravityMin, gravityMax, speedMin, speedMax);
		RFParticles.SetEmission(particleSystem.emission, source.dust.distanceRate, (short)amount);
		RFParticles.SetShapeMesh(particleSystem.shape, source, host.meshFilter.sharedMesh);
		RFParticles.SetCollision(particleSystem.collision, source.dust.collisionRadiusScale, ParticleType.Dust);
		RFParticles.SetColorOverLife(particleSystem.colorOverLifetime, source.dust.opacity);
		RFParticles.SetNoise(particleSystem.noise);
		RFParticles.SetParticleRendererDust(particleSystem.GetComponent<ParticleSystemRenderer>(), source, source.dust.dustMaterials, source.dust.castShadows, source.dust.receiveShadows);
		particleSystem.Play();
	}

	public static void CreateDustImpact(RayfireRigid source, Vector3 impactPos, Vector3 impactNormal, short amount)
	{
		float speedMin = 0f;
		float speedMax = 0.5f;
		float num = Physics.gravity.magnitude / 9.81f;
		float gravityMax = num * 0.7f;
		float gravityMin = num * -0.08f;
		GameObject gameObject = new GameObject();
		gameObject.name = "ImpactDust";
		gameObject.transform.position = impactPos;
		gameObject.transform.LookAt(impactPos + impactNormal);
		gameObject.transform.parent = source.transForm;
		gameObject.transform.localScale = Vector3.one;
		UnityEngine.Object.Destroy(gameObject, 10f);
		ParticleSystem particleSystem = gameObject.AddComponent<ParticleSystem>();
		particleSystem.Stop();
		source.dust.particleSystem = particleSystem;
		source.dust.tmDemolition = gameObject.transform;
		RFParticles.SetMain(particleSystem.main, source.dust.lifeMin, source.dust.lifeMax, source.dust.sizeMin, source.dust.sizeMax, gravityMin, gravityMax, speedMin, speedMax);
		RFParticles.SetEmission(particleSystem.emission, source.dust.distanceRate, amount);
		RFParticles.SetShapeObject(particleSystem.shape);
		RFParticles.SetCollision(particleSystem.collision, source.dust.collisionRadiusScale, ParticleType.Dust);
		RFParticles.SetColorOverLife(particleSystem.colorOverLifetime, source.dust.opacity);
		RFParticles.SetNoise(particleSystem.noise);
		RFParticles.SetParticleRendererDust(particleSystem.GetComponent<ParticleSystemRenderer>(), source, source.dust.dustMaterials, source.dust.castShadows, source.dust.receiveShadows);
		particleSystem.Play();
	}
}
