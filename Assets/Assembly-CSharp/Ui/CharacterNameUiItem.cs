using SystemConfig;
using Character;
using UnityEngine;

namespace Ui;

public class CharacterNameUiItem : MonoBehaviour, MainController.ICharacterStateChangeCallbacks
{
	private enum ShowNameState
	{
		DisplayConfig = 2,
		BeforeTeleportToScoreBoard = 4,
		All = 6
	}

	private enum ShowBackgroundState
	{
		Invisible = 0,
		DisplayConfig = 2,
		InGame = 4,
		BeforeTeleportToScoreBoard = 8,
		All = 14
	}

	private enum BackgroundColorType
	{
		Unknown,
		Solo,
		Team1,
		Team2
	}

	private const string kYouStr = "YOU";

	public Texture backgroundIconYou;

	public Texture backgroundIconP1;

	public Texture backgroundIconP2Team1;

	public Texture backgroundIconP3Team2;

	public Texture backgroundIconP4;

	private MainController m_MainController;

	public float characterHeight = 2f;

	public TextMesh nameText;

	public Transform leftBackground;

	public Transform middleBackground;

	public Transform rightBackground;

	public Transform arrowBackground;

	public GameObject nonSelfBackgroundGo;

	public Transform selfBackgroundTransform;

	public Vector3 scaleXForYou = new Vector3(160f, 160f, 0.1f);

	public Vector3 scaleXForPn = new Vector3(145f, 160f, 0.1f);

	private Renderer m_NameRenderer;

	private Renderer[] m_BackgroundRendererArray = new Renderer[4];

	private Transform m_NameTransform;

	private Transform m_ThisTransform;

	public float scaleRatio = 1.6f;

	public Color nameColor = Color.white;

	public Color backgroundColorForSolo = Color.black;

	private Color m_BackgroundColorForTeam1 = new Color(GlobalVariables.kTeam1Color.r, GlobalVariables.kTeam1Color.g, GlobalVariables.kTeam1Color.b, 0.7058824f);

	private Color m_BackgroundColorForTeam2 = new Color(GlobalVariables.kTeam2Color.r, GlobalVariables.kTeam2Color.g, GlobalVariables.kTeam2Color.b, 0.7058824f);

	private Renderer m_SelfBackgroundRenderer;

	private Vector3 m_CurrentVelocity;

	private Color m_NameColorInLobby = new Color(0.3372549f, 0.3372549f, 0.3372549f, 1f);

	private ShowNameState m_ShowNameState = ShowNameState.All;

	private ShowBackgroundState m_ShowBackgroundState = ShowBackgroundState.Invisible;

	private const float kGapDistance = 10f;

	private const float kCheckFrameCount = 5f;

	private Vector3 m_GapPos = Vector3.zero;

	private int m_GapFrameCount = 0;

	private int m_OpacityShaderId = 0;

	private float m_NameFadeCurrentTime = 0f;

	private bool m_IsNameFading = false;

	private bool m_IsNameFadeIn = true;

	private float m_NameOriOpacity = 0f;

	private float m_NameDesOpacity = 1f;

	private float m_BackgroundFadeCurrentTime = 0f;

	private bool m_IsBackgroundFading = false;

	private bool m_IsBackgroundFadeIn = true;

	private float m_BackgroundOriOpacity = 0f;

	private float m_BackgroundDesOpacity = 1f;

	private GameStateManager.GameState m_GameStateInLastFrame = GameStateManager.GameState.Unknown;

	private GameStateManager.RoundState m_RoundStateInLastFrame = GameStateManager.RoundState.Ending;

	private bool m_IsAliveInLastFrame = true;

	private bool m_MainControllerInGameInLastFrame = false;

	private bool m_IsTeleportToScoreBoardInLastFrame = false;

	private float m_ForceShowTime = 0f;

	private const float kForceShowMaxDuration = 3f;

	private int m_TextureId;

	private BackgroundColorType m_BackgroundColorType = BackgroundColorType.Unknown;

	private Texture m_SelfBackgroundTexture = null;

	public CharacterNameUi characterNameUi { get; set; }

