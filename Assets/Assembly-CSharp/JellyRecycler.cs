using UnityEngine;

public class JellyRecycler : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.name.Contains("Jelly"))
		{
			ShoppingBag component = other.transform.parent.GetComponent<ShoppingBag>();
			if (component != null)
			{
				component.offPlayAreaCounter++;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.Contains("Jelly"))
		{
			ShoppingBag component = other.transform.parent.GetComponent<ShoppingBag>();
			if (component != null)
			{
				component.offPlayAreaCounter--;
			}
		}
	}
}
