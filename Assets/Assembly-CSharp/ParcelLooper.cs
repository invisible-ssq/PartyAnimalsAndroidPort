using UnityEngine;

public class ParcelLooper : MonoBehaviour
{
	public GameObject startPoint;

	private void OnTriggerEnter(Collider other)
	{
		ShoppingBag component = other.GetComponent<ShoppingBag>();
		if (component != null && other.name.StartsWith("Props"))
		{
			component.respawnPosition = startPoint.transform.position;
			component.respawnRotation = Quaternion.Euler(0f, Random.Range(0, 180), 90f);
		}
	}
}
