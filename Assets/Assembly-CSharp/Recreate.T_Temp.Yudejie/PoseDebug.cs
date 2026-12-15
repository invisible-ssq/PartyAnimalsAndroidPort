using UnityEngine;

namespace Recreate.T_Temp.Yudejie;

public class PoseDebug : MonoBehaviour
{
	private class JointAndLimit
	{
		public ConfigurableJoint joint { get; private set; }

		public float xMin { get; private set; }

		public float xMax { get; private set; }

		public float yMin { get; private set; }

		public float yMax { get; private set; }

		public float zMin { get; private set; }

		public float zMax { get; private set; }

		public JointAndLimit(GameObject bodyPart)
		{
			joint = bodyPart.GetComponent<ConfigurableJoint>();
			xMin = joint.lowAngularXLimit.limit;
			xMax = joint.highAngularXLimit.limit;
			yMin = 0f - joint.angularYLimit.limit;
			yMax = 0f - yMin;
			zMin = 0f - joint.angularZLimit.limit;
			zMax = 0f - zMin;
		}
	}

	private PhysicCharacterController pcc;

	public bool debugMode;

	public bool freezeHip = false;

	private JointAndLimit headJoint;

	private JointAndLimit chestJoint;

	private JointAndLimit waistJoint;

	private JointAndLimit upperLJoint;

	private JointAndLimit upperRJoint;

	private JointAndLimit foreLJoint;

	private JointAndLimit foreRJoint;

	private JointAndLimit legL1Joint;

	private JointAndLimit legR1Joint;

	private JointAndLimit legL2Joint;

	private JointAndLimit legR2Joint;

	private Rigidbody hipRigidbody;

	[Range(0f, 1f)]
	public float headX;

	[Range(0f, 1f)]
	public float headY;

	[Range(0f, 1f)]
	public float headZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float chestX;

	[Range(0f, 1f)]
	public float chestY;

	[Range(0f, 1f)]
	public float chestZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float waistX;

	[Range(0f, 1f)]
	public float waistY;

	[Range(0f, 1f)]
	public float waistZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float upperLX;

	[Range(0f, 1f)]
	public float upperLY;

	[Range(0f, 1f)]
	public float upperLZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float upperRX;

	[Range(0f, 1f)]
	public float upperRY;

	[Range(0f, 1f)]
	public float upperRZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float foreLX;

	[Range(0f, 1f)]
	public float foreLY;

	[Range(0f, 1f)]
	public float foreLZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float foreRX;

	[Range(0f, 1f)]
	public float foreRY;

	[Range(0f, 1f)]
	public float foreRZ;

	[Space(10f)]
	[Range(0f, 1f)]
	public float legL1X;

	[Range(0f, 1f)]
	public float legL1Y;

	[Range(0f, 1f)]
	public float legL1Z;

	[Space(10f)]
	[Range(0f, 1f)]
	public float legR1X;

	[Range(0f, 1f)]
	public float legR1Y;

	[Range(0f, 1f)]
	public float legR1Z;

	[Space(10f)]
	[Range(0f, 1f)]
	public float legL2X;

	[Range(0f, 1f)]
	public float legL2Y;

	[Range(0f, 1f)]
	public float legL2Z;

	[Space(10f)]
	[Range(0f, 1f)]
	public float legR2X;

	[Range(0f, 1f)]
	public float legR2Y;

	[Range(0f, 1f)]
	public float legR2Z;

	private JointDrive jd = new JointDrive
	{
		positionSpring = 2000f,
		maximumForce = float.PositiveInfinity
	};

	private void Start()
	{
		pcc = GetComponent<PhysicCharacterController>();
		debugMode = true;
		hipRigidbody = pcc.GreenHip.GetComponent<Rigidbody>();
		hipRigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
		headJoint = new JointAndLimit(pcc.GreenHead);
		chestJoint = new JointAndLimit(pcc.GreenChest);
		waistJoint = new JointAndLimit(pcc.GreenWaist);
		upperLJoint = new JointAndLimit(pcc.GreenUpperArmL);
		upperRJoint = new JointAndLimit(pcc.GreenUpperArmR);
		foreLJoint = new JointAndLimit(pcc.GreenForeArmL);
		foreRJoint = new JointAndLimit(pcc.GreenForeArmR);
		legL1Joint = new JointAndLimit(pcc.GreenLegL1);
		legR1Joint = new JointAndLimit(pcc.GreenLegR1);
		legL2Joint = new JointAndLimit(pcc.GreenLegL2);
		legR2Joint = new JointAndLimit(pcc.GreenLegR2);
		ResetRotation();
	}

