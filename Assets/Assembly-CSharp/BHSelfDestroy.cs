using UnityEngine;

public class BHSelfDestroy : MonoBehaviour
{
	public float DestroyCD = 60f;

	private void Start()
	{
	}

	private void Update()
	{
		DestroyCD -= Time.deltaTime;
		if (DestroyCD <= 0f)
		{
			Terminate();
		}
	}

	public void Terminate()
	{
		Object.Destroy(base.gameObject, 0f);
	}
}
