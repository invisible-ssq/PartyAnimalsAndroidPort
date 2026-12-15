using UnityEngine;

namespace Suyi.Prototype;

public class DisableCollisionObjectByName : MonoBehaviour
{
	public Collider[] DisableObjects;

	private void Start()
	{
		Collider component = GetComponent<Collider>();
		Collider[] disableObjects = DisableObjects;
		foreach (Collider collider in disableObjects)
		{
			Physics.IgnoreCollision(collider, component);
		}
	}
}
