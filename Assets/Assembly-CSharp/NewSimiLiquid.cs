using Character;
using UnityEngine;

public class NewSimiLiquid : MonoBehaviour
{
	public float DragCoef = 0.02f;

	public float LiquidDensity = 2000f;

	public float FloatingTweak;

	public float ObjVelocity;

	public float SwimSpeed;

	public float DrownDepth;

	public Collider ObjCol;

	public Rigidbody rb;

	public Vector3 OriginFlowSpeed;

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & (other.GetComponent<Rigidbody>() != null))
		{
			rb = other.GetComponent<Rigidbody>();
			ObjCol = other.GetComponent<Collider>();
			float size = getSize(ObjCol.bounds.size);
			if (rb.velocity.magnitude > 3f)
			{
				rb.velocity *= 0.9f;
				ObjVelocity = 3f;
			}
			else
			{
				ObjVelocity = rb.velocity.magnitude;
			}
			rb.AddForce(Vector3.Normalize(rb.velocity) * (0f - DragCoef) * LiquidDensity * size * Mathf.Pow(ObjVelocity, 2f), ForceMode.Acceleration);
			rb.AddForce(Vector3.up * (base.transform.position.y - other.transform.position.y + (ObjCol.bounds.size.y - ObjCol.bounds.center.y)) * FloatingTweak, ForceMode.Acceleration);
		}
		if ((other != null) & other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().AddForce(new Vector3(other.GetComponentInParent<MainController>().inputData.moveX, 0f, other.GetComponentInParent<MainController>().inputData.moveY) * SwimSpeed, ForceMode.Force);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private float getSize(Vector3 bounds)
	{
		return bounds[0] * bounds[1] * bounds[2];
	}
}
