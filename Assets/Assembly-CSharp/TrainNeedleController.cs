using UnityEngine;

public class TrainNeedleController : MonoBehaviour
{
	public bool m_isBoosting;

	private bool m_startBoost;

	private bool m_endBoost;

	private bool m_lastFrameStatus;

	public float m_idleAngle = 65f;

	private bool m_isIdling = true;

	private bool m_isBoostIdling;

	public float m_idleDitherAngle = 50f;

	public Vector2 m_idleDitherFrequencyRange = new Vector2(5f, 8f);

	public float m_boostAngle = 125f;

	public float m_boostSpeed = 150f;

	public float m_boostDitherAngle = 40f;

	public Vector2 m_boostDitherFrequencyRange = new Vector2(10f, 15f);

	private Vector3 m_rotationAngle;

	private void Update()
	{
		if (m_isIdling)
		{
			float x = m_idleAngle + Mathf.Sin(Random.Range(m_idleDitherFrequencyRange.x, m_idleDitherFrequencyRange.y) * Time.deltaTime) * m_idleDitherAngle;
			m_rotationAngle = new Vector3(x, 0f, 0f);
			base.transform.eulerAngles = m_rotationAngle;
		}
		if (!m_lastFrameStatus && m_isBoosting)
		{
			m_isIdling = false;
			m_endBoost = false;
			if (!m_isBoostIdling)
			{
				m_startBoost = true;
			}
		}
		if (m_lastFrameStatus && !m_isBoosting)
		{
			m_startBoost = false;
			m_isBoostIdling = false;
			m_endBoost = true;
		}
		if (m_startBoost)
		{
			m_rotationAngle += new Vector3(m_boostSpeed * Time.deltaTime, 0f, 0f);
			base.transform.eulerAngles = m_rotationAngle;
			if (m_rotationAngle.x >= m_boostAngle)
			{
				m_startBoost = false;
				m_isBoostIdling = true;
			}
		}
		if (m_isBoostIdling)
		{
			float x2 = m_boostAngle + Mathf.Sin(Random.Range(m_boostDitherFrequencyRange.x, m_boostDitherFrequencyRange.y) * Time.deltaTime) * m_boostDitherAngle;
			m_rotationAngle = new Vector3(x2, 0f, 0f);
			base.transform.eulerAngles = m_rotationAngle;
		}
		if (m_endBoost)
		{
			m_rotationAngle -= new Vector3(m_boostSpeed * Time.deltaTime * 0.5f, 0f, 0f);
			base.transform.eulerAngles = m_rotationAngle;
			if (m_rotationAngle.x <= m_idleAngle)
			{
				m_endBoost = false;
				m_isIdling = true;
			}
		}
		m_lastFrameStatus = m_isBoosting;
	}
}
