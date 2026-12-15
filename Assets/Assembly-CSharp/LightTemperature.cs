using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public sealed class LightTemperature : MonoBehaviour
{
	public const float minTemperature = 1000f;

	public const float maxTemperature = 15000f;

	[SerializeField]
	[Range(1000f, 15000f)]
	private float m_temperature = 6500f;

	private Light m_light;

	public float temperature
	{
		get
		{
			return m_temperature;
		}
		set
		{
			m_temperature = Mathf.Clamp(value, 1000f, 15000f);
		}
	}

	public Light currentLight => m_light ? m_light : (m_light = GetComponent<Light>());

	private void OnEnable()
	{
		Update();
	}

	private void Update()
	{
		if ((bool)currentLight)
		{
			currentLight.color = ColorFromTemperature(temperature);
		}
	}

	public static Color ColorFromTemperature(float temperature)
	{
		temperature /= 100f;
		float num = 255f;
		float num2 = 255f;
		float num3 = 255f;
		if (temperature >= 66f)
		{
			num = temperature - 60f;
			num = 329.69873f * Mathf.Pow(num, -0.13320476f);
		}
		if (temperature < 66f)
		{
			num2 = temperature;
			num2 = 99.4708f * Mathf.Log(num2) - 161.11957f;
		}
		else
		{
			num2 = temperature - 60f;
			num2 = 288.12216f * Mathf.Pow(num2, -0.075514846f);
		}
		if (temperature <= 19f)
		{
			num3 = 0f;
		}
		else if (temperature <= 66f)
		{
			num3 = temperature - 10f;
			num3 = 138.51773f * Mathf.Log(num3) - 305.0448f;
		}
		num /= 255f;
		num2 /= 255f;
		num3 /= 255f;
		return new Color(num, num2, num3);
	}

	public static implicit operator Light(LightTemperature obj)
	{
		return obj.currentLight;
	}
}
