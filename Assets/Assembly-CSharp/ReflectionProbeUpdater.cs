using UnityEngine;

public class ReflectionProbeUpdater : MonoBehaviour
{
	private ReflectionProbe m_rp;

	private int cD = 0;

	private ReflectionProbe rp
	{
		get
		{
			if (m_rp == null)
			{
				m_rp = GetComponent<ReflectionProbe>();
			}
			return m_rp;
		}
	}

	private void Update()
	{
		if (cD <= 0)
		{
			rp.RenderProbe();
			cD = 1;
		}
		else
		{
			cD--;
		}
	}
}
