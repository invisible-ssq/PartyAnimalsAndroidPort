using UnityEngine;

public class DestroyOnEnter : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (!other.gameObject.name.StartsWith("Green"))
		{
			if (other.gameObject.name.StartsWith("Energy"))
			{
				other.gameObject.GetComponent<UnstableCore>().FlagTurnedIn();
			}
			else
			{
				Object.Destroy(other.gameObject);
			}
		}
	}
}