	private ShowNameState showNameState
	{
		get
		{
			return m_ShowNameState;
		}
		set
		{
			if (m_ShowNameState != value)
			{
				m_ShowNameState = value;
				Debug.LogFormat("[CharacterNameUiItem] showNameState:{0}", m_ShowNameState);
				FadeName(m_ShowNameState == ShowNameState.All);
			}
		}
	}

	private ShowBackgroundState showBackgroundState
	{
		get
		{
			return m_ShowBackgroundState;
		}
		set
		{
			if (m_ShowBackgroundState != value)
			{
				m_ShowBackgroundState = value;
				Debug.LogFormat("[CharacterNameUiItem] showBackgroundState:{0}", m_ShowBackgroundState);
				FadeBackground(m_ShowBackgroundState == ShowBackgroundState.All);
			}
		}
	}

	private void Awake()
	{
		m_ThisTransform = base.transform;
		m_NameTransform = nameText.transform;
		m_NameRenderer = nameText.GetComponent<Renderer>();
		m_BackgroundRendererArray[0] = leftBackground.GetComponent<Renderer>();
		m_BackgroundRendererArray[1] = middleBackground.GetComponent<Renderer>();
		m_BackgroundRendererArray[2] = rightBackground.GetComponent<Renderer>();
		m_BackgroundRendererArray[3] = arrowBackground.GetComponent<Renderer>();
		m_SelfBackgroundRenderer = selfBackgroundTransform.GetComponent<Renderer>();
		m_TextureId = Shader.PropertyToID("_Texture");
		m_OpacityShaderId = Shader.PropertyToID("_Opacity");
		for (int i = 0; i < m_BackgroundRendererArray.Length; i++)
		{
			Renderer renderer = m_BackgroundRendererArray[i];
			Material material = renderer.material;
			material.SetFloat(m_OpacityShaderId, 1f);
			renderer.enabled = true;
		}
		m_SelfBackgroundRenderer.material.SetFloat(m_OpacityShaderId, 1f);
		m_SelfBackgroundRenderer.enabled = true;
		m_NameRenderer.material.SetFloat(m_OpacityShaderId, 1f);
		m_NameRenderer.enabled = true;
		EnableBackgroundRenderer(enable: false);
	}

