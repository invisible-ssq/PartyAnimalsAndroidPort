using System.Collections.Generic;
using UnityEngine;

public class ClockDown : MonoBehaviour
{
	public float bloodline;

	public List<Rigidbody> Castle;

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("CannonBallO") && base.name.StartsWith("TurnInPointB"))
		{
			bloodline -= 1f;
			if (bloodline < 4f)
			{
				Castle[0].GetComponent<Rigidbody>().isKinematic = false;
			}
		}
		if (other.name.StartsWith("CannonBallB") && base.name.StartsWith("TurnInPointO"))
		{
			bloodline -= 1f;
			if (bloodline < 4f)
			{
				Castle[1].GetComponent<Rigidbody>().isKinematic = false;
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
