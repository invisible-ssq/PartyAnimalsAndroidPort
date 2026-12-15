using UnityEngine;

public class BeerCollector : MonoBehaviour
{
	public float FillDuration;

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Mug"))
		{
			FillDuration += 0.01f;
			if (FillDuration >= 3f)
			{
				other.GetComponent<FillMugWithBeer>().BeerVaporized = 5f;
				FillDuration = 0f;
			}
		}
	}
}
