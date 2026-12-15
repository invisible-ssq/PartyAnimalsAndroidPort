using UnityEngine;

public class MovingGrabSpot : MonoBehaviour
{
	public float StartPosition;

	public float EndPosition;

	private int MovingDirection;

	private float MovingSpeed;

	private Rigidbody RB;

	private void Start()
	{
		MovingSpeed = Random.Range(0.2f, 2f);
		RB = GetComponent<Rigidbody>();
		MovingDirection = -1;
	}

	private void Update()
	{
		RB.velocity = new Vector3(MovingSpeed * (float)MovingDirection, 0f, 0f);
		if (base.transform.position.x > StartPosition)
		{
			MovingDirection = -1;
		}
		else if (base.transform.position.x < EndPosition)
		{
			MovingDirection = 1;
		}
	}
}
