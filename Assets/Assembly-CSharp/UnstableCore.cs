using System.Collections;
using UnityEngine;

public class UnstableCore : MonoBehaviour
{
	public float ForceTweak = 0f;

	public float OverLoadTimer = 30f;

	public bool isCountDownStart = false;

	public GameObject CoreDigitalize;

	public bool isQuitingGame = false;

	public Vector3 origPos;

	public Quaternion origRot;

	private void Start()
	{
		ParticleSystem.MainModule main = CoreDigitalize.GetComponent<ParticleSystem>().main;
		main.startSpeed = 2f;
		origPos = base.transform.position;
		origRot = base.transform.rotation;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			Rigidbody component = other.GetComponent<Rigidbody>();
			if (component != null)
			{
				Vector3 force = Vector3.Normalize(other.transform.position - base.transform.position) * ForceTweak / Mathf.Pow(Vector3.Magnitude(other.transform.position - base.transform.position), 2f);
				PhysicsHelperUtil.AddForce(component, force, ForceMode.Impulse);
			}
		}
	}

	private IEnumerator StartCountDown()
	{
		yield return new WaitForSeconds(OverLoadTimer);
		ForceTweak = 200f;
		ParticleSystem.MainModule mainModule = CoreDigitalize.GetComponent<ParticleSystem>().main;
		mainModule.startSpeed = 50f;
		if (BoltNetwork.isRunning)
		{
			BoltNetwork.Destroy(base.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject, 0.5f);
		}
		Debug.Log("BOOM!!");
	}

	private void OnApplicationQuit()
	{
		isQuitingGame = true;
	}

	public void FlagTurnedIn()
	{
		if (!isQuitingGame)
		{
			Object.Instantiate(CoreDigitalize, base.transform.position, Quaternion.identity);
			GetComponent<Rigidbody>().velocity = Vector3.zero;
			GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
			base.transform.position = origPos;
			base.transform.rotation = origRot;
		}
	}
}
