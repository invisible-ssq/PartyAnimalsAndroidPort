using Character;
using UnityEngine;

public class CharaTeleporter : MonoBehaviour
{
	public GameObject TargetPosObj;

	public Vector3 TargetPos;

	private void Start()
	{
		TargetPos = TargetPosObj.transform.position;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			other.GetComponentInParent<MainController>().ResetPosition(TargetPos + new Vector3(Random.Range(-3, 3), 0f, Random.Range(-3, 3)));
		}
	}
}
