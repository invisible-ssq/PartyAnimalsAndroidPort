using System;
using UnityEngine;

namespace Impact.Utility;

public class DestroyMessenger : MonoBehaviour
{
	private bool suppressDestroyEvent;

	public event Action OnDestroyed;

	private void OnApplicationQuit()
	{
		suppressDestroyEvent = true;
	}

	private void OnDestroy()
	{
		if (!suppressDestroyEvent && this.OnDestroyed != null)
		{
			this.OnDestroyed();
		}
	}
}
