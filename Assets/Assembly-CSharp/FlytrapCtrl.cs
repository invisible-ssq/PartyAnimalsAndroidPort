using UnityEngine;

public class FlytrapCtrl : MonoBehaviour
{
	public int verticalForce = 100;

	public int pushForce = -150;

	private Vector3 playerLoc;

	public float countDown = 10f;

	public bool isEmpty = true;

	public Vector3 vDirect = new Vector3(0f, 10f, 0f);

	public Rigidbody rb;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (isEmpty && other != null && (other.name.StartsWith("GreenHead") | other.name.StartsWith("Lball")))
		{
			rb = other.GetComponent<Rigidbody>();
			isEmpty = false;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (rb != null && other.GetComponent<Rigidbody>() == rb)
		{
			playerLoc = base.transform.position - other.transform.position;
			Vector3 vector = Vector3.Normalize(playerLoc);
			countDown -= Time.deltaTime;
			other.GetComponent<Rigidbody>().AddForce(vector * verticalForce * 10f);
			if (countDown <= 0f)
			{
				vector.y *= -1f;
				other.GetComponent<Rigidbody>().AddForce(vector * pushForce * 10f);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.GetComponent<Rigidbody>() == rb)
		{
			countDown = 10f;
			isEmpty = true;
			rb = null;
		}
	}
}
