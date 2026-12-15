using System;
using System.Collections.Generic;
using AssetBundles;
using Character;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

public class OceanFloatingEffect : MonoBehaviour, GreenBehaviour.IGreenBehaviour, CharacterListManager.ICharacterCallbacks, OceanHeightController.IOceanHeightChangedCallbacks, GameControllerUtility.IOceanHeightControllerGeneratedCallbacks
{
	public List<Collider> extraForceAreas;

	private List<Bounds> extraForceAreaBounds = new List<Bounds>();

	public List<Collider> submarineAreas;

	private List<Bounds> submarinesAreaBounds = new List<Bounds>();

	private CharacterListManager clm;

	private float buoyancyMul = 750f;

	private Vector3 defaultWaterVelocity = new Vector3(0f, 0f, -2.5f);

	private float k1 = 20f;

	private float k2 = 20f;

	private float waterTurbMul = 4f;

	public Transform oceanCenter;

	private float powerLostPerSecInWater = 0.07f;

	public Texture2D oceanMask;

	private float inputHeight;

	private RedOctoberMechanicsConfig config;

	private Stack<int> availableCharacterIndex;

	private NativeArray<bool> hasCharacters;

	private MainController[] characters = new MainController[16];

	private Transform[] characterHips = new Transform[16];

	private NativeArray<int> characterRigidbodyUnderWaterCounts;

	private NativeArray<bool> isCharacterUnderWaters;

	private NativeArray<float> characterUnderWaterDurs;

	private CapsuleCollider[] capsuleCollidersArray = new CapsuleCollider[64];

	private Transform[] tranformsArray = new Transform[64];

	private Rigidbody[] rigidbodiesArray = new Rigidbody[64];

	private NativeArray<bool> hasColliders;

	private NativeArray<bool> IsFrozens;

	private NativeArray<MyBounds> boundses;

	private NativeArray<CapsuleColliderParameters> capsuleColliderParameterses;

	private NativeArray<float3> rigPositions;

	private NativeArray<float> scales;

	private NativeArray<float4x4> colliderL2Ws;

	private NativeArray<float> buoyancyScales;

	private NativeArray<MyBounds> extraForceAreaBoundsArray;

	private NativeArray<float3> rigidbodyVelocitys;

	private NativeArray<float3> rigidbodyAngularVelocitys;

	private NativeArray<float> rigidbodyMasses;

	private NativeArray<float3> forceAddAtPoses;

	private NativeArray<float3> addForcePositions;

	private NativeArray<float3> forces;

	private NativeArray<float3> torques;

	private NativeArray<float2> tex;

	private int texSize;

	private float4x4 oceanW2L;

	private float dirBias;

	private OceanHeightController cachedOHC;

	private void CacheTex2Array()
	{
		texSize = oceanMask.width;
		Color[] pixels = oceanMask.GetPixels();
		tex = new NativeArray<float2>(pixels.Length, Allocator.Persistent);
		for (int i = 0; i < pixels.Length; i++)
		{
			Color color = pixels[i];
			tex[i] = new float2(color.g, color.b);
		}
	}

