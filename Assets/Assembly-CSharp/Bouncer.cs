using System.Collections;
using UnityEngine;

public class Bouncer : MonoBehaviour
{
	public GameObject BouncingBed;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null)
		{
			BouncingBed.GetComponent<SpringJoint>().spring = 30000f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		StartCoroutine(SetSpringToDefault());
	}

	private IEnumerator SetSpringToDefault()
	{
		yield return new WaitForSeconds(0.3f);
		BouncingBed.GetComponent<SpringJoint>().spring = 8000f;
	}
}
