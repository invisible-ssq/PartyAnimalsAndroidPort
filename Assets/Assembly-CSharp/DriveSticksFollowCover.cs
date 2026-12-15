using UnityEngine;

public class DriveSticksFollowCover : MonoBehaviour
{
	public GameObject cover;

	public GameObject hingePoint;

	public GameObject linkUp;

	public GameObject linkDown;

	private void FixedUpdate()
	{
		linkUp.transform.position = hingePoint.transform.position;
		linkUp.transform.up = (hingePoint.transform.position - linkDown.transform.position).normalized;
		linkDown.transform.up = linkUp.transform.up;
	}
}
