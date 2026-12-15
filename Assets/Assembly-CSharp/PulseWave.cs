using UnityEngine;

public class PulseWave : NetworkBehaviour
{
	public float ImpulseScale;

	public float ImpulseLimit;

	public float PulseCharging;

	public float HighSpeedCharge;

	public float ElectricLasting = 0f;

	public float LastingTweak = 1f;

	public GameObject LightningSphere;

	[SyncField]
	public bool isCharging;

	public Treasure treasure;

	public ElectricStates ESW;

	private void Start()
	{
		PulseCharging = 0f;
		ESW = GetComponent<ElectricStates>();
		if (GetComponent<ShoppingBag>() != null)
		{
			treasure = GetComponent<Treasure>();
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision == null)
		{
			return;
		}
		if (collision.impulse.magnitude > ImpulseLimit)
		{
			ElectricLasting = 1f * LastingTweak;
			if (GetComponent<GenerateElectricity>() != null)
			{
				GetComponent<GenerateElectricity>().canGenerateElectricity = true;
			}
		}
		if (collision.transform.name.StartsWith("Green") && collision.impulse.magnitude > ImpulseLimit * 0.6f)
		{
			ElectricLasting = 1f * LastingTweak;
			if (GetComponent<GenerateElectricity>() != null)
			{
				GetComponent<GenerateElectricity>().canGenerateElectricity = true;
			}
		}
	}

	private void Update()
	{
		LightningSphere.GetComponent<MeshRenderer>().enabled = isCharging;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		if (!(GetComponent<Rigidbody>() != null) || !(GetComponent<Rigidbody>().velocity.magnitude > HighSpeedCharge) || ElectricLasting <= 0f)
		{
		}
		if (ESW.IsElectrified && ElectricLasting <= 0f)
		{
			ElectricLasting = 1f * LastingTweak;
			if (GetComponent<GenerateElectricity>() != null)
			{
				GetComponent<GenerateElectricity>().canGenerateElectricity = true;
			}
		}
		if (ElectricLasting > 0f)
		{
			isCharging = true;
			ElectricLasting -= Time.deltaTime;
			if (PulseCharging < 1f)
			{
				PulseCharging += Time.deltaTime;
			}
			if (PulseCharging >= 0.8f && GetComponent<GenerateElectricity>() != null)
			{
				GetComponent<GenerateElectricity>().canGenerateElectricity = false;
			}
		}
		else if (ElectricLasting <= 0f && PulseCharging > 0f)
		{
			PulseCharging = 0f;
			isCharging = false;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenChest") && PulseCharging >= 0.8f)
		{
			if (treasure != null)
			{
				treasure.UngrabAll();
			}
			other.GetComponent<Rigidbody>().AddForce(Vector3.Normalize(other.transform.position - base.transform.position) * ImpulseScale, ForceMode.Impulse);
			GetComponent<Rigidbody>().AddForce(Vector3.Normalize(other.transform.position - base.transform.position) * ImpulseScale * -0.3f, ForceMode.Impulse);
		}
	}
}
