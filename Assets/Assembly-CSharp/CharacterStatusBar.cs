using Character;
using UnityEngine;
using UnityEngine.UI;

public class CharacterStatusBar : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, CamTargetManager.ICamTargetChangeCallBacks
{
	public GameObject VitalityBar;

	public GameObject StaminaBar;

	public float vitalityChaseSpeed;

	private GameObject VitalityRed;

	public float barLength;

	public AnimationCurve curve;

	private float chaseStartTime = 0f;

	private float chaseTime = 0f;

	private RectTransform vitalityBar;

	private RectTransform vitalityRedBar;

	private RectTransform staminaBar;

	private MainController m_ObservingMainController;

	public CamTargetManager camTargetManager;

	private Text vitalityText;

	private Text staminaText;

	public MainController selfCharacter { get; set; }

	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			Object.Destroy(this);
		}
		camTargetManager.AddCamCallbacks(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		VitalityRed = VitalityBar.transform.Find("VitalityRed").gameObject;
		if (!SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			m_ObservingMainController = selfCharacter;
		}
		vitalityChaseSpeed = 5f;
		vitalityBar = VitalityBar.GetComponent<RectTransform>();
		vitalityRedBar = VitalityRed.GetComponent<RectTransform>();
		staminaBar = StaminaBar.GetComponent<RectTransform>();
		vitalityText = base.transform.Find("Vitality Debug").GetComponent<Text>();
		staminaText = base.transform.Find("Stamina Debug").GetComponent<Text>();
		if (!Debug.isDebugBuild)
		{
			vitalityText.enabled = false;
			staminaText.enabled = false;
		}
		barLength = 480f;
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (camTargetManager != null)
		{
			camTargetManager.RemoveCamCallback(this);
		}
	}

	private void Update()
	{
		SyncStatusBarWith(m_ObservingMainController);
		if (vitalityBar.sizeDelta.x <= vitalityRedBar.sizeDelta.x)
		{
			vitalityBar.sizeDelta = new Vector2(vitalityRedBar.sizeDelta.x, vitalityBar.sizeDelta.y);
			chaseStartTime = Time.timeSinceLevelLoad;
		}
		else if (vitalityBar.sizeDelta.x > vitalityRedBar.sizeDelta.x)
		{
			chaseTime = Time.timeSinceLevelLoad - chaseStartTime;
			vitalityBar.sizeDelta -= new Vector2(curve.Evaluate(chaseTime / 4f) * vitalityChaseSpeed * ((vitalityBar.sizeDelta.x - vitalityRedBar.sizeDelta.x) * Time.deltaTime), 0f);
		}
	}

	private void SyncStatusBarWith(MainController player)
	{
		if (player != null)
		{
			if (vitalityRedBar != null)
			{
				if ((float)player.healthForDisplay > 200f)
				{
					vitalityRedBar.sizeDelta = new Vector2(barLength, vitalityRedBar.sizeDelta.y);
				}
				else
				{
					vitalityRedBar.sizeDelta = new Vector2(Mathf.Max(0f, (float)player.healthForDisplay / 200f) * barLength, vitalityRedBar.sizeDelta.y);
				}
				vitalityText.text = player.healthForDisplay + "/200";
			}
			if (staminaBar != null)
			{
				if (player.powerForDisplay > 200)
				{
					staminaBar.sizeDelta = new Vector2(barLength, staminaBar.sizeDelta.y);
				}
				else
				{
					staminaBar.sizeDelta = new Vector2(Mathf.Max(0f, (float)player.powerForDisplay / 200f) * barLength, staminaBar.sizeDelta.y);
				}
				staminaText.text = player.powerForDisplay + "/200";
			}
		}
		else
		{
			vitalityRedBar.sizeDelta = new Vector2(0f, vitalityRedBar.sizeDelta.y);
			vitalityBar.sizeDelta = new Vector2(0f, vitalityBar.sizeDelta.y);
			staminaBar.sizeDelta = new Vector2(0f, staminaBar.sizeDelta.y);
		}
	}

	public void SetObservingTarget(MainController target)
	{
		if (target == null)
		{
			m_ObservingMainController = null;
			return;
		}
		m_ObservingMainController = target;
		vitalityRedBar.sizeDelta = new Vector2(Mathf.Max(0f, (float)m_ObservingMainController.healthForDisplay / 200f) * barLength, vitalityRedBar.sizeDelta.y);
		vitalityBar.sizeDelta = new Vector2(Mathf.Max(0f, (float)m_ObservingMainController.healthForDisplay / 200f) * barLength, vitalityBar.sizeDelta.y);
	}

	public void SetItemScale(Vector3 scale)
	{
		base.transform.localScale = scale;
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			staminaText.text = "200/200";
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnIsObservingChange(bool isObserving)
	{
		if (!isObserving && !SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			m_ObservingMainController = selfCharacter;
		}
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnObserveTargetChange(MainController newTarget)
	{
		SetObservingTarget(newTarget);
	}
}
