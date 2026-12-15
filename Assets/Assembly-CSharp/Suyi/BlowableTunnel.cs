using System.Collections.Generic;
using UnityEngine;

namespace Suyi;

public class BlowableTunnel : MonoBehaviour
{
	public LayerMask BlowableObjectLayers;

	[HideInInspector]
	public List<Transform> EnteredBlowableObjects;

	private void OnTriggerEnter(Collider other)
	{
		if (((1 << other.gameObject.layer) & (int)BlowableObjectLayers) != 0)
		{
			EnteredBlowableObjects.Add(other.transform);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((1 << other.gameObject.layer) & (int)BlowableObjectLayers) != 0)
		{
			EnteredBlowableObjects.Remove(other.transform);
		}
	}
}
