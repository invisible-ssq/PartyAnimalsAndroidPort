using Ui;
using UnityEngine;
using UnityEngine.UI;

public class PropOffscreenIndicator : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	private Camera m_MainCamera;

	private RectTransform m_icon;

	private Image m_iconImage;

	private Canvas m_MainCanvas;

	private RectTransform m_MainCanvasRectTransform;

	public Sprite m_targetIconOffScreen;

	[Space]
	[Range(0f, 100f)]
	public float m_edgeBuffer;

	[Space]
	private bool m_outOfScreen;

	private bool isShown;

	public float IconSize = 1f;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Object.Destroy(this);
		}
	}

	private void Start()
	{
		m_MainCamera = Camera.main;
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			m_MainCanvas = Object.FindObjectOfType<Canvas>();
			m_MainCanvasRectTransform = m_MainCanvas.GetComponent<RectTransform>();
			m_MainCamera = Camera.main;
			isShown = true;
			InstainateTargetIcon();
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	private void Update()
	{
		if (!(m_MainCamera == null) && !(m_MainCanvas == null))
		{
			Vector3 position = base.transform.position;
			position = m_MainCamera.WorldToViewportPoint(position);
			if (position.x > 1f || position.y > 1f || position.x < 0f || position.y < 0f)
			{
				m_outOfScreen = true;
			}
			else
			{
				m_outOfScreen = false;
			}
			if (position.z < 0f)
			{
				position.x = 1f - position.x;
				position.y = 1f - position.y;
				position.z = 0f;
				position = Vector3Maxamize(position);
			}
			position = m_MainCamera.ViewportToScreenPoint(position);
			position.x = Mathf.Clamp(position.x, m_edgeBuffer, (float)Screen.width - m_edgeBuffer);
			position.y = Mathf.Clamp(position.y, m_edgeBuffer, (float)Screen.height - m_edgeBuffer);
			position.x = (position.x / (float)Screen.width - 0.5f) * m_MainCanvasRectTransform.sizeDelta.x;
			position.y = (position.y / (float)Screen.height - 0.5f) * m_MainCanvasRectTransform.sizeDelta.y;
			m_icon.anchoredPosition3D = position;
			if (m_outOfScreen && isShown)
			{
				m_iconImage.sprite = m_targetIconOffScreen;
				m_icon.localScale = Vector3.one * IconSize;
				Vector3 vector = m_MainCamera.transform.InverseTransformPoint(base.transform.position);
				float z = (0f - Mathf.Atan2(vector.x, vector.y)) * 57.29578f;
				m_icon.transform.eulerAngles = new Vector3(0f, 0f, z);
			}
			else
			{
				m_icon.localScale = Vector3.zero;
			}
		}
	}

	private void InstainateTargetIcon()
	{
		m_icon = new GameObject().AddComponent<RectTransform>();
		m_icon.transform.SetParent(m_MainCanvas.transform);
		m_icon.localScale = Vector3.zero;
		m_icon.name = base.name + " Indicator";
		m_iconImage = m_icon.gameObject.AddComponent<Image>();
	}

	public Vector3 Vector3Maxamize(Vector3 vector)
	{
		Vector3 result = vector;
		float num = 0f;
		num = ((vector.x > num) ? vector.x : num);
		num = ((vector.y > num) ? vector.y : num);
		num = ((vector.z > num) ? vector.z : num);
		if (num != 0f)
		{
			result /= num;
		}
		return result;
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing)
		{
			isShown = true;
			m_MainCanvas = SingletonMonoBehaviour<MainCanvas>.singleton.GetComponent<Canvas>();
			m_MainCanvasRectTransform = m_MainCanvas.GetComponent<RectTransform>();
			InstainateTargetIcon();
		}
		else
		{
			isShown = false;
		}
	}
}
