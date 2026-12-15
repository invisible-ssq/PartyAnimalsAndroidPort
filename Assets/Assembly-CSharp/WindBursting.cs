using System;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class WindBursting : MonoBehaviour
{
	public float burstIntensity;

	private Dictionary<Rigidbody, MainController> rbToCharDic = new Dictionary<Rigidbody, MainController>();

	private Dictionary<Rigidbody, Bounds> rbToBoundsDic = new Dictionary<Rigidbody, Bounds>();

	public HashSet<Rigidbody> blockedRbs = new HashSet<Rigidbody>();

	private void Start()
	{
		burstIntensity = 0f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other != null) || !other.name.StartsWith("Green"))
		{
			return;
		}
		Rigidbody attachedRigidbody = other.attachedRigidbody;
		if (!rbToCharDic.ContainsKey(attachedRigidbody))
		{
			MainController component = other.transform.parent.GetComponent<MainController>();
			if (component != null)
			{
				rbToCharDic.Add(attachedRigidbody, component);
			}
			Collider component2 = other.GetComponent<Collider>();
			if (component2 != null)
			{
				rbToBoundsDic.Add(attachedRigidbody, component2.bounds);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (burstIntensity > 0f && other.name.StartsWith("Green"))
		{
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (!blockedRbs.Contains(attachedRigidbody) && rbToCharDic.ContainsKey(attachedRigidbody) && rbToCharDic[attachedRigidbody].GetIsInvincibleAfterResetPosition())
			{
				attachedRigidbody.AddForce(NoisedForceDirection(attachedRigidbody.transform.position) * burstIntensity * CastArea(rbToBoundsDic[attachedRigidbody]), ForceMode.Force);
			}
		}
	}

	private float CastArea(Bounds bounds)
	{
		float num = Mathf.Abs((bounds.max.x - bounds.min.x) * (bounds.max.y - bounds.min.y) * Mathf.Cos(base.transform.eulerAngles.x * ((float)Math.PI / 180f)) * Mathf.Cos(base.transform.eulerAngles.y * ((float)Math.PI / 180f)));
		return num * 5000000f;
	}

	private Vector3 NoisedForceDirection(Vector3 pos)
	{
		float num = Mathf.PerlinNoise(pos.x, pos.y);
		return Vector3.forward + new Vector3(-5f + 10f * num, -5f + 10f * num, 0f);
	}
}
