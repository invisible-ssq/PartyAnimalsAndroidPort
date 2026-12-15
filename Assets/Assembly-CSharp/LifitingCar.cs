using Character;
using UnityEngine;

public class LifitingCar : MonoBehaviour
{
	public GameObject Lifter;

	private Vector3 OrgPos;

	private bool IsRising;

	public AnimationCurve Curve;

	private float RisingTimer;

	private MainController MC;

	private void Start()
	{
		OrgPos = Lifter.transform.position;
		RisingTimer = 0f;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.gameObject.name.StartsWith("GreenHip"))
		{
			MC = other.transform.parent.gameObject.GetComponent<MainController>();
			if (MC.inputData.grab && RisingTimer <= 0f && !IsRising)
			{
				IsRising = true;
			}
		}
	}

	private void FixedUpdate()
	{
		if (IsRising && RisingTimer < 1f)
		{
			RisingTimer += 0.001f;
			Lifter.GetComponent<Rigidbody>().MovePosition(OrgPos + Lifter.transform.up * Curve.Evaluate(RisingTimer));
		}
		else if (RisingTimer >= 1f)
		{
			IsRising = false;
			RisingTimer = 0f;
		}
	}
}
