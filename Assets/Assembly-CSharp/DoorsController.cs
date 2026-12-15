using UnityEngine;

public class DoorsController : MonoBehaviour
{
	private float m_Timer = 0f;

	public float length = 1f;

	public float angle = 50f;

	public AnimationCurve curve;

	private void Update()
	{
		if (m_Timer > 0f)
		{
			base.transform.Rotate(new Vector3(0f, 0f, Time.deltaTime * curve.Evaluate((length - m_Timer) / length) * angle));
			m_Timer -= Time.deltaTime;
		}
	}

	public void OpenDoor()
	{
		m_Timer = length;
	}
}
