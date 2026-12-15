using System;
using UnityEngine;

namespace GreenEffect;

[DefaultExecutionOrder(500)]
public class UpdateManager : MonoBehaviour
{
	private static UpdateManager m_Instance;

	private static UpdateManager instance
	{
		get
		{
			if (m_Instance == null && Application.isPlaying)
			{
				GameObject gameObject = new GameObject("UpdateManager");
				gameObject.hideFlags = HideFlags.DontSave;
				m_Instance = gameObject.AddComponent<UpdateManager>();
			}
			return m_Instance;
		}
	}

	private event Action onUpdate = delegate
	{
	};

	private event Action onLateUpdate = delegate
	{
	};

	private void Update()
	{
		this.onUpdate();
	}

	private void LateUpdate()
	{
		this.onLateUpdate();
	}

	public static void AddToUpdate(Action method)
	{
		instance.onUpdate += method;
	}

	public static void StopUpdate(Action method)
	{
		instance.onUpdate -= method;
	}

	public static void AddToLateUpdate(Action method)
	{
		instance.onLateUpdate += method;
	}

	public static void StopLateUpdate(Action method)
	{
		instance.onLateUpdate -= method;
	}
}
