using UnityEngine;

namespace TEST;

[RequireComponent(typeof(SandDuneSimulator))]
public class SandDuneWindTurbulence : MonoBehaviour
{
	[Range(0f, 360f)]
	public float windAngle;

	[Range(0f, 5f)]
	public float windSpeed;

	[Range(0f, 0.1f)]
	public float angleNoise = 0.01f;

	[Range(0f, 0.1f)]
	public float speedNoise = 0.01f;

	public float noiseFrequency = 1f;

	private SandDuneSimulator m_SandDuneSimulator;

	private void Reset()
	{
		m_SandDuneSimulator = GetComponent<SandDuneSimulator>();
		windAngle = m_SandDuneSimulator.windAngle;
		windSpeed = m_SandDuneSimulator.windSpeed;
	}

	private void Start()
	{
		m_SandDuneSimulator = GetComponent<SandDuneSimulator>();
		windAngle = m_SandDuneSimulator.windAngle;
		windSpeed = m_SandDuneSimulator.windSpeed;
	}

	private void Update()
	{
		windAngle = Mathf.Repeat(windAngle, 360f);
		float num = Mathf.PerlinNoise(0.25f, Time.time * noiseFrequency) * 2f - 1f;
		float num2 = Mathf.PerlinNoise(0.85f, Time.time * noiseFrequency + 0.5f) * 2f - 1f;
		m_SandDuneSimulator.windAngle = windAngle + windAngle * num * angleNoise;
		m_SandDuneSimulator.windSpeed = windSpeed + windSpeed * num2 * speedNoise * 5f;
	}

	public void SetAngle(float angle)
	{
		windAngle = angle;
	}

	public void SetSpeed(float speed)
	{
		windSpeed = speed;
	}
}