	private void ExecuteFloatForceJob()
	{
		dirBias = Mathf.PerlinNoise(Time.timeSinceLevelLoad, 0f) - 0.5f;
		for (int i = 0; i < 64; i++)
		{
			if (hasColliders[i])
			{
				CapsuleCollider capsuleCollider = capsuleCollidersArray[i];
				Bounds bounds = capsuleCollider.bounds;
				MyBounds myBounds = default(MyBounds);
				myBounds.max = bounds.max;
				myBounds.min = bounds.min;
				MyBounds value = myBounds;
				boundses[i] = value;
				Transform transform = tranformsArray[i];
				scales[i] = transform.lossyScale.magnitude;
				colliderL2Ws[i] = transform.localToWorldMatrix;
				Rigidbody rigidbody = rigidbodiesArray[i];
				rigidbodyVelocitys[i] = rigidbody.velocity;
				rigidbodyAngularVelocitys[i] = rigidbody.angularVelocity;
				rigidbodyMasses[i] = rigidbody.mass;
				rigPositions[i] = rigidbody.position;
			}
		}
		for (int j = 0; j < 16; j++)
		{
			if (!hasCharacters[j])
			{
				continue;
			}
			MainController mainController = characters[j];
			float num = 1.5f;
			Vector3 position = characterHips[j].position;
			foreach (Bounds submarinesAreaBound in submarinesAreaBounds)
			{
				if (submarinesAreaBound.Contains(position))
				{
					num = 2.05f;
					break;
				}
			}
			if (position.y < inputHeight * 0.75f - num)
			{
				if (!isCharacterUnderWaters[j])
				{
					isCharacterUnderWaters[j] = true;
					mainController.PowerConsumptionSpeedMultiByEnvir = 1.3f;
					mainController.PowerRegenSpeedMultiByEnvir = 0f;
				}
				characterUnderWaterDurs[j] += GreenUtility.DeltaTime;
				mainController.SetPower(Mathf.Clamp(mainController.GetPower() - GreenUtility.DeltaTime * powerLostPerSecInWater, 0f, 99999f));
			}
			else if (isCharacterUnderWaters[j])
			{
				mainController.PowerConsumptionSpeedMultiByEnvir = 1f;
				mainController.PowerRegenSpeedMultiByEnvir = 1f;
				isCharacterUnderWaters[j] = false;
				characterUnderWaterDurs[j] = 0f;
			}
			float value2 = 1f;
			if (mainController.powerForDisplay == 0)
			{
				value2 = 0.6f;
			}
			else if (!mainController.isConscious && isCharacterUnderWaters[j] && characterUnderWaterDurs[j] > 3.5f)
			{
				value2 = 0.6f;
			}
			buoyancyScales[j * 4] = value2;
			buoyancyScales[j * 4 + 1] = value2;
			buoyancyScales[j * 4 + 2] = value2;
			buoyancyScales[j * 4 + 3] = value2;
			bool isFrozen = mainController.characterStates.IsFrozen;
			IsFrozens[j * 4] = isFrozen;
			IsFrozens[j * 4 + 1] = isFrozen;
			IsFrozens[j * 4 + 2] = isFrozen;
			IsFrozens[j * 4 + 3] = isFrozen;
		}
		CalculateForceJob calculateForceJob = default(CalculateForceJob);
		calculateForceJob.hasColliders = hasColliders;
		calculateForceJob.IsFrozens = IsFrozens;
		calculateForceJob.tex = tex;
		calculateForceJob.texSize = texSize;
		calculateForceJob.dirBias = dirBias;
		calculateForceJob.boundses = boundses;
		calculateForceJob.capsuleColliderParameterses = capsuleColliderParameterses;
		calculateForceJob.rigPositions = rigPositions;
		calculateForceJob.scales = scales;
		calculateForceJob.colliderL2Ws = colliderL2Ws;
		calculateForceJob.buoyancyScales = buoyancyScales;
		calculateForceJob.extraForceAreaBoundsArray = extraForceAreaBoundsArray;
		calculateForceJob.rigidbodyVelocitys = rigidbodyVelocitys;
		calculateForceJob.rigidbodyAngularVelocitys = rigidbodyAngularVelocitys;
		calculateForceJob.rigidbodyMasses = rigidbodyMasses;
		calculateForceJob.inputHeight = inputHeight;
		calculateForceJob.buoyancyMul = buoyancyMul;
		calculateForceJob.defaultWaterVelocity = defaultWaterVelocity;
		calculateForceJob.k1 = k1;
		calculateForceJob.k2 = k2;
		calculateForceJob.oceanW2L = oceanW2L;
		calculateForceJob.forceAddAtPoses = forceAddAtPoses;
		calculateForceJob.addForcePositions = addForcePositions;
		calculateForceJob.forces = forces;
		calculateForceJob.torques = torques;
		CalculateForceJob jobData = calculateForceJob;
		IJobForExtensions.Run(jobData, 64);
		for (int k = 0; k < 64; k++)
		{
			if (hasColliders[k])
			{
				Rigidbody rigidbody2 = rigidbodiesArray[k];
				rigidbody2.AddForceAtPosition(forceAddAtPoses[k] + forces[k], addForcePositions[k], ForceMode.Force);
				rigidbody2.AddTorque(torques[k]);
			}
		}
	}

