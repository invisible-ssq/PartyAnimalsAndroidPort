using UnityEngine;

public class BombEnhancer : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<WeaponBomb>() != null)
		{
			other.transform.localScale = new Vector3(3f, 3f, 3f);
		}
	}
}
