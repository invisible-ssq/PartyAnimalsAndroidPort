using UnityEngine;

public class ElectroCube : MonoBehaviour
{
	public bool CubeIsPositiveCharge;

	public float BoxElectrifiedCD = 0f;

	public float ImpulseScale;

	public float AttractionForce = 0f;

	public GenerateElectricity GE;

	private void Start()
	{
		AttractionForce = 100f;
	}

	private void Update()
	{
		if (BoxElectrifiedCD > 3f)
		{
			BoxElectrifiedCD -= Time.deltaTime;
			GE.canGenerateElectricity = true;
			AttractionForce = 100f;
			ImpulseScale = 0f;
		}
		else if (BoxElectrifiedCD > 0f && BoxElectrifiedCD <= 3f)
		{
			BoxElectrifiedCD -= Time.deltaTime;
			GE.canGenerateElectricity = false;
			AttractionForce = -20f;
			ImpulseScale = 100f;
		}
		else if (BoxElectrifiedCD <= 0f)
		{
			AttractionForce = 100f;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.GetComponent<ElectroCube>() != null)
		{
			if (other.GetComponent<ElectroCube>().CubeIsPositiveCharge == CubeIsPositiveCharge)
			{
				other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(other.transform.position - base.transform.position) * (1f / Vector3.Magnitude(other.transform.position - base.transform.position)) * ImpulseScale, ForceMode.Impulse);
			}
			else
			{
				other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(other.transform.position - base.transform.position) * (1f / Vector3.Magnitude(other.transform.position - base.transform.position)) * AttractionForce * -0.2f, ForceMode.Impulse);
			}
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (collision != null && collision.gameObject.GetComponent<ElectroCube>() != null && BoxElectrifiedCD <= 0f && !GE.canGenerateElectricity)
		{
			if (CubeIsPositiveCharge)
			{
				BoxElectrifiedCD = 6f;
			}
			else
			{
				BoxElectrifiedCD = collision.gameObject.GetComponent<ElectroCube>().BoxElectrifiedCD;
			}
		}
	}
}
