using Character;
using UnityEngine;

public class TeamTagRing : MonoBehaviour
{
	public MainController Player;

	public float followSpeed = 2f;

	public float DeltaDegree = 10f;

	private void FixedUpdate()
	{
		if (Player != null)
		{
			Vector3 position = Player.gameObject.transform.Find("GreenHead").transform.position;
			Vector3 position2 = base.transform.position;
			Vector3 currentVelocity = Vector3.zero;
			Vector3 position3 = Vector3.SmoothDamp(position2, position, ref currentVelocity, followSpeed);
			base.transform.position = position3;
			Quaternion rotation = Player.gameObject.transform.Find("GreenHead").transform.rotation;
			Quaternion rotation2 = base.transform.rotation;
			Quaternion.Angle(rotation2, rotation);
			Quaternion rotation3 = Quaternion.RotateTowards(rotation2, rotation, Mathf.Pow(Quaternion.Angle(rotation2, rotation), 2f) / DeltaDegree);
			base.transform.rotation = rotation3;
		}
	}
}
