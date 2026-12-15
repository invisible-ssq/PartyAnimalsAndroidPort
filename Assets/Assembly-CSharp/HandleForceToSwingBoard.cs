using UnityEngine;

public class HandleForceToSwingBoard : MonoBehaviour
{
	public HingeJoint boardHingeJoint;

	public Transform handleTrans;

	public float boardForce = 7000f;

	public float boardVelocity = -15f;

	public float conditionAngle = 0f;

	public float staticSwingForce = 40f;

	public float staticSwingVelocity = 10f;

	private void Start()
	{
		handleTrans = GetComponent<Transform>();
	}

	private void Update()
	{
		if (handleTrans.eulerAngles.x >= 290f && handleTrans.eulerAngles.x <= 340f)
		{
			conditionAngle = handleTrans.eulerAngles.x;
			JointMotor motor = boardHingeJoint.motor;
			motor.force = boardForce;
			motor.targetVelocity = 0f - boardVelocity;
			motor.freeSpin = false;
			boardHingeJoint.motor = motor;
			boardHingeJoint.useMotor = true;
		}
		else if (handleTrans.eulerAngles.x >= 25f && handleTrans.eulerAngles.x <= 70f)
		{
			conditionAngle = handleTrans.eulerAngles.x;
			JointMotor motor2 = boardHingeJoint.motor;
			motor2.force = boardForce;
			motor2.targetVelocity = boardVelocity;
			motor2.freeSpin = false;
			boardHingeJoint.motor = motor2;
			boardHingeJoint.useMotor = true;
		}
		else if (handleTrans.eulerAngles.x >= 0f && handleTrans.eulerAngles.x <= 0.1f)
		{
			conditionAngle = handleTrans.eulerAngles.x;
			JointMotor motor3 = boardHingeJoint.motor;
			motor3.force = staticSwingForce;
			motor3.targetVelocity = staticSwingVelocity;
			motor3.freeSpin = false;
			boardHingeJoint.motor = motor3;
			boardHingeJoint.useMotor = true;
		}
	}
}