	public void Awake()
	{
		clm = SingletonMonoBehaviour<CharacterListManager>.singleton;
		clm.AddCharacterCallback(this);
		config = AssetBundleManager.LoadAssetFromFile<RedOctoberMechanicsConfig>("mechanicsconfig", "RedOctoberMechanicsConfig");
		k1 = 20f * config.waterResistance;
		k2 = 20f * config.waterResistance;
		defaultWaterVelocity = config.waterVelocity;
		buoyancyMul = config.floatingForce;
		powerLostPerSecInWater = config.powerLostPerSecInWater;
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			cachedOHC = SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController;
		}
		if (cachedOHC == null)
		{
			if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
			{
				SingletonMonoBehaviour<GameControllerUtility>.singleton.AddOceanHeightControllerGeneratedCallback(this);
			}
		}
		else
		{
			cachedOHC.AddOceanHeightChangeCallback(this);
		}
		foreach (Collider extraForceArea in extraForceAreas)
		{
			extraForceArea.enabled = true;
			extraForceAreaBounds.Add(extraForceArea.bounds);
			extraForceArea.enabled = false;
		}
		extraForceAreaBoundsArray = new NativeArray<MyBounds>(extraForceAreaBounds.Count, Allocator.Persistent);
		for (int i = 0; i < extraForceAreaBoundsArray.Length; i++)
		{
			Bounds bounds = extraForceAreaBounds[i];
			extraForceAreaBoundsArray[i] = new MyBounds
			{
				max = bounds.max,
				min = bounds.min
			};
		}
		foreach (Collider submarineArea in submarineAreas)
		{
			submarineArea.enabled = true;
			submarinesAreaBounds.Add(submarineArea.bounds);
			submarineArea.enabled = false;
		}
		CacheTex2Array();
		oceanW2L = oceanCenter.worldToLocalMatrix;
		availableCharacterIndex = new Stack<int>(16);
		for (int j = 0; j < 16; j++)
		{
			availableCharacterIndex.Push(j);
		}
		hasCharacters = new NativeArray<bool>(16, Allocator.Persistent);
		characterRigidbodyUnderWaterCounts = new NativeArray<int>(16, Allocator.Persistent);
		isCharacterUnderWaters = new NativeArray<bool>(16, Allocator.Persistent);
		characterUnderWaterDurs = new NativeArray<float>(16, Allocator.Persistent);
		for (int k = 0; k < hasCharacters.Length; k++)
		{
			hasCharacters[k] = false;
		}
		hasColliders = new NativeArray<bool>(64, Allocator.Persistent);
		for (int l = 0; l < 64; l++)
		{
			hasColliders[l] = false;
		}
		IsFrozens = new NativeArray<bool>(64, Allocator.Persistent);
		boundses = new NativeArray<MyBounds>(64, Allocator.Persistent);
		capsuleColliderParameterses = new NativeArray<CapsuleColliderParameters>(64, Allocator.Persistent);
		rigPositions = new NativeArray<float3>(64, Allocator.Persistent);
		scales = new NativeArray<float>(64, Allocator.Persistent);
		colliderL2Ws = new NativeArray<float4x4>(64, Allocator.Persistent);
		buoyancyScales = new NativeArray<float>(64, Allocator.Persistent);
		rigidbodyVelocitys = new NativeArray<float3>(64, Allocator.Persistent);
		rigidbodyAngularVelocitys = new NativeArray<float3>(64, Allocator.Persistent);
		rigidbodyMasses = new NativeArray<float>(64, Allocator.Persistent);
		forceAddAtPoses = new NativeArray<float3>(64, Allocator.Persistent);
		addForcePositions = new NativeArray<float3>(64, Allocator.Persistent);
		forces = new NativeArray<float3>(64, Allocator.Persistent);
		torques = new NativeArray<float3>(64, Allocator.Persistent);
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	public void OnDestroy()
	{
		if (clm != null)
		{
			clm.RemoveCharacterCallback(this);
		}
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveOceanHeightControllerGeneratedCallback(this);
		}
		if (cachedOHC != null)
		{
			cachedOHC.RemoveOceanHeightChangeCallback(this);
		}
		hasCharacters.Dispose();
		characterRigidbodyUnderWaterCounts.Dispose();
		isCharacterUnderWaters.Dispose();
		characterUnderWaterDurs.Dispose();
		tex.Dispose();
		hasColliders.Dispose();
		IsFrozens.Dispose();
		boundses.Dispose();
		capsuleColliderParameterses.Dispose();
		rigPositions.Dispose();
		scales.Dispose();
		colliderL2Ws.Dispose();
		buoyancyScales.Dispose();
		extraForceAreaBoundsArray.Dispose();
		rigidbodyVelocitys.Dispose();
		rigidbodyAngularVelocitys.Dispose();
		rigidbodyMasses.Dispose();
		forceAddAtPoses.Dispose();
		addForcePositions.Dispose();
		forces.Dispose();
		torques.Dispose();
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		ExecuteFloatForceJob();
	}

	public void OnCharacterAdded(MainController mainController)
	{
		if (availableCharacterIndex.Count != 0)
		{
			int num = availableCharacterIndex.Pop();
			PhysicCharacterController physicCharacterController = mainController.physicCharacterController;
			hasCharacters[num] = true;
			characters[num] = mainController;
			characterHips[num] = physicCharacterController.GreenHip.transform;
			characterRigidbodyUnderWaterCounts[num] = 0;
			isCharacterUnderWaters[num] = false;
			characterUnderWaterDurs[num] = 0f;
			capsuleCollidersArray[num * 4] = (CapsuleCollider)physicCharacterController.foreLCollider;
			capsuleCollidersArray[num * 4 + 1] = (CapsuleCollider)physicCharacterController.foreRCollider;
			capsuleCollidersArray[num * 4 + 2] = (CapsuleCollider)physicCharacterController.chestCollider;
			capsuleCollidersArray[num * 4 + 3] = (CapsuleCollider)physicCharacterController.hipCollider;
			tranformsArray[num * 4] = physicCharacterController.GreenForeArmL.transform;
			tranformsArray[num * 4 + 1] = physicCharacterController.GreenForeArmR.transform;
			tranformsArray[num * 4 + 2] = physicCharacterController.GreenChest.transform;
			tranformsArray[num * 4 + 3] = physicCharacterController.GreenHip.transform;
			rigidbodiesArray[num * 4] = physicCharacterController.foreLRigidbody;
			rigidbodiesArray[num * 4 + 1] = physicCharacterController.foreRRigidbody;
			rigidbodiesArray[num * 4 + 2] = physicCharacterController.chestRigidbody;
			rigidbodiesArray[num * 4 + 3] = physicCharacterController.hipRigidbody;
			hasColliders[num * 4] = true;
			hasColliders[num * 4 + 1] = true;
			hasColliders[num * 4 + 2] = true;
			hasColliders[num * 4 + 3] = true;
			IsFrozens[num * 4] = false;
			IsFrozens[num * 4 + 1] = false;
			IsFrozens[num * 4 + 2] = false;
			IsFrozens[num * 4 + 3] = false;
			CapsuleCollider capsuleCollider = capsuleCollidersArray[num * 4];
			float radius = capsuleCollider.radius;
			float height = capsuleCollider.height;
			float3 @float;
			float3 positionB;
			if (capsuleCollider.direction == 0)
			{
				@float = new float3(1f, 0f, 0f) * (radius + height);
				positionB = -@float;
			}
			else if (capsuleCollider.direction == 1)
			{
				@float = new float3(0f, 1f, 0f) * height;
				positionB = -@float;
			}
			else
			{
				@float = new float3(0f, 0f, 1f) * height;
				positionB = -@float;
			}
			capsuleColliderParameterses[num * 4] = new CapsuleColliderParameters
			{
				radius = radius,
				positionA = @float,
				positionB = positionB,
				volume = (float)Math.PI * 3f / 4f * Mathf.Pow(radius, 3f) + (float)Math.PI * Mathf.Pow(radius, 2f) * height,
				canAddAngularDrag = true
			};
			CapsuleCollider capsuleCollider2 = capsuleCollidersArray[num * 4 + 1];
			float radius2 = capsuleCollider2.radius;
			float height2 = capsuleCollider2.height;
			float3 float2;
			float3 positionB2;
			if (capsuleCollider2.direction == 0)
			{
				float2 = new float3(1f, 0f, 0f) * (radius2 + height2);
				positionB2 = -float2;
			}
			else if (capsuleCollider2.direction == 1)
			{
				float2 = new float3(0f, 1f, 0f) * height2;
				positionB2 = -float2;
			}
			else
			{
				float2 = new float3(0f, 0f, 1f) * height2;
				positionB2 = -float2;
			}
			capsuleColliderParameterses[num * 4 + 1] = new CapsuleColliderParameters
			{
				radius = radius2,
				positionA = float2,
				positionB = positionB2,
				volume = (float)Math.PI * 3f / 4f * Mathf.Pow(radius2, 3f) + (float)Math.PI * Mathf.Pow(radius2, 2f) * height2,
				canAddAngularDrag = true
			};
			CapsuleCollider capsuleCollider3 = capsuleCollidersArray[num * 4 + 2];
			float radius3 = capsuleCollider3.radius;
			float height3 = capsuleCollider3.height;
			float3 float3;
			float3 positionB3;
			if (capsuleCollider3.direction == 0)
			{
				float3 = new float3(1f, 0f, 0f) * (radius3 + height3);
				positionB3 = -float3;
			}
			else if (capsuleCollider3.direction == 1)
			{
				float3 = new float3(0f, 1f, 0f) * height3;
				positionB3 = -float3;
			}
			else
			{
				float3 = new float3(0f, 0f, 1f) * height3;
				positionB3 = -float3;
			}
			capsuleColliderParameterses[num * 4 + 2] = new CapsuleColliderParameters
			{
				radius = radius3,
				positionA = float3,
				positionB = positionB3,
				volume = (float)Math.PI * 3f / 4f * Mathf.Pow(radius3, 3f) + (float)Math.PI * Mathf.Pow(radius3, 2f) * height3,
				canAddAngularDrag = true
			};
			CapsuleCollider capsuleCollider4 = capsuleCollidersArray[num * 4 + 3];
			float radius4 = capsuleCollider4.radius;
			float height4 = capsuleCollider4.height;
			float3 float4;
			float3 positionB4;
			if (capsuleCollider4.direction == 0)
			{
				float4 = new float3(1f, 0f, 0f) * (radius4 + height4);
				positionB4 = -float4;
			}
			else if (capsuleCollider4.direction == 1)
			{
				float4 = new float3(0f, 1f, 0f) * height4;
				positionB4 = -float4;
			}
			else
			{
				float4 = new float3(0f, 0f, 1f) * height4;
				positionB4 = -float4;
			}
			capsuleColliderParameterses[num * 4 + 3] = new CapsuleColliderParameters
			{
				radius = radius4,
				positionA = float4,
				positionB = positionB4,
				volume = (float)Math.PI * 3f / 4f * Mathf.Pow(radius4, 3f) + (float)Math.PI * Mathf.Pow(radius4, 2f) * height4,
				canAddAngularDrag = false
			};
		}
	}

	public void OnCharacterRemoved(MainController mainController)
	{
		int num = Array.IndexOf(characters, mainController);
		availableCharacterIndex.Push(num);
		hasCharacters[num] = false;
		hasColliders[num * 4] = false;
		hasColliders[num * 4 + 1] = false;
		hasColliders[num * 4 + 2] = false;
		hasColliders[num * 4 + 3] = false;
	}

	void OceanHeightController.IOceanHeightChangedCallbacks.OnOceanHeightChanged(float height)
	{
		inputHeight = height;
	}

	public void OnOceanHeightControllerGenerated(OceanHeightController oceanHeightController)
	{
		cachedOHC = oceanHeightController;
		oceanHeightController.AddOceanHeightChangeCallback(this);
	}
}
