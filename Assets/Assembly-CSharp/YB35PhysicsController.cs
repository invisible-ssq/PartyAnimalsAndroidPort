using System.Collections.Generic;
using Replay;
using UnityEngine;

public class YB35PhysicsController : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private Vector3 defaultPosition;

	private float defaultVirtualV = 100f;

	public Rigidbody myRigidbody;

	public Transform myTransform;

	private float planeMass = 2000f;

	private Vector3 planeGravity;

	private Vector3 currentVirtualV3;

	private Vector3 lastVirtualV3;

	private Vector3 currentVirtualCenterOfMassVelocityRelativeToCenterOfMass = Vector3.zero;

	private Vector3 lastVirtualCenterOfMassVelocityRelativeToCenterOfMass = Vector3.zero;

	private float thrusterForceMul;

	private float k = 0.2f;

	private Vector3 virtualPlaneOffset = Vector3.zero;

	public List<RotorController> RotorControllers;

	public ConfigurableJoint LInnerWine;

	public ConfigurableJoint LOuterWine;

	public ConfigurableJoint RInnerWine;

	public ConfigurableJoint ROuterWine;

	public MoveCloudAndParticle moveCloudAndParticle;

	private Vector3 planeHeadDir;

	private Vector3 planeUpDir;

	private Vector3 planeRightDir;

	private Vector3 vOnPlaneHeadingDir;

	private float rollAngleBias;

	private float yawAngleBias;

	private float pitchAngleBias;

	private Queue<float> cachedRollAngleBiases = new Queue<float>(300);

	private Vector3 lOuterWineRotation = Vector3.zero;

	private Vector3 rOuterWineRotation = Vector3.zero;

	private Vector3 lInnerWineRotation = Vector3.zero;

	private Vector3 rInnerWineRotation = Vector3.zero;

	private Vector3 currentLOuterRotateSpeed = Vector3.zero;

	private Vector3 currentROuterRotateSpeed = Vector3.zero;

	private Vector3 currentLInnerRotateSpeed = Vector3.zero;

	private Vector3 currentRInnerRotateSpeed = Vector3.zero;

	private Vector3 rotorSpeedOutput = Vector3.zero;

	private float disturbedAmountOnLeftRightDir = 0f;

	private float disturbedAmountOnLeftRightDirS;

	private float maxAngularV = 3f;

	private bool isSpeedingUp = false;

	private bool isSlowingDown = false;

	private float speedingUpMul = 50f;

	private float slowingDownMul = 35f;

	private bool isAdjustingRoll = false;

	private bool isAdjustingYaw = false;

	private bool isAdjustingPitch = false;

	private bool isClimbingUp = false;

	private bool isFallingDown = false;

	private float rollNotBalanceDur = 0f;

	private float yawNotBalanceDur = 0f;

	private float pitchNotBalanceDur = 0f;

	private float rollAdjustingDur = 0f;

	private float yawAdjustingDur = 0f;

	private float pitchAdjustingDur = 0f;

	private float climbingUpDur = 0f;

	private float fallingDownDur = 0f;

	private float climbingUpEndDur = 0f;

	private float fallingDownEndDur = 0f;

	private float torqueCoefOnRoll = 0f;

	private float torqueCoefOnYaw = 0f;

	private float torqueCoefOnPitch = 0f;

	private float torqueMulOnRoll = 30f;

	private float torqueMulOnYaw = 30f;

	private float torqueMulOnPitch = 30f;

	private float lastAngularSpeedOnRoll;

	private float maxRotateSpeed = 1f;

	private float rotationTurbalulenceSpanDur = 0f;

	private float rotationTurbalulenceIntensity = 0f;

	private bool rotationTurbalenceSwitch = false;

	private float rollLimit = 35f;

	private float yawLimit = 45f;

	private float pitchLimit = 23f;

	public float extraWindSpeed { get; set; }

	public void Awake()
	{
		defaultPosition = myRigidbody.position;
		thrusterForceMul = defaultVirtualV * defaultVirtualV * k;
		currentVirtualV3 = myTransform.right * defaultVirtualV;
		lastVirtualV3 = currentVirtualV3;
		planeGravity = planeMass * 18f * Vector3.down;
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void CacheProperties()
	{
		lastVirtualV3 = currentVirtualV3;
		planeHeadDir = myTransform.right;
		planeUpDir = myTransform.up;
		planeRightDir = myTransform.forward;
		vOnPlaneHeadingDir = Vector3.Project(currentVirtualV3, planeHeadDir);
		rollAngleBias = Vector3.SignedAngle(Vector3.ProjectOnPlane(planeUpDir, Vector3.right), Vector3.up, Vector3.right);
		if (cachedRollAngleBiases.Count >= 300)
		{
			cachedRollAngleBiases.Dequeue();
		}
		cachedRollAngleBiases.Enqueue(rollAngleBias);
		yawAngleBias = Vector3.SignedAngle(Vector3.ProjectOnPlane(planeHeadDir, Vector3.up), Vector3.right, Vector3.up);
		pitchAngleBias = Vector3.SignedAngle(Vector3.ProjectOnPlane(planeUpDir, Vector3.forward), Vector3.up, Vector3.forward);
		virtualPlaneOffset += currentVirtualV3 * GreenUtility.DeltaTime;
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (!(SingletonMonoBehaviour<ReplayManager>.singleton != null) || !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			CacheProperties();
			CalculateVelocity();
			AddAirAngularDrag();
			AddLinearDrag();
			AutoPilotAndAddForce();
			AddRotationTurbulence();
			LimitPositionByForce(DisturbedPosition());
			LimitAngleByTorque();
			ChangeRotorSpeed();
			RotateWines();
			moveCloudAndParticle.planeVelocity = currentVirtualV3;
		}
	}

	private void RotateWines()
	{
		Vector3 vector;
		Vector3 vector2;
		if (torqueCoefOnYaw < 0f)
		{
			vector = new Vector3(0f, 25f * Mathf.Clamp01(torqueCoefOnYaw / -0.001f), 0f);
			vector2 = Vector3.zero;
		}
		else
		{
			vector = Vector3.zero;
			vector2 = new Vector3(0f, 25f * Mathf.Clamp01(torqueCoefOnYaw / 0.001f), 0f);
		}
		float value = torqueCoefOnPitch / 0.0015f;
		float value2 = torqueCoefOnRoll / 0.002f;
		if (rollAngleBias < -20f)
		{
			value2 = -1f;
		}
		if (rollAngleBias > 20f)
		{
			value2 = 1f;
		}
		if (pitchAngleBias < -11f)
		{
			value = -1f;
		}
		if (pitchAngleBias > 11f)
		{
			value = 1f;
		}
		Vector3 target = new Vector3(0f, Mathf.Clamp(20f * Mathf.Clamp(value, -1f, 1f) + 20f * Mathf.Clamp(value2, -1f, 1f), -30f, 30f), 0f);
		Vector3 target2 = new Vector3(0f, Mathf.Clamp(20f * Mathf.Clamp(value, -1f, 1f) - 20f * Mathf.Clamp(value2, -1f, 1f), -30f, 30f), 0f);
		vector = new Vector3(vector.x, Mathf.Clamp(vector.y + target.y, -30f, 30f), vector.z);
		vector2 = new Vector3(vector2.x, Mathf.Clamp(vector2.y + target2.y, -30f, 30f), vector2.z);
		lOuterWineRotation = Vector3.SmoothDamp(lOuterWineRotation, vector, ref currentLOuterRotateSpeed, 0.3f);
		rOuterWineRotation = Vector3.SmoothDamp(rOuterWineRotation, vector2, ref currentROuterRotateSpeed, 0.3f);
		lInnerWineRotation = Vector3.SmoothDamp(lInnerWineRotation, target, ref currentLInnerRotateSpeed, 0.3f);
		rInnerWineRotation = Vector3.SmoothDamp(rInnerWineRotation, target2, ref currentRInnerRotateSpeed, 0.3f);
		LOuterWine.targetRotation = Quaternion.Euler(lOuterWineRotation);
		ROuterWine.targetRotation = Quaternion.Euler(rOuterWineRotation);
		LInnerWine.targetRotation = Quaternion.Euler(lInnerWineRotation);
		RInnerWine.targetRotation = Quaternion.Euler(rInnerWineRotation);
	}

	private void ChangeRotorSpeed()
	{
		Vector3 target = new Vector3(Mathf.Clamp(Mathf.Pow(Mathf.Max(Mathf.Sqrt(Mathf.Max(thrusterForceMul, 0f) * 5f) * 2.857f - 85.714f, 0f) * GreenUtility.DeltaTime, 1.25f) * 100f, 180f, 650f), 0f, 0f);
		foreach (RotorController rotorController in RotorControllers)
		{
			rotorController.rotSpeed = Vector3.SmoothDamp(rotorController.rotSpeed, target, ref rotorSpeedOutput, 0.2f, 10000f);
			rotorController.UpdateRotorRotation();
		}
	}

	private Vector3 DisturbedPosition()
	{
		Vector3 vector = defaultPosition;
		float num = (Mathf.PerlinNoise(0.2f * Time.timeSinceLevelLoad, 0.2f * Time.timeSinceLevelLoad) - 0.5f) * 2f * 1.3f;
		float num2 = (Mathf.PerlinNoise(0.15f * Time.timeSinceLevelLoad, 0.15f * Time.timeSinceLevelLoad) - 0.5f) * 2f;
		vector += num * Vector3.up + num2 * Vector3.forward;
		float num3 = Vector3.Dot(currentVirtualV3 - lastVirtualV3, Vector3.forward);
		if (Mathf.Abs(num3) > 0.0005f)
		{
			num3 *= 40f;
		}
		else
		{
			if (disturbedAmountOnLeftRightDir > 0f)
			{
				num3 = (0f - GreenUtility.DeltaTime) * 15f;
			}
			if (disturbedAmountOnLeftRightDir < 0f)
			{
				num3 = GreenUtility.DeltaTime * 15f;
			}
		}
		disturbedAmountOnLeftRightDir = Mathf.SmoothDamp(disturbedAmountOnLeftRightDir, Mathf.Clamp(disturbedAmountOnLeftRightDir + num3, -20f, 20f), ref disturbedAmountOnLeftRightDirS, 0.5f);
		return vector + disturbedAmountOnLeftRightDir * Vector3.forward;
	}

	private float DisturbedRotationMul()
	{
		float num = (Mathf.PerlinNoise(0.4f * Time.timeSinceLevelLoad, 0.4f * Time.timeSinceLevelLoad) - 0.4586f) * 2f * 1.3f;
		float num2 = (Mathf.PerlinNoise(0.3f * Time.timeSinceLevelLoad, 0.3f * Time.timeSinceLevelLoad) - 0.4586f) * 2f;
		return num + num2;
	}

	private void CalculateVelocity()
	{
		Vector3 vector = Vector3.Project(currentVirtualV3, planeUpDir);
		Vector3 vector2 = Vector3.Project(currentVirtualV3, planeRightDir);
		float num = Mathf.Pow(vOnPlaneHeadingDir.magnitude, 2f);
		Vector3 vector3 = planeHeadDir * thrusterForceMul;
		Vector3 vector4 = k * num * ((Vector3.Dot(vOnPlaneHeadingDir, planeHeadDir) > 0f) ? (-1f) : 1f) * planeHeadDir;
		Vector3 vector5 = 0.0018f * planeMass * num * planeUpDir + 0.18f * planeMass * Mathf.Pow(vector.magnitude, 2f) * -vector.normalized;
		Vector3 vector6 = 0.2f * planeMass * Mathf.Pow(vector2.magnitude, 2f) * -vector2.normalized;
		Vector3 vector7 = vector3 + vector4 + vector5 + planeGravity + vector6;
		currentVirtualV3 += vector7 / planeMass * GreenUtility.DeltaTime;
	}

	private void AddAirAngularDrag()
	{
		Vector3 angularVelocity = myRigidbody.angularVelocity;
		myRigidbody.angularVelocity *= Mathf.Pow(1f - Mathf.Clamp01(angularVelocity.magnitude / maxAngularV), 0.5f);
	}

	private void AddLinearDrag()
	{
		Vector3 velocity = myRigidbody.velocity;
		Vector3 vector = Vector3.Project(velocity, planeUpDir);
		Vector3 vector2 = Vector3.ProjectOnPlane(velocity, planeUpDir);
		myRigidbody.AddForce(-vector.normalized * (0.25f * Mathf.Pow(vector.magnitude, 2f)) + -vector2.normalized * (0.2f * Mathf.Pow(vector2.magnitude, 2f)), ForceMode.VelocityChange);
	}

	private void AutoPilotAndAddForce()
	{
		float num = Vector3.Dot(vOnPlaneHeadingDir, planeHeadDir);
		if (num < 90f)
		{
			isSpeedingUp = true;
		}
		if (isSpeedingUp)
		{
			thrusterForceMul += Mathf.Pow((100f - num) / 70f, 2f) * speedingUpMul;
			if (num > 110f)
			{
				isSpeedingUp = false;
			}
		}
		if (num > 110f)
		{
			isSlowingDown = true;
		}
		if (isSlowingDown)
		{
			thrusterForceMul -= Mathf.Pow((num - 110f) / 150f, 2f) * slowingDownMul;
			if (num < 105f)
			{
				isSlowingDown = false;
			}
		}
		thrusterForceMul = Mathf.Clamp(thrusterForceMul, 0f, 25000f);
		Vector3 angularVelocity = myRigidbody.angularVelocity;
		float num2 = rollAngleBias;
		if (isAdjustingRoll)
		{
			rollAdjustingDur += GreenUtility.DeltaTime;
			float num3 = Vector3.Dot(angularVelocity, planeHeadDir);
			float num4 = Mathf.Clamp(num2 / 180f * 1f, -0.25f, 0.25f);
			float num5 = num4 - num3;
			float f = (num3 - lastAngularSpeedOnRoll) / GreenUtility.DeltaTime;
			if (Mathf.Abs(f) < 0.001f && Mathf.Abs(num3) < 1E-06f && Mathf.Abs(num2) < 0.1f && rollAdjustingDur > 20f)
			{
				isAdjustingRoll = false;
				rollAdjustingDur = 0f;
			}
			else
			{
				torqueCoefOnRoll = num5 * GreenUtility.DeltaTime * torqueMulOnRoll * Mathf.SmoothStep(0f, 1f, rollAdjustingDur * 0.25f);
			}
			lastAngularSpeedOnRoll = num3;
		}
		else
		{
			float num6 = Mathf.Abs(num2);
			if (num6 > 3f)
			{
				rollNotBalanceDur += GreenUtility.DeltaTime * (num6 - 3f) / 17f;
			}
			else
			{
				rollNotBalanceDur -= GreenUtility.DeltaTime * 3f;
				rollNotBalanceDur = Mathf.Max(rollNotBalanceDur, 0f);
			}
			if (rollNotBalanceDur > 12f)
			{
				isAdjustingRoll = true;
				rollNotBalanceDur = 0f;
				lastAngularSpeedOnRoll = Vector3.Dot(angularVelocity, planeHeadDir);
			}
		}
		myRigidbody.AddTorque(planeHeadDir * torqueCoefOnRoll, ForceMode.VelocityChange);
		float num7 = yawAngleBias;
		if (isAdjustingYaw)
		{
			yawAdjustingDur += GreenUtility.DeltaTime;
			float num8 = Vector3.Dot(angularVelocity, planeUpDir);
			float num9 = Mathf.Clamp(num7 / 180f, -0.25f, 0.25f);
			float num10 = num9 - num8;
			if (Mathf.Abs(num7) < 0.1f && yawAdjustingDur > 15f)
			{
				isAdjustingYaw = false;
				torqueCoefOnYaw = 0f;
				yawAdjustingDur = 0f;
			}
			else
			{
				torqueCoefOnYaw = num10 * GreenUtility.DeltaTime * torqueMulOnYaw * Mathf.SmoothStep(0f, 1f, yawAdjustingDur * 0.33f);
			}
		}
		else
		{
			float num11 = Mathf.Abs(num7);
			if (num11 > 1f)
			{
				yawNotBalanceDur += GreenUtility.DeltaTime * (num11 - 1f) / 3f;
			}
			else
			{
				yawNotBalanceDur -= GreenUtility.DeltaTime * 2f;
				yawNotBalanceDur = Mathf.Max(yawNotBalanceDur, 0f);
			}
			if (yawNotBalanceDur > 2f)
			{
				isAdjustingYaw = true;
				yawNotBalanceDur = 0f;
			}
		}
		myRigidbody.AddTorque(planeUpDir * torqueCoefOnYaw, ForceMode.VelocityChange);
		float num12 = pitchAngleBias;
		float y = virtualPlaneOffset.y;
		if (y < -250f)
		{
			isClimbingUp = true;
		}
		if (y > 800f)
		{
			isFallingDown = true;
		}
		if (isClimbingUp)
		{
			if (climbingUpEndDur > 6f)
			{
				isClimbingUp = false;
				climbingUpDur = 0f;
				torqueCoefOnPitch = 0f;
				climbingUpEndDur = 0f;
			}
			else
			{
				if (y > -50f)
				{
					climbingUpEndDur += GreenUtility.DeltaTime;
				}
				climbingUpDur += GreenUtility.DeltaTime;
				float num13 = 12f * Mathf.SmoothStep(0.15f, 1f, Mathf.Clamp01((-80f - y) / 30f));
				float num14 = Vector3.Dot(angularVelocity, planeRightDir);
				float num15 = Mathf.Clamp((num12 + num13) / 180f, -0.25f, 0.25f);
				float num16 = num15 - num14;
				torqueCoefOnPitch = num16 * GreenUtility.DeltaTime * torqueMulOnPitch * Mathf.SmoothStep(0f, 1f, climbingUpDur * 0.33f);
			}
		}
		if (isFallingDown)
		{
			if (fallingDownEndDur > 10f)
			{
				isFallingDown = false;
				fallingDownDur = 0f;
				torqueCoefOnPitch = 0f;
				fallingDownEndDur = 0f;
			}
			else
			{
				if (y < 500f)
				{
					fallingDownEndDur += GreenUtility.DeltaTime;
				}
				fallingDownDur += GreenUtility.DeltaTime;
				float num17 = 13f * Mathf.SmoothStep(0.3f, 1f, Mathf.Clamp01((y - 500f) / 20f));
				float num18 = Vector3.Dot(angularVelocity, planeRightDir);
				float num19 = Mathf.Clamp((num12 - num17) / 180f, -0.25f, 0.25f);
				float num20 = num19 - num18;
				torqueCoefOnPitch = num20 * GreenUtility.DeltaTime * torqueMulOnPitch * Mathf.SmoothStep(0f, 1f, fallingDownDur * 0.33f);
			}
		}
		if (!isClimbingUp && !isFallingDown)
		{
			if (isAdjustingPitch)
			{
				pitchAdjustingDur += GreenUtility.DeltaTime;
				float num21 = Vector3.Dot(angularVelocity, planeRightDir);
				float num22 = Mathf.Clamp(num12 / 180f, -0.25f, 0.25f);
				float num23 = num22 - num21;
				if (Mathf.Abs(num12) < 0.1f && pitchAdjustingDur > 20f)
				{
					isAdjustingPitch = false;
					pitchAdjustingDur = 0f;
				}
				else
				{
					torqueCoefOnPitch = num23 * GreenUtility.DeltaTime * torqueMulOnPitch * Mathf.SmoothStep(0f, 1f, pitchAdjustingDur * 0.33f);
				}
			}
			else
			{
				float num24 = Mathf.Abs(num12);
				if (num24 > 1f)
				{
					pitchNotBalanceDur += GreenUtility.DeltaTime * (num24 - 1f) / 8f;
				}
				else
				{
					pitchNotBalanceDur -= GreenUtility.DeltaTime;
					pitchNotBalanceDur = Mathf.Max(pitchNotBalanceDur, 0f);
				}
				if (pitchNotBalanceDur > 15f)
				{
					isAdjustingPitch = true;
					pitchNotBalanceDur = 0f;
				}
			}
		}
		myRigidbody.AddTorque(planeRightDir * torqueCoefOnPitch, ForceMode.VelocityChange);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawRay(myTransform.position, currentVirtualV3 * 0.1f);
	}

	private void LimitPositionByForce(Vector3 posToFollow)
	{
		Vector3 vector = myRigidbody.position - posToFollow;
		float magnitude = vector.magnitude;
		Vector3 force = -vector.normalized * Mathf.SmoothStep(0f, 1f, magnitude);
		myRigidbody.AddForce(force, ForceMode.VelocityChange);
	}

	private void AddRotationTurbulence()
	{
		if (rotationTurbalenceSwitch)
		{
			if (rotationTurbalulenceSpanDur <= 0f)
			{
				rotationTurbalulenceSpanDur = Random.Range(10f, 35f);
				rotationTurbalenceSwitch = !rotationTurbalenceSwitch;
			}
			else
			{
				rotationTurbalulenceSpanDur -= GreenUtility.DeltaTime;
			}
			if (!isAdjustingRoll || true)
			{
				Vector3 vector = planeHeadDir * (DisturbedRotationMul() * rotationTurbalulenceIntensity);
				myRigidbody.AddTorque(vector * GreenUtility.DeltaTime, ForceMode.VelocityChange);
			}
		}
		else if (rotationTurbalulenceSpanDur <= 0f)
		{
			rotationTurbalulenceSpanDur = Random.Range(3f, 15f);
			rotationTurbalulenceIntensity = Random.Range(0.05f, 0.16f);
			rotationTurbalenceSwitch = !rotationTurbalenceSwitch;
		}
		else
		{
			rotationTurbalulenceSpanDur -= GreenUtility.DeltaTime;
		}
	}

	private void LimitAngleByTorque()
	{
		Vector3 angularVelocity = myRigidbody.angularVelocity;
		Quaternion rotation = myRigidbody.rotation;
		float num = Mathf.Abs(rollAngleBias);
		if (num > rollLimit - 10f)
		{
			if (num > rollLimit)
			{
				if (rollAngleBias > 0f)
				{
					rotation *= Quaternion.Euler(rollAngleBias - rollLimit, 0f, 0f);
				}
				else
				{
					rotation *= Quaternion.Euler(rollAngleBias + rollLimit, 0f, 0f);
				}
			}
			if (rollAngleBias > 0f)
			{
				Vector3 vector = Vector3.Project(angularVelocity, Vector3.right);
				if (Vector3.Dot(vector, Vector3.right) < 0f)
				{
					angularVelocity -= vector * Mathf.Pow((num - (rollLimit - 10f)) / 10f, 2f);
				}
			}
			else
			{
				Vector3 vector2 = Vector3.Project(angularVelocity, Vector3.right);
				if (Vector3.Dot(vector2, Vector3.right) > 0f)
				{
					angularVelocity -= vector2 * Mathf.Pow((num - (rollLimit - 10f)) / 10f, 2f);
				}
			}
		}
		if (Mathf.Abs(yawAngleBias) > yawLimit)
		{
			if (yawAngleBias > 0f)
			{
				rotation *= Quaternion.Euler(0f, yawAngleBias - yawLimit, 0f);
			}
			else
			{
				rotation *= Quaternion.Euler(0f, yawAngleBias + yawLimit, 0f);
			}
			angularVelocity -= Vector3.Project(angularVelocity, Vector3.up);
		}
		float num2 = Mathf.Abs(pitchAngleBias);
		if (num2 > pitchLimit - 10f)
		{
			if (num2 > pitchLimit)
			{
				if (pitchAngleBias > 0f)
				{
					rotation *= Quaternion.Euler(0f, 0f, pitchAngleBias - pitchLimit);
				}
				else
				{
					rotation *= Quaternion.Euler(0f, 0f, pitchAngleBias + pitchLimit);
				}
			}
			if (pitchAngleBias > 0f)
			{
				Vector3 vector3 = Vector3.Project(angularVelocity, Vector3.forward);
				if (Vector3.Dot(vector3, Vector3.forward) < 0f)
				{
					angularVelocity -= vector3 * Mathf.Pow((num2 - (pitchLimit - 10f)) / 10f, 2f);
				}
			}
			else
			{
				Vector3 vector4 = Vector3.Project(angularVelocity, Vector3.forward);
				if (Vector3.Dot(vector4, Vector3.forward) > 0f)
				{
					angularVelocity -= vector4 * Mathf.Pow((num2 - (pitchLimit - 10f)) / 10f, 2f);
				}
			}
		}
		myRigidbody.MoveRotation(rotation);
		myRigidbody.angularVelocity = angularVelocity;
	}
}
