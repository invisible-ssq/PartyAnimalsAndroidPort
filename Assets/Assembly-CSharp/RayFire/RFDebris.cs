using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFDebris : RFParticles
{
	[Header("Debris references")]
	public Material material;

	public List<Mesh> debrisList = new List<Mesh>();

	public RFDebris()
	{
		particleType = ParticleType.Debris;
		particleSystem = null;
		tmDemolition = null;
		onDemolition = false;
		onActivation = false;
		onImpact = false;
		burstType = BurstType.PerOneUnitSize;
		burstAmount = 20;
		distanceRate = 1f;
		sizeMin = 0.5f;
		sizeMax = 1.5f;
		lifeMin = 2f;
		lifeMax = 13f;
		rotationSpeed = 4f;
		collisionRadiusScale = 0.1f;
		percentage = 50;
		sizeThreshold = 0.5f;
		castShadows = true;
		receiveShadows = true;
		material = null;
		debrisList = new List<Mesh>();
	}

	public void CopyFrom(RFDebris debris)
	{
		particleType = ParticleType.Debris;
		onDemolition = debris.onDemolition;
		onActivation = debris.onActivation;
		onImpact = debris.onImpact;
		burstType = debris.burstType;
		burstAmount = debris.burstAmount;
		distanceRate = debris.distanceRate;
		sizeMin = debris.sizeMin;
		sizeMax = debris.sizeMax;
		lifeMin = debris.lifeMin;
		lifeMax = debris.lifeMax;
		rotationSpeed = debris.rotationSpeed;
		collisionRadiusScale = debris.collisionRadiusScale;
		sizeThreshold = debris.sizeThreshold;
		castShadows = debris.castShadows;
		receiveShadows = debris.receiveShadows;
		material = debris.material;
		debrisList = debris.debrisList;
	}

	public static void CreateDebrisRigidList(RayfireRigid source, List<RayfireRigid> scrList)
	{
		if (RFParticles.AmountCheck(source, ParticleType.Debris))
		{
			List<Mesh> debrisMeshList = RFParticles.GetDebrisMeshList(source.debris.debrisList);
			List<RayfireRigid> particlesHosts = RFParticles.GetParticlesHosts(scrList, source.debris.sizeThreshold, source.debris.percentage);
			List<int> burstAmountList = RFParticles.GetBurstAmountList(particlesHosts, source.debris.burstType, source.debris.burstAmount);
			RFParticles.SetBurstAmount(source, scrList, ParticleType.Debris);
			int num = 0;
			for (int i = 0; i < particlesHosts.Count; i++)
			{
				UnityEngine.Random.InitState(num++);
				CreateDebrisRigid(source, particlesHosts[i], debrisMeshList, burstAmountList[i]);
			}
		}
	}

	public static void CreateDebrisRigid(RayfireRigid source, RayfireRigid host, List<Mesh> debrisMeshList, int amount)
	{
		float speedMin = 0f;
		float speedMax = 2f;
		float num = Physics.gravity.magnitude / 9.81f;
		float gravityMax = num * 1.1f;
		float gravityMin = num * 0.9f;
		ParticleSystem.MinMaxCurve curveSizeOverLifeTime = RFParticles.GetCurveSizeOverLifeTime();
		ParticleSystem.MinMaxCurve curveRotationBySpeed = RFParticles.GetCurveRotationBySpeed(source.debris.rotationSpeed);
		ParticleSystem particleSystem = RFParticles.CreateParticleSystem(host, source.debris.lifeMax, ParticleType.Debris);
		RFParticles.SetMain(particleSystem.main, source.debris.lifeMin, source.debris.lifeMax, source.debris.sizeMin, source.debris.sizeMax, gravityMin, gravityMax, speedMin, speedMax);
		RFParticles.SetEmission(particleSystem.emission, source.debris.distanceRate, (short)amount);
		RFParticles.SetShapeMesh(particleSystem.shape, source, host.meshFilter.sharedMesh);
		RFParticles.SetVelocity(particleSystem.inheritVelocity);
		RFParticles.SetSizeOverLifeTime(particleSystem.sizeOverLifetime, curveSizeOverLifeTime);
		RFParticles.SetRotationBySpeed(particleSystem.rotationBySpeed, curveRotationBySpeed);
		RFParticles.SetCollision(particleSystem.collision, source.debris.collisionRadiusScale, ParticleType.Debris);
		RFParticles.SetParticleRendererDebris(particleSystem.GetComponent<ParticleSystemRenderer>(), source, debrisMeshList, source.debris.castShadows, source.debris.receiveShadows);
		particleSystem.Play();
	}

	public static void CreateDebrisImpact(RayfireRigid source, Vector3 impactPos, Vector3 impactNormal, short amount)
	{
		float speedMin = 3f;
		float speedMax = 8f;
		float num = Physics.gravity.magnitude / 9.81f;
		float gravityMax = num * 1.1f;
		float gravityMin = num * 0.9f;
		ParticleSystem.MinMaxCurve curveSizeOverLifeTime = RFParticles.GetCurveSizeOverLifeTime();
		ParticleSystem.MinMaxCurve curveRotationBySpeed = RFParticles.GetCurveRotationBySpeed(source.debris.rotationSpeed);
		GameObject gameObject = new GameObject();
		gameObject.name = "ImpactDebris";
		gameObject.transform.position = impactPos;
		gameObject.transform.LookAt(impactPos + impactNormal);
		gameObject.transform.parent = source.transForm;
		gameObject.transform.localScale = Vector3.one;
		UnityEngine.Object.Destroy(gameObject, 5f);
		ParticleSystem particleSystem = gameObject.AddComponent<ParticleSystem>();
		particleSystem.Stop();
		source.debris.particleSystem = particleSystem;
		source.debris.tmDemolition = gameObject.transform;
		RFParticles.SetMain(particleSystem.main, source.debris.lifeMin, source.debris.lifeMax, source.debris.sizeMin, source.debris.sizeMax, gravityMin, gravityMax, speedMin, speedMax);
		RFParticles.SetEmission(particleSystem.emission, source.debris.distanceRate, amount);
		RFParticles.SetShapeObject(particleSystem.shape);
		RFParticles.SetVelocity(particleSystem.inheritVelocity);
		RFParticles.SetSizeOverLifeTime(particleSystem.sizeOverLifetime, curveSizeOverLifeTime);
		RFParticles.SetRotationBySpeed(particleSystem.rotationBySpeed, curveRotationBySpeed);
		RFParticles.SetCollision(particleSystem.collision, source.debris.collisionRadiusScale, ParticleType.Debris);
		RFParticles.SetParticleRendererDebris(particleSystem.GetComponent<ParticleSystemRenderer>(), source, source.debris.debrisList, source.debris.castShadows, source.debris.receiveShadows);
		particleSystem.Play();
	}
}
