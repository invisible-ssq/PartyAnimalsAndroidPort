using UnityEngine;

public class SlipperyBall : MonoBehaviour
{
	public PhysicMaterial TPM;

	public float MinFriction;

	private void Start()
	{
		TPM = GetComponent<Collider>().sharedMaterial;
	}

	private void OnCollisionStay(Collision collision)
	{
		if (collision != null && collision.gameObject.name.StartsWith("Wet"))
		{
			TPM.dynamicFriction = MinFriction;
			TPM.staticFriction = MinFriction;
		}
	}

	private void Update()
	{
		if (TPM.dynamicFriction < 0.6f)
		{
			TPM.dynamicFriction += 0.002f;
		}
		if (TPM.staticFriction < 0.6f)
		{
			TPM.staticFriction += 0.002f;
		}
	}
}
