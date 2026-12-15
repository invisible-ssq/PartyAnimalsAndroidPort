using UnityEngine;

public class SpeedLimit : MonoBehaviour
{
	public Rigidbody rb;

	public float Speed = 5f;

	public float OrgDrag = 0.5f;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (rb.velocity.magnitude > Speed)
		{
			rb.velocity *= 0f;
		}
		else
		{
			rb.drag = OrgDrag;
		}
	}
}
