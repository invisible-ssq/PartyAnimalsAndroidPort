using System.Collections.Generic;
using UnityEngine;

namespace Suyi;

public class WindGenerator : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float WindForceOnPlayer = 1000f;

	public float WindForceOnShield = 200f;

	public BlowableTunnel MyWindTunnel;

	public LayerMask BlowableLayers;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		List<Transform> enteredBlowableObjects = MyWindTunnel.EnteredBlowableObjects;
		for (int i = 0; i < enteredBlowableObjects.Count; i++)
		{
			Transform transform = enteredBlowableObjects[i];
			if (transform.name.ToLower().Contains("green") && !transform.name.ToLower().Contains("leg"))
			{
				Vector3 origin = Vector3.ProjectOnPlane(transform.position, base.transform.right) + Vector3.Dot(base.transform.position, base.transform.right) * base.transform.right;
				Physics.Raycast(origin, base.transform.right, out var hitInfo, 50f, BlowableLayers);
				if (hitInfo.transform == transform)
				{
					transform.GetComponent<Rigidbody>().AddForce(WindForceOnPlayer * base.transform.right);
				}
			}
			if (transform.name.ToLower().Contains("fan") && !transform.GetComponentInParent<PropGrabMonitor>().IsGrabbedBySomeone())
			{
				transform.GetComponentInParent<Rigidbody>().AddForce(WindForceOnShield * base.transform.right);
			}
		}
	}
}
