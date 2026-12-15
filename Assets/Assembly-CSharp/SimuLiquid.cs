using Character;
using UnityEngine;

public class SimuLiquid : MonoBehaviour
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

	public Vector3 waterFlowVector = new Vector3(0.5f, 0f, 0f);

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & (other.GetComponent<Rigidbody>() != null))
		{
			rb = other.attachedRigidbody;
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
		if ((other != null) & other.name.StartsWith("GreenChest"))
		{
			MainController componentInParent = other.GetComponentInParent<MainController>();
			if (componentInParent.isConscious)
			{
				float moveX = componentInParent.inputData.moveX;
				float moveY = componentInParent.inputData.moveY;
				rb.AddForce(new Vector3(moveX, (moveX + moveY) * 0.8f, moveY) * SwimSpeed, ForceMode.Force);
			}
			rb.AddForce(waterFlowVector, ForceMode.Impulse);
		}
		if (((other != null) & other.name.StartsWith("GreenHead")) && base.transform.position.y - other.transform.position.y > DrownDepth)
		{
			other.GetComponentInParent<MainController>().InstantKillByHarvester();
		}
	}

	private float getSize(Vector3 bounds)
	{
		return bounds[0] * bounds[1] * bounds[2];
	}
}
