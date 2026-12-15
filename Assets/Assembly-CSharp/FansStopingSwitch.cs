using UnityEngine;

public class FansStopingSwitch : MonoBehaviour
{
	public HingeJoint fansHingeJoint;

	public Transform handleTrans;

	public HingeJoint handleHingeJoint;

	public float fansForce = 1000f;

	public float fansVelocity = 5f;

	public float conditionAngle = 0f;

	private void Start()
	{
		handleTrans = GetComponent<Transform>();
		handleHingeJoint = GetComponent<HingeJoint>();
	}

	private void Update()
	{
		if (handleTrans.eulerAngles.x >= 305f && handleTrans.eulerAngles.x <= 310f)
		{
			Debug.Log("SHUTDOWN!!!!!!!!!");
			conditionAngle = handleTrans.eulerAngles.x;
			JointMotor motor = fansHingeJoint.motor;
			motor.force = fansForce;
			motor.targetVelocity = fansVelocity;
			motor.freeSpin = false;
			fansHingeJoint.motor = motor;
			fansHingeJoint.useMotor = true;
			JointSpring spring = handleHingeJoint.spring;
			spring.spring = 0f;
			spring.damper = 0f;
			spring.targetPosition = 20f;
			handleHingeJoint.spring = spring;
			handleHingeJoint.useSpring = true;
			Debug.Log("Spring is " + fansHingeJoint.spring.spring);
		}
	}
}
