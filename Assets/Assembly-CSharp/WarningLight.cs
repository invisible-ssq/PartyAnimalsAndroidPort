using UnityEngine;

public class WarningLight : MonoBehaviour
{
	private GameObject m_Fan;

	public Light warningLights1;

	public Light warningLights2;

	private float m_CurrRotation;

	private float m_PrevRotation;

	private void Start()
	{
		m_Fan = GameObject.Find("Propeller 1");
		if (m_Fan != null)
		{
			m_CurrRotation = m_Fan.transform.rotation.eulerAngles.z;
		}
	}

	private void FixedUpdate()
	{
		m_PrevRotation = m_CurrRotation;
		if (m_Fan != null)
		{
			m_CurrRotation = m_Fan.transform.rotation.eulerAngles.z;
		}
		float num = m_CurrRotation - m_PrevRotation;
		if (m_PrevRotation > 350f && m_CurrRotation < 5f)
		{
			num = 360f - m_PrevRotation + m_CurrRotation;
		}
		if (num > 0.2f)
		{
			warningLights1.intensity = 20f;
			warningLights2.intensity = 20f;
		}
		else
		{
			warningLights1.intensity = 0f;
			warningLights2.intensity = 0f;
		}
		if (num != 0f)
		{
			base.transform.Rotate(new Vector3(0f, 0f, 5f));
		}
	}
}
