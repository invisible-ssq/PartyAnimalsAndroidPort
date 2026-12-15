using UnityEngine;

public class ScoreBoardRotation : MonoBehaviour
{
	private void FixedUpdate()
	{
		base.transform.Rotate(Vector3.up, 0.005f);
	}
}
