using UnityEngine;

public class Wave : SingletonMonoBehaviour<Wave>, GameStateManager.IGamePhaseChangeCallBacks
{
	public AnimationCurve forceDecayCurve;

	[SyncField]
	public int force;

	[SyncField]
	public int objVerticalForce;

	private float m_DecayCoefficient;

	private int m_ObjForce = 1000;

	public float m_Timer = 0f;

	public bool m_WaveComing = false;

	private float m_WaveInterval;

	public float configurableWaveInterval = 30f;

	private const float kMinXPos = -30.45f;

	private const float kMaxXPos = 8f;

	private bool isHalfTimeWaveInterval = false;

	public int randomSeed;

	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		m_WaveInterval = configurableWaveInterval;
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			return;
		}
		m_Timer += Time.deltaTime;
		UpdateForce();
		if (m_Timer % m_WaveInterval <= Time.deltaTime && m_Timer > 0.5f)
		{
			if (m_Timer < 61f)
			{
				randomSeed = Random.Range(1, 100);
			}
			else
			{
				randomSeed = 2;
			}
			m_WaveComing = true;
		}
		if (m_WaveComing)
		{
			base.transform.position += new Vector3(5f * Time.deltaTime, 0f, 0f);
			if (base.transform.position.x > 8f)
			{
				m_WaveComing = false;
				base.transform.position = new Vector3(-30.45f, base.transform.position.y, base.transform.position.z);
			}
		}
		m_DecayCoefficient = forceDecayCurve.Evaluate((base.transform.position.x - -30.45f) / 38.45f);
		base.transform.localScale = new Vector3((float)(force * 100) * m_DecayCoefficient / 1000f, 1f, 1f);
	}

	private void UpdateForce()
	{
		if (m_Timer < 30f)
		{
			force = 5;
			m_ObjForce = 30;
			objVerticalForce = 30;
		}
		else if (m_Timer > 30f && m_Timer <= 60f)
		{
			force = 15;
			m_ObjForce = 45;
			objVerticalForce = 31;
		}
		else if (m_Timer > 55f && m_Timer <= 115f)
		{
			force = 18;
			m_ObjForce = 60;
			objVerticalForce = 32;
		}
		else if (m_Timer > 115f)
		{
			force = 20;
			m_ObjForce = 120;
			objVerticalForce = 33;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other != null) & other.name.StartsWith("Platform"))
		{
			other.attachedRigidbody.AddForce(m_ObjForce * 100, (float)objVerticalForce * m_DecayCoefficient * 100f, 0f);
			other.GetComponent<ConstantForce>().relativeTorque = new Vector3(0f, 100f, 0f);
		}
		if ((other != null) & other.name.StartsWith("GreenChest"))
		{
			if (other.transform.position.z - base.transform.position.z >= 3.75f || other.transform.position.z - base.transform.position.z <= -3.75f)
			{
				other.attachedRigidbody.AddForce((float)force * m_DecayCoefficient * 100f, 50f, 8.85f * (m_Timer / 10f) * (other.transform.position.z - base.transform.position.z));
			}
			else
			{
				other.attachedRigidbody.AddForce((float)force * m_DecayCoefficient * 100f, 50f, 0f);
			}
		}
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			m_Timer = 0f;
			m_WaveInterval = configurableWaveInterval;
			base.transform.position = new Vector3(-30.45f, base.transform.position.y, base.transform.position.z);
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
