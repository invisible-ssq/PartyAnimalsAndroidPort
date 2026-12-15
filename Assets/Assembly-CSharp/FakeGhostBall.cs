using System.Collections.Generic;
using Character;
using UnityEngine;

public class FakeGhostBall : PropGrabMonitor
{
	private MainController mc;

	public bool isGrabbed;

	public bool oneGrabbed;

	private float x;

	private HashSet<MainController> m_Grabbing = new HashSet<MainController>();

	protected override void OnCharacterGrabBothHand(MainController mainController)
	{
		isGrabbed = true;
		if (m_GrabbingChars.Count == 1)
		{
			oneGrabbed = true;
		}
	}

	protected override void OnCharacterUngrab(MainController mainController)
	{
		isGrabbed = false;
	}

	private void FixedUpdate()
	{
		if (isGrabbed)
		{
			if (base.name.StartsWith("FakeGhost1"))
			{
				GetComponent<Transform>().position = new Vector3(-15.4f, 1f, 10.4f);
			}
			if (base.name.StartsWith("FakeGhost2"))
			{
				GetComponent<Transform>().position = new Vector3(-13.1f, 1f, 10.4f);
			}
		}
	}
}
