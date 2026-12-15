using System.Collections.Generic;
using Character;
using UnityEngine;

public class GhostBall : PropGrabMonitor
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
			GetComponentInChildren<Light>().intensity += 0.03f;
			GetComponent<Transform>().localScale = new Vector3(x, x, x);
			x -= 0.01f;
			if (GetComponentInChildren<Light>().intensity > 5.1f)
			{
				GetComponentInChildren<Light>().intensity = 0f;
				GetComponent<Transform>().position = new Vector3(11f, 0.5f, 11f);
				SingletonMonoBehaviour<MoveDirtyBall>.singleton.AmazingTransform();
				SingletonMonoBehaviour<MoveDirtyBallB>.singleton.AmazingTransform();
			}
			if (x < 0.3f)
			{
				GetComponent<Transform>().localScale = new Vector3(x, x, x);
				x = 0.3f;
			}
		}
		if (isGrabbed && !oneGrabbed)
		{
			GetComponentInChildren<Light>().intensity = 5f;
			GetComponent<Transform>().position = new Vector3(11f, 0.5f, 11f);
			GetComponent<Transform>().localScale = new Vector3(x, x, x);
			x = 1f;
		}
		if (!isGrabbed)
		{
			if ((double)GetComponentInChildren<Light>().intensity > 0.5)
			{
				GetComponentInChildren<Light>().intensity -= 0.05f;
			}
			if (x < 1f)
			{
				GetComponent<Transform>().localScale = new Vector3(x, x, x);
				x += 0.03f;
			}
		}
	}
}