	public void ResetRotation()
	{
		InitializeBodyPartXYZ(headJoint, ref headX, ref headY, ref headZ);
		InitializeBodyPartXYZ(chestJoint, ref chestX, ref chestY, ref chestZ);
		InitializeBodyPartXYZ(waistJoint, ref waistX, ref waistY, ref waistZ);
		InitializeBodyPartXYZ(upperLJoint, ref upperLX, ref upperLY, ref upperLZ);
		InitializeBodyPartXYZ(upperRJoint, ref upperRX, ref upperRY, ref upperRZ);
		InitializeBodyPartXYZ(foreLJoint, ref foreLX, ref foreLY, ref foreLZ);
		InitializeBodyPartXYZ(foreRJoint, ref foreRX, ref foreRY, ref foreRZ);
		InitializeBodyPartXYZ(legL1Joint, ref legL1X, ref legL1Y, ref legL1Z);
		InitializeBodyPartXYZ(legR1Joint, ref legR1X, ref legR1Y, ref legR1Z);
		InitializeBodyPartXYZ(legL2Joint, ref legL2X, ref legL2Y, ref legL2Z);
		InitializeBodyPartXYZ(legR2Joint, ref legR2X, ref legR2Y, ref legR2Z);
	}

	private void InitializeBodyPartXYZ(JointAndLimit jointAndLimit, ref float x, ref float y, ref float z)
	{
		InitializeBodyPartX(jointAndLimit, ref x);
		InitializeBodyPartY(jointAndLimit, ref y);
		InitializeBodyPartZ(jointAndLimit, ref z);
	}

	private void SetJointDrive(JointAndLimit jointAndLimit)
	{
		jointAndLimit.joint.angularXDrive = jd;
		jointAndLimit.joint.angularYZDrive = jd;
	}

	private void InitializeBodyPartX(JointAndLimit jointAndLimit, ref float x)
	{
		Vector3 zero = Vector3.zero;
		float num = jointAndLimit.xMax - jointAndLimit.xMin;
		if (num <= 0f)
		{
			num = 1f;
		}
		x = (zero.x - jointAndLimit.xMin) / num;
	}

	private void InitializeBodyPartY(JointAndLimit jointAndLimit, ref float y)
	{
		Vector3 zero = Vector3.zero;
		float num = jointAndLimit.yMax * 2f;
		if (num <= 0f)
		{
			num = 1f;
		}
		y = (zero.y - jointAndLimit.yMin) / num;
	}

	private void InitializeBodyPartZ(JointAndLimit jointAndLimit, ref float z)
	{
		Vector3 zero = Vector3.zero;
		float num = jointAndLimit.zMax * 2f;
		if (num <= 0f)
		{
			num = 1f;
		}
		z = (zero.z - jointAndLimit.zMin) / num;
	}

	private void Update()
	{
		PhysicsDummyModeManager.IsPaused = debugMode;
		hipRigidbody.isKinematic = freezeHip;
		UpdateJointTR(headJoint, headX, headY, headZ);
		UpdateJointTR(chestJoint, chestX, chestY, chestZ);
		UpdateJointTR(waistJoint, waistX, waistY, waistZ);
		UpdateJointTR(upperLJoint, upperLX, upperLY, upperLZ);
		UpdateJointTR(upperRJoint, upperRX, upperRY, upperRZ);
		UpdateJointTR(foreLJoint, foreLX, foreLY, foreLZ);
		UpdateJointTR(foreRJoint, foreRX, foreRY, foreRZ);
		UpdateJointTR(legL1Joint, legL1X, legL1Y, legL1Z);
		UpdateJointTR(legR1Joint, legR1X, legR1Y, legR1Z);
		UpdateJointTR(legL2Joint, legL2X, legL2Y, legL2Z);
		UpdateJointTR(legR2Joint, legR2X, legR2Y, legR2Z);
		SetJointDrive(headJoint);
		SetJointDrive(waistJoint);
		SetJointDrive(chestJoint);
		SetJointDrive(upperLJoint);
		SetJointDrive(upperRJoint);
		SetJointDrive(foreLJoint);
		SetJointDrive(foreRJoint);
		SetJointDrive(legL1Joint);
		SetJointDrive(legR1Joint);
		SetJointDrive(legL2Joint);
		SetJointDrive(legR2Joint);
	}

	private void UpdateJointTR(JointAndLimit jointAndLimit, float x, float y, float z)
	{
		jointAndLimit.joint.targetRotation = Quaternion.Euler(Mathf.Lerp(jointAndLimit.xMin, jointAndLimit.xMax, x), Mathf.Lerp(jointAndLimit.yMin, jointAndLimit.yMax, y), Mathf.Lerp(jointAndLimit.zMin, jointAndLimit.zMax, z));
	}
}
