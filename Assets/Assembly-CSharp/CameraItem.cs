using SystemConfig;
using BeautifyEffect;
using Character;
using Replay;
using UnityEngine;

public class CameraItem : MonoBehaviour
{
	public CamTargetManager camTargetManager;

	public CamHolderRotator camHolderRotator;

	public Camera unityCamera;

	public VisualEffectController visualEffectController;

	public WinnerPPEffect winnerPPEffect;

	public Beautify beautify;

	private float m_minSupportedScreenRatio;

	private float m_maxSupportedScreenRatio;

	private int m_ScreenWCache;

	private int m_ScreenHCache;

	private MainController m_MainController;

	public int cameraId { get; set; }

	public CamReplayHelper camReplayHelper { get; private set; }

	public PPReplayHelper ppReplayHelper { get; private set; }

	public MainController mainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			if (m_MainController != value)
			{
				m_MainController = value;
				camTargetManager.characterBase = m_MainController;
				visualEffectController.mainController = m_MainController;
				winnerPPEffect.mainController = m_MainController;
				if (camReplayHelper != null)
				{
					camReplayHelper.mainController = m_MainController;
				}
			}
		}
	}

	private void Awake()
	{
		camTargetManager.cameraItem = this;
		beautify = GetComponentInChildren<Beautify>();
		if (beautify != null)
		{
			beautify.gameObject.AddComponent<DofDistanceWriter>();
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			camReplayHelper = base.gameObject.AddComponent<CamReplayHelper>();
			base.gameObject.AddComponent<CameraTransformReplayHelper>();
			ppReplayHelper = unityCamera.gameObject.AddComponent<PPReplayHelper>();
		}
	}

	private void Start()
	{
		m_minSupportedScreenRatio = float.MaxValue;
		m_maxSupportedScreenRatio = 0f;
		for (int i = 0; i < ScreenConfig.kSupportedResolutions.Length; i++)
		{
			float num = (float)ScreenConfig.kSupportedResolutions[i].width / (float)ScreenConfig.kSupportedResolutions[i].height;
			if (num < m_minSupportedScreenRatio)
			{
				m_minSupportedScreenRatio = num;
			}
			if (num > m_maxSupportedScreenRatio)
			{
				m_maxSupportedScreenRatio = num;
			}
		}
	}

	private void Update()
	{
		if (!Debug.isDebugBuild)
		{
			UpdateMainCameraViewport();
		}
	}

	private void UpdateMainCameraViewport()
	{
		if (Screen.width != m_ScreenWCache || Screen.height != m_ScreenHCache)
		{
			float num = (float)Screen.width / (float)Screen.height;
			float num2;
			float y;
			float x;
			float num3;
			if (num < m_minSupportedScreenRatio)
			{
				num2 = num / m_minSupportedScreenRatio;
				y = (1f - num2) / 2f;
				x = 0f;
				num3 = 1f;
			}
			else if (num > m_maxSupportedScreenRatio)
			{
				num3 = m_maxSupportedScreenRatio / num;
				x = (1f - num3) / 2f;
				y = 0f;
				num2 = 1f;
			}
			else
			{
				x = 0f;
				y = 0f;
				num3 = 1f;
				num2 = 1f;
			}
			unityCamera.rect = new Rect(x, y, num3, num2);
			m_ScreenWCache = Screen.width;
			m_ScreenHCache = Screen.height;
		}
	}
}