	public void UpdateLogic()
	{
		if (m_MainController == null || SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<CharacterListManager>.singleton == null || SingletonMonoBehaviour<BaseGameController>.singleton == null)
		{
			return;
		}
		if (m_MainController.skinHipTransform == null)
		{
			nonSelfBackgroundGo.SetActive(value: false);
			selfBackgroundTransform.gameObject.SetActive(value: false);
			nameText.gameObject.SetActive(value: false);
			return;
		}
		nameText.gameObject.SetActive(value: true);
		if (m_MainController.isInGame)
		{
			if (m_GameStateInLastFrame != GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
			{
				m_ForceShowTime = 3f;
			}
			if (m_RoundStateInLastFrame != GameStateManager.RoundState.Fighting && SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
			{
				m_ForceShowTime = 3f;
			}
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(m_MainController))
		{
			if (!m_MainControllerInGameInLastFrame && m_MainController.isInGame)
			{
				m_ForceShowTime = 3f;
			}
			if (!m_IsAliveInLastFrame && !m_MainController.GetIsCharacterDead())
			{
				m_ForceShowTime = 3f;
			}
			if (!m_IsTeleportToScoreBoardInLastFrame && SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
			{
				m_ForceShowTime = 3f;
			}
		}
		m_GameStateInLastFrame = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState;
		m_RoundStateInLastFrame = SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState;
		m_MainControllerInGameInLastFrame = m_MainController.isInGame;
		m_IsAliveInLastFrame = !m_MainController.GetIsCharacterDead();
		m_IsTeleportToScoreBoardInLastFrame = SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard;
		m_ForceShowTime -= Time.unscaledDeltaTime;
		if (m_ForceShowTime > 0f)
		{
			showNameState = ShowNameState.All;
			showBackgroundState = ShowBackgroundState.All;
		}
		else
		{
			if ((SingletonMonoBehaviour<MainCanvas>.singleton != null && SingletonMonoBehaviour<MainCanvas>.singleton.showCharacterList) || (AutoCreateSingleton<DisplayConfig>.singleton.showMainUi && AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames))
			{
				showBackgroundState |= ShowBackgroundState.DisplayConfig;
				showNameState |= ShowNameState.DisplayConfig;
			}
			else
			{
				showBackgroundState &= (ShowBackgroundState)(-3);
				showNameState &= (ShowNameState)(-3);
			}
			if (SingletonMonoBehaviour<BaseGameController>.singleton.isTeleportToScoreBoard)
			{
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(m_MainController))
				{
					showBackgroundState |= ShowBackgroundState.BeforeTeleportToScoreBoard;
					showNameState |= ShowNameState.BeforeTeleportToScoreBoard;
					showBackgroundState |= ShowBackgroundState.InGame;
				}
				else
				{
					showBackgroundState &= (ShowBackgroundState)(-9);
					showNameState &= (ShowNameState)(-5);
				}
			}
			else
			{
				showBackgroundState |= ShowBackgroundState.BeforeTeleportToScoreBoard;
				showNameState |= ShowNameState.BeforeTeleportToScoreBoard;
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
				{
					showBackgroundState |= ShowBackgroundState.InGame;
				}
				else
				{
					showBackgroundState &= (ShowBackgroundState)(-5);
				}
			}
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			m_NameRenderer.material.color = nameColor;
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
			{
				SetBackgroundColor(BackgroundColorType.Solo);
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Team)
			{
				if (m_MainController.teamIndex == 1)
				{
					SetBackgroundColor(BackgroundColorType.Team1);
				}
				else if (m_MainController.teamIndex == 2)
				{
					SetBackgroundColor(BackgroundColorType.Team2);
				}
			}
		}
		else
		{
			m_NameRenderer.material.color = m_NameColorInLobby;
		}
		Vector3 skinHipPos = m_MainController.skinHipPos;
		skinHipPos.y += characterHeight;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton == null || SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			float num = Vector3.SqrMagnitude(skinHipPos - m_ThisTransform.localPosition);
			m_ThisTransform.localPosition = ((num > 100f) ? skinHipPos : Vector3.SmoothDamp(m_ThisTransform.localPosition, skinHipPos, ref m_CurrentVelocity, 0.04f));
		}
		else if (m_GapFrameCount == 0)
		{
			if (Vector3.Distance(m_ThisTransform.localPosition, skinHipPos) > 10f)
			{
				m_GapPos = skinHipPos;
				m_GapFrameCount = Time.frameCount;
			}
			else
			{
				m_ThisTransform.localPosition = skinHipPos;
			}
		}
		else if (Vector3.Distance(skinHipPos, m_GapPos) > 10f)
		{
			m_GapPos = skinHipPos;
			m_GapFrameCount = Time.frameCount;
		}
		else if ((float)(Time.frameCount - m_GapFrameCount) >= 5f)
		{
			m_ThisTransform.localPosition = skinHipPos;
			m_GapFrameCount = 0;
			m_GapPos = Vector3.zero;
		}
		if (SingletonMonoBehaviour<CameraManager>.singleton != null)
		{
			Camera currentActiveCamera = SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera;
			if (currentActiveCamera != null)
			{
				Transform transform = currentActiveCamera.transform;
				m_ThisTransform.LookAt(m_ThisTransform.position + transform.rotation * Vector3.back, transform.rotation * Vector3.up);
			}
		}
		Quaternion rotation = m_NameTransform.rotation;
		m_NameTransform.rotation = Quaternion.identity;
		Bounds bounds = m_NameRenderer.bounds;
		m_NameTransform.rotation = rotation;
		Vector3 localScale = middleBackground.localScale;
		localScale.x = bounds.size.x * scaleRatio;
		middleBackground.localScale = localScale;
		Vector3 localScale2 = leftBackground.localScale;
		localScale2.x = 1f / localScale.x;
		leftBackground.localScale = localScale2;
		rightBackground.localScale = localScale2;
		arrowBackground.localScale = localScale2;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(m_MainController))
		{
			nonSelfBackgroundGo.SetActive(value: false);
			selfBackgroundTransform.gameObject.SetActive(value: true);
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count == 1)
			{
				SetSelfBackgroundTexture(backgroundIconYou);
				nameText.text = "YOU";
				m_NameTransform.localScale = new Vector3(0.9f, 0.9f, 1f);
			}
			else
			{
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentGameModeTeamType == GlobalVariables.GameModeTeamType.Solo)
				{
					switch (m_MainController.localIndex)
					{
					case 1:
						SetSelfBackgroundTexture(backgroundIconP1);
						break;
					case 2:
						SetSelfBackgroundTexture(backgroundIconP2Team1);
						break;
					case 3:
						SetSelfBackgroundTexture(backgroundIconP3Team2);
						break;
					case 4:
						SetSelfBackgroundTexture(backgroundIconP4);
						break;
					}
				}
				else
				{
					switch (m_MainController.teamIndex)
					{
					case 1:
						SetSelfBackgroundTexture(backgroundIconP2Team1);
						break;
					case 2:
						SetSelfBackgroundTexture(backgroundIconP3Team2);
						break;
					}
				}
				nameText.text = $"P{m_MainController.localIndex}";
			}
			selfBackgroundTransform.localScale = ((SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 1) ? scaleXForPn : scaleXForYou);
		}
		else
		{
			nonSelfBackgroundGo.SetActive(value: true);
			selfBackgroundTransform.gameObject.SetActive(value: false);
		}
		if (m_IsNameFading)
		{
			m_NameFadeCurrentTime += Time.unscaledDeltaTime;
			float num2 = 0f;
			num2 = (m_IsNameFadeIn ? SingletonMonoBehaviour<UiAnimationConfig>.singleton.nameFadeInDuration : SingletonMonoBehaviour<UiAnimationConfig>.singleton.nameFadeOutDuration);
			float num3 = 0f;
			if (m_NameFadeCurrentTime <= num2)
			{
				num3 = m_NameFadeCurrentTime / num2;
			}
			else
			{
				num3 = 1f;
				m_IsNameFading = false;
				if (!m_IsNameFadeIn)
				{
					EnableNameRenderer(enable: false);
				}
			}
			float value = Mathf.Lerp(m_NameOriOpacity, m_NameDesOpacity, num3);
			m_NameRenderer.material.SetFloat(m_OpacityShaderId, value);
		}
		if (!m_IsBackgroundFading)
		{
			return;
		}
		m_BackgroundFadeCurrentTime += Time.unscaledDeltaTime;
		float num4 = 0f;
		num4 = (m_IsBackgroundFadeIn ? SingletonMonoBehaviour<UiAnimationConfig>.singleton.nameFadeInDuration : SingletonMonoBehaviour<UiAnimationConfig>.singleton.nameFadeOutDuration);
		float num5 = 0f;
		if (m_BackgroundFadeCurrentTime <= num4)
		{
			num5 = m_BackgroundFadeCurrentTime / num4;
		}
		else
		{
			num5 = 1f;
			m_IsBackgroundFading = false;
			if (!m_IsBackgroundFadeIn)
			{
				EnableBackgroundRenderer(enable: false);
			}
		}
		float value2 = Mathf.Lerp(m_BackgroundOriOpacity, m_BackgroundDesOpacity, num5);
		for (int i = 0; i < m_BackgroundRendererArray.Length; i++)
		{
			Renderer renderer = m_BackgroundRendererArray[i];
			Material material = renderer.material;
			material.SetFloat(m_OpacityShaderId, value2);
		}
		m_SelfBackgroundRenderer.material.SetFloat(m_OpacityShaderId, value2);
	}

	private void EnableBackgroundRenderer(bool enable)
	{
		Debug.LogFormat("[CharacterNameUiItem] EnableBackgroundRenderer enable:{0}", enable);
		for (int i = 0; i < m_BackgroundRendererArray.Length; i++)
		{
			Renderer renderer = m_BackgroundRendererArray[i];
			renderer.enabled = enable;
		}
		m_SelfBackgroundRenderer.enabled = enable;
	}

	private void EnableNameRenderer(bool enable)
	{
		Debug.LogFormat("[CharacterNameUiItem] EnableNameRenderer enable:{0}", enable);
		m_NameRenderer.enabled = enable;
	}

	private void EnableAllRenderer(bool enable)
	{
		EnableBackgroundRenderer(enable);
		EnableNameRenderer(enable);
	}

	private void SetPlayerName(string playerName)
	{
		if (nameText != null)
		{
			nameText.text = playerName;
		}
	}

	public void SetMainController(MainController mainController)
	{
		if (m_MainController != mainController)
		{
			if (m_MainController != null)
			{
				m_MainController.RemoveCharacterStatChangeCallback(this);
			}
			m_MainController = mainController;
			if (m_MainController != null)
			{
				m_MainController.AddCharacterStatChangeCallback(this);
				SetPlayerName(HelperUtil.GetDisplayName(m_MainController));
			}
		}
	}

	private void SetBackgroundColor(BackgroundColorType backgroundColorType)
	{
		if (backgroundColorType != m_BackgroundColorType)
		{
			Color color = Color.white;
			switch (backgroundColorType)
			{
			case BackgroundColorType.Solo:
				color = backgroundColorForSolo;
				break;
			case BackgroundColorType.Team1:
				color = m_BackgroundColorForTeam1;
				break;
			case BackgroundColorType.Team2:
				color = m_BackgroundColorForTeam2;
				break;
			}
			m_BackgroundColorType = backgroundColorType;
			for (int i = 0; i < m_BackgroundRendererArray.Length; i++)
			{
				Renderer renderer = m_BackgroundRendererArray[i];
				renderer.material.color = color;
			}
		}
	}

	private void SetNameTextColor(Color color)
	{
		nameText.color = color;
	}

	private void FadeName(bool fadeIn)
	{
		bool flag = false;
		if ((!m_IsNameFading) ? (m_NameRenderer.enabled != fadeIn) : (m_IsNameFadeIn != fadeIn))
		{
			Debug.LogFormat("[CharacterNameUiItem] FadeName fadeIn:{0}", fadeIn);
			if (fadeIn)
			{
				EnableNameRenderer(enable: true);
			}
			m_IsNameFading = true;
			m_IsNameFadeIn = fadeIn;
			m_NameFadeCurrentTime = 0f;
			m_NameOriOpacity = m_NameRenderer.material.GetFloat(m_OpacityShaderId);
			m_NameDesOpacity = (fadeIn ? 1 : 0);
		}
	}

	private void FadeBackground(bool fadeIn)
	{
		bool flag = false;
		if ((!m_IsBackgroundFading) ? (m_BackgroundRendererArray[0].enabled != fadeIn || m_SelfBackgroundRenderer.enabled != fadeIn) : (m_IsBackgroundFadeIn != fadeIn))
		{
			Debug.LogFormat("[CharacterNameUiItem] FadeBackground fadeIn:{0}", fadeIn);
			if (fadeIn)
			{
				EnableBackgroundRenderer(enable: true);
			}
			m_IsBackgroundFading = true;
			m_IsBackgroundFadeIn = fadeIn;
			m_BackgroundFadeCurrentTime = 0f;
			m_BackgroundOriOpacity = m_BackgroundRendererArray[0].material.GetFloat(m_OpacityShaderId);
			m_BackgroundDesOpacity = (fadeIn ? 1 : 0);
		}
	}

	private void SetSelfBackgroundTexture(Texture texture)
	{
		if (!(m_SelfBackgroundTexture == texture))
		{
			m_SelfBackgroundTexture = texture;
			m_SelfBackgroundRenderer.material.SetTexture(m_TextureId, texture);
		}
	}

	void MainController.ICharacterStateChangeCallbacks.OnCharacterNameChanged(MainController mainController)
	{
		SetPlayerName(HelperUtil.GetDisplayName(m_MainController));
	}
}
