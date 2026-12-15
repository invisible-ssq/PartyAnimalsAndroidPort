using Recreate.MultipleTags;
using Recreate.Scripts.Replay;
using Replay;
using UnityEngine;

public class Coal : ShoppingBag
{
	public string boosterSoundId;

	private Rigidbody m_Rigidbody;

	private static readonly Color sInitColor = new Color(0.125f, 0.125f, 0.125f, 1f);

	private static readonly Color sDesColor = new Color(8f, 8f, 8f, 1f);

	public float accTrainTime = 5f;

	public float turnToRedTime = 1f;

	public float turnToBlackTime = 2f;

	private Material m_Material;

	private Color m_EmissionColor;

	private int m_EmissionId;

	private MultipleTags m_MultipleTags;

	private bool m_IsInBooster = false;

	private float m_CurrentColorRatio = 0f;

	public bool isInBooster
	{
		get
		{
			return m_IsInBooster;
		}
		set
		{
			if (m_IsInBooster != value)
			{
				m_IsInBooster = value;
				Debug.Log($"[Coal] isInBooster:{m_IsInBooster}, coal:{this}");
				if (m_IsInBooster && SingletonMonoBehaviour<SoundManager>.singleton != null && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(boosterSoundId, base.transform, m_Rigidbody);
				}
			}
		}
	}

	public float currentColorRatio
	{
		get
		{
			return m_CurrentColorRatio;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (!Mathf.Approximately(m_CurrentColorRatio, value))
			{
				m_CurrentColorRatio = value;
				if (m_Material != null)
				{
					Color value2 = Color.Lerp(sInitColor, sDesColor, m_CurrentColorRatio);
					m_Material.SetColor(m_EmissionId, value2);
				}
			}
		}
	}

	public float currentAccTime { get; set; }

	public GrabDataRoot grabDataRoot { get; private set; }

	public override void Awake()
	{
		base.Awake();
		m_EmissionId = Shader.PropertyToID("_EmissionColor");
		Renderer component = GetComponent<Renderer>();
		if (component != null)
		{
			m_Material = component.material;
		}
		currentAccTime = accTrainTime;
		m_Rigidbody = GetComponent<Rigidbody>();
		base.gameObject.AddComponent<CoalReplayHelper>();
	}

	private void Start()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			grabDataRoot = base.gameObject.AddComponent<GrabDataRoot>();
		}
	}

	private void Update()
	{
		if (!SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			if (isInBooster)
			{
				currentColorRatio += Time.unscaledDeltaTime / turnToRedTime;
			}
			else
			{
				currentColorRatio -= Time.unscaledDeltaTime / turnToBlackTime;
			}
			if (m_MultipleTags == null && currentAccTime <= 0f)
			{
				m_MultipleTags = base.gameObject.AddComponent<MultipleTags>();
				m_MultipleTags.ChangeTag(0, state: true);
			}
		}
	}

	public override string ToString()
	{
		return base.gameObject.name;
	}
}
