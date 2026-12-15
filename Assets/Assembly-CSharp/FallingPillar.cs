using UnityEngine;

public class FallingPillar : MonoBehaviour
{
	public float FallingSpeed;

	public float RisingSpeed;

	public float MovingDistance = 1f;

	private Vector3 OrgPos;

	private float MoveY;

	private bool isFalling = true;

	public bool isActive = true;

	public float FallingProbability;

	private void Start()
	{
		OrgPos = base.transform.position;
		MoveY = 0f;
		MovingDistance = 0f;
		FallingProbability = 10f;
	}

	private void FixedUpdate()
	{
		if (FallingProbability <= 5f)
		{
			MovingDistance = 15f;
		}
		else
		{
			MovingDistance = 0f;
		}
		Falling();
	}

	private void Falling()
	{
		if ((double)MoveY >= -0.05 && isFalling && isActive)
		{
			MoveY -= Time.fixedDeltaTime * 0.07f;
			base.gameObject.GetComponent<Rigidbody>().MovePosition(OrgPos + new Vector3(0f, MoveY * MovingDistance, 0f));
		}
		else if ((double)MoveY < -0.05 && MoveY >= -1f && isFalling && isActive)
		{
			MoveY -= Time.fixedDeltaTime * FallingSpeed;
			base.gameObject.GetComponent<Rigidbody>().MovePosition(OrgPos + new Vector3(0f, MoveY * MovingDistance, 0f));
		}
		else if (MoveY < -1f && isFalling)
		{
			isFalling = false;
		}
		else if (MoveY <= 0f && !isFalling)
		{
			MoveY += Time.fixedDeltaTime * RisingSpeed;
			base.gameObject.GetComponent<Rigidbody>().MovePosition(OrgPos + new Vector3(0f, MoveY * MovingDistance, 0f));
		}
		else if (MoveY > 0f && !isFalling)
		{
			isFalling = true;
			FallingProbability = Random.Range(0, 10);
		}
		else if (!isActive)
		{
			isFalling = false;
		}
	}
}
