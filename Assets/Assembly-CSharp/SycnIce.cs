using UnityEngine;

public class SycnIce : NetworkBehaviour
{
	[SyncField]
	public bool isCracking;

	private bool isLastFrameCracking;

	private void Update()
	{
		if (isCracking != isLastFrameCracking && isCracking)
		{
			base.transform.rotation = Quaternion.Euler(Random.Range(-10, 10), 0f, Random.Range(-10, 10));
			Invoke("DisableIce", 3f);
		}
		isLastFrameCracking = isCracking;
	}

	public void DisableIce()
	{
		base.gameObject.SetActive(value: false);
	}
}
