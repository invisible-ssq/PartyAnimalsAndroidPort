using UnityEngine;

public class PTSelfDestroy : MonoBehaviour
{
	private void Start()
	{
		Object.Destroy(base.gameObject, 10f);
	}
}
