using System.Collections;
using UnityEngine;

public class TheCountDownBlocker : MonoBehaviour
{
	private void Start()
	{
		StartCoroutine(EnableBlockerBox());
	}

	private void Update()
	{
	}

	private IEnumerator EnableBlockerBox()
	{
		yield return new WaitForSeconds(10f);
		if (GetComponent<BoxCollider>() != null)
		{
			GetComponent<BoxCollider>().enabled = true;
		}
		if (GetComponent<MeshCollider>() != null)
		{
			GetComponent<MeshCollider>().enabled = true;
		}
	}
}
