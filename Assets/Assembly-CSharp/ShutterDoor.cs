using System.Collections;
using UnityEngine;

public class ShutterDoor : MonoBehaviour
{
	private void Start()
	{
		base.transform.parent.GetComponent<Animator>().Play("Take 001");
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			StartCoroutine(Shut());
		}
	}

	private IEnumerator Shut()
	{
		base.transform.parent.GetComponent<Animator>().Play("Take 001 0");
		yield return new WaitForSeconds(3f);
		base.transform.parent.GetComponent<Animator>().Play("Take 001");
	}
}
