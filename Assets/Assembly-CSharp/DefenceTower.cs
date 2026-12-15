using System.Collections;
using Character;
using UnityEngine;

public class DefenceTower : MonoBehaviour
{
	public GameObject Target;

	public GameObject Cannon;

	public GameObject Ammo;

	public GameObject EnergyCore;

	public GameObject LaserBeam;

	public GameObject EnergyPulse;

	public GameObject EnergyPulseForce;

	private float FireCountDown;

	private void OnTriggerStay(Collider other)
	{
		if (EnergyCore.GetComponent<EnergyCore>().IsPowered)
		{
			if (other != null && other.name.StartsWith("GreenChest"))
			{
				if (Target == null && other.transform.parent.GetComponent<MainController>().dizzyForDisplay > 3)
				{
					Target = other.gameObject;
					LaserBeam.SetActive(value: true);
					FireCountDown = 2f;
				}
				else if (other.transform.parent.GetComponent<MainController>().dizzyForDisplay <= 3)
				{
					Target = null;
					LaserBeam.SetActive(value: false);
				}
			}
		}
		else
		{
			Target = null;
			LaserBeam.SetActive(value: false);
		}
	}

	private void Start()
	{
		FireCountDown = 2f;
		LaserBeam.SetActive(value: false);
		EnergyPulse.SetActive(value: false);
		EnergyPulseForce.SetActive(value: false);
	}

	private void Update()
	{
		if (Target != null)
		{
			Cannon.transform.LookAt(Target.transform, new Vector3(0f, 1f, 0f));
			if (FireCountDown <= 0f)
			{
				FireAtTarget();
				StartCoroutine(Pulse());
				FireCountDown = 2f;
			}
			else
			{
				FireCountDown -= 0.02f;
			}
		}
	}

	private void FireAtTarget()
	{
	}

	private IEnumerator Pulse()
	{
		EnergyPulse.transform.rotation = LaserBeam.transform.rotation;
		EnergyPulseForce.transform.rotation = LaserBeam.transform.rotation;
		LaserBeam.SetActive(value: false);
		yield return new WaitForSeconds(0.2f);
		EnergyPulse.SetActive(value: true);
		EnergyPulseForce.SetActive(value: true);
		yield return new WaitForSeconds(0.5f);
		EnergyPulse.SetActive(value: false);
		EnergyPulseForce.SetActive(value: false);
		Target = null;
	}
}
