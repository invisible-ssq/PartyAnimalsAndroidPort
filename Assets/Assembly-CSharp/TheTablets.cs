using UnityEngine;

public class TheTablets : PropGrabMonitor
{
	public Vector3 OrgPos;

	public Vector3 TeleportTo;

	public float AntiForce;

	private void Start()
	{
		OrgPos = base.transform.position;
	}

	public void TeleportToStage()
	{
		base.transform.position = TeleportTo;
	}

	public void TeleportBack()
	{
		UngrabThisObject();
		base.transform.position = OrgPos;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Green"))
		{
			other.GetComponent<Rigidbody>().AddForce(new Vector3(0f, 0.5f, 0.4f) * AntiForce * -1f, ForceMode.Impulse);
		}
	}

	public void UngrabThisObject()
	{
	}
}
