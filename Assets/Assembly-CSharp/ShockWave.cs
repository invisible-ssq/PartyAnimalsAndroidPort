using System.Collections.Generic;
using AssetBundles;
using UnityEngine;

public class ShockWave : SingletonMonoBehaviour<ShockWave>
{
	public WindBursting windBurst;

	private ConstantForce Fan_01;

	private ConstantForce Fan_02;

	private List<WindBursting> antiWindTiggers = new List<WindBursting>();

	private ShockWaveMechanicsConfig config;

	private float m_FanSpeed;

	public float intensity;

	private float m_CountDownTimer;

	private float m_BurstCountDown;

	public bool windForcedOn;

	public bool isReplaying { get; set; }

	public bool isWindBursting => intensity > 0f;

	private void Start()
	{
		config = AssetBundleManager.LoadAssetFromFile<ShockWaveMechanicsConfig>("mechanicsconfig", "ShockWaveMechanicsConfig");
		m_CountDownTimer = config.coolDownTimer;
		m_BurstCountDown = config.burstingDuration;
		Fan_01 = GameObject.Find("Propeller 1").GetComponent<ConstantForce>();
		Fan_02 = GameObject.Find("Propeller 2").GetComponent<ConstantForce>();
		WindBursting[] array = Object.FindObjectsOfType<WindBursting>();
		WindBursting[] array2 = array;
		foreach (WindBursting windBursting in array2)
		{
			if (windBursting.gameObject.name.StartsWith("Anti"))
			{
				antiWindTiggers.Add(windBursting);
			}
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing || isReplaying)
		{
			return;
		}
		if (m_CountDownTimer >= 0f)
		{
			m_CountDownTimer -= Time.deltaTime;
		}
		else if (m_CountDownTimer < 0f)
		{
			if (m_BurstCountDown >= 0f)
			{
				m_BurstCountDown -= Time.deltaTime;
				intensity = config.burstIntensityCurve.Evaluate((config.burstingDuration - m_BurstCountDown) / config.burstingDuration) * config.burstIntensityTweak;
				m_FanSpeed = 1f;
			}
			else if (m_BurstCountDown < 0f)
			{
				m_CountDownTimer = Random.Range(30f, 40f);
				m_BurstCountDown = config.burstingDuration;
				m_FanSpeed = 0f;
				intensity = 0f;
			}
			SetBurstIntensity();
		}
	}

	public void SetBurstIntensity()
	{
		windBurst.burstIntensity = intensity;
		Fan_01.torque = new Vector3(0f, 0f, m_FanSpeed);
		Fan_02.torque = new Vector3(0f, 0f, m_FanSpeed);
		for (int i = 0; i < antiWindTiggers.Count; i++)
		{
			WindBursting windBursting = antiWindTiggers[i];
			if (windBursting != null)
			{
				windBursting.burstIntensity = intensity;
			}
		}
	}
}
