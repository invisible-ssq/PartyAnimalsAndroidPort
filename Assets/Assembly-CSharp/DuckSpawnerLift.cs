using System.Collections;
using UnityEngine;

public class DuckSpawnerLift : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Energy"))
		{
			StartCoroutine(Lifing());
		}
	}

	private IEnumerator Lifing()
	{
		base.transform.parent.GetComponent<Animator>().Play("Take 001 0");
		yield return new WaitForSeconds(7f);
		base.transform.parent.GetComponent<Animator>().Play("Take 001");
	}

	public void DropDown()
	{
		base.transform.parent.GetComponent<Animator>().Play("Take 001 0");
	}
}
