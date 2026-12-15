using Character;
using UnityEngine;

public class ClearStamina : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.Contains("Green"))
		{
			Transform parent = other.transform.parent;
			MainController component = parent.GetComponent<MainController>();
			if (component != null)
			{
				component.SetPower(0f);
			}
		}
	}
}
