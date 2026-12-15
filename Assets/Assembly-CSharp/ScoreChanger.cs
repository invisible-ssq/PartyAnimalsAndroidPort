using UnityEngine;

public class ScoreChanger : MonoBehaviour
{
	public int TargetScore;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Score"))
		{
			other.GetComponent<ShoppingBag>().point = TargetScore;
		}
		if (other != null && other.name.StartsWith("TaserBall") && other.GetComponent<ShoppingBag>() != null)
		{
			other.GetComponent<ShoppingBag>().point = TargetScore;
		}
	}
}
