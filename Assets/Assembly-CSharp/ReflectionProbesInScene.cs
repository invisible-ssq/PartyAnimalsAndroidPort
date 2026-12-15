using UnityEngine;

public class ReflectionProbesInScene : MonoBehaviour
{
	private static ReflectionProbesInScene s_Instance;

	private ReflectionProbe[] m_ReflectionProbes;

	private bool[] m_ReflectionProbesEnabled;

	public static ReflectionProbesInScene GetInstance()
	{
		return s_Instance;
	}

	private void Awake()
	{
		s_Instance = this;
		m_ReflectionProbes = GetComponentsInChildren<ReflectionProbe>();
		m_ReflectionProbesEnabled = new bool[m_ReflectionProbes.Length];
		for (int i = 0; i < m_ReflectionProbes.Length; i++)
		{
			m_ReflectionProbesEnabled[i] = m_ReflectionProbes[i].enabled;
		}
	}

	private void OnDestroy()
	{
		s_Instance = null;
	}

	public void EnableReflectionProbes()
	{
		if (m_ReflectionProbes == null || m_ReflectionProbesEnabled == null || m_ReflectionProbes.Length != m_ReflectionProbesEnabled.Length)
		{
			return;
		}
		for (int i = 0; i < m_ReflectionProbes.Length; i++)
		{
			if (m_ReflectionProbesEnabled[i])
			{
				m_ReflectionProbes[i].enabled = true;
			}
		}
	}

	public void DisableReflectionProbes()
	{
		if (m_ReflectionProbes == null || m_ReflectionProbesEnabled == null || m_ReflectionProbes.Length != m_ReflectionProbesEnabled.Length)
		{
			return;
		}
		for (int i = 0; i < m_ReflectionProbes.Length; i++)
		{
			if (m_ReflectionProbesEnabled[i])
			{
				m_ReflectionProbes[i].enabled = false;
			}
		}
	}
}
