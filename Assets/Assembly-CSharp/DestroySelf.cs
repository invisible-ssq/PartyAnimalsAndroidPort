using UnityEngine;

public class DestroySelf : MonoBehaviour
{
	private void Start()
	{
		Object.Destroy(base.gameObject, 3f);
	}
}
