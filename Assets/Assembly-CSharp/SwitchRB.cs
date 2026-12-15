using Character;
using UnityEngine;

public class SwitchRB : PropGrabMonitor
{
	private MainController mc;

	public bool isGrabbed;

	public bool oneGrabbed;

	public bool teamRed;

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		isGrabbed = true;
		if (m_GrabbingChars.Count == 1)
		{
			oneGrabbed = true;
		}
		if (mc.teamIndex == 1)
		{
			teamRed = true;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		isGrabbed = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("Green") && isGrabbed)
		{
			mc = other.GetComponentInParent<MainController>();
			if (mc.teamIndex == 1)
			{
				GameObject.Find("HarvesterL").GetComponent<TurnInRed>().enabled = true;
			}
			if (mc.teamIndex == 2)
			{
				GameObject.Find("HarvesterL").GetComponent<TurnInBlue>().enabled = true;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("Green") && isGrabbed)
		{
			mc = other.GetComponentInParent<MainController>();
			if (mc.teamIndex == 1)
			{
				GameObject.Find("HarvesterL").GetComponent<TurnInRed>().enabled = false;
			}
			if (mc.teamIndex == 2)
			{
				GameObject.Find("HarvesterL").GetComponent<TurnInBlue>().enabled = false;
			}
		}
	}
}
