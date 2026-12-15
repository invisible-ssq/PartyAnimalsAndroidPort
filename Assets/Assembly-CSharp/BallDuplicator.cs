using UnityEngine;

public class BallDuplicator : MonoBehaviour
{
	public GameObject WeightBalls;

	private Transform SpawnTransform;

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Score"))
		{
			Object.Instantiate(WeightBalls, other.transform.position + new Vector3(0f, 1f, 0f), Quaternion.identity);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
