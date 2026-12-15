using UnityEngine;

public class HitWaterSprayEffect : MonoBehaviour
{
	public GameObject WaterSpray;

	private ParticleSystem waterSprayParticle;

	private int m_DizzyForDisplay;

	public int WaterSprayThreshold = 50;

	public int DizzyForDisplay
	{
		get
		{
			return m_DizzyForDisplay;
		}
		set
		{
			if (m_DizzyForDisplay != value)
			{
				if (value > -41 && m_DizzyForDisplay - value > WaterSprayThreshold)
				{
					SprayWater();
				}
				m_DizzyForDisplay = value;
			}
		}
	}

	public void SprayWater()
	{
		if (waterSprayParticle != null)
		{
			waterSprayParticle.Play();
		}
	}

	private void Start()
	{
		if (WaterSpray != null)
		{
			waterSprayParticle = WaterSpray.GetComponent<ParticleSystem>();
		}
	}
}
