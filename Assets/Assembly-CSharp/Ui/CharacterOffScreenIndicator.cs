using System.Collections;
using Character;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterOffScreenIndicator : MonoBehaviour
{
	public Image skinImage;

	public RectTransform arrowRectTransform;

	public RectTransform arrowShadowRectTransform;

	public GameObject rootGo;

	public float edgeBuffer = 50f;

	private float m_OffScreenTime = 0f;

	private Camera m_MainCamera;

	private Transform m_MainCameraTransform;

	private RectTransform m_SelfRectTransform;

	private Transform hipTransform;

	private RectTransform m_MainCanvasRectTransform;

	private MainController m_MainController;

	public Canvas mainCanvas { get; set; }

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
				if (m_MainController != null)
				{
					Debug.LogFormat("[CharacterOffscreenIndicator] mainController:{0}", m_MainController);
					hipTransform = m_MainController.rigidbodyHipTransform;
					skinImage.sprite = m_MainController.GetPortarit();
				}
			}
		}
	}

	private void Start()
	{
		m_SelfRectTransform = GetComponent<RectTransform>();
		m_MainCanvasRectTransform = mainCanvas.GetComponent<RectTransform>();
		rootGo.SetActive(value: false);
		StartCoroutine(WaitAndGetCamera());
	}

	private void Update()
	{
		if (m_MainCamera == null || mainController == null || SingletonMonoBehaviour<GameStateManager>.singleton == null)
		{
			return;
		}
		Vector3 vector = m_MainCamera.WorldToViewportPoint(hipTransform.position);
		if (!mainController.GetIsCharacterDead() && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			if (vector.x > 1f || vector.y > 1f || vector.x < 0f || vector.y < 0f)
			{
				m_OffScreenTime += Time.unscaledDeltaTime;
			}
			else
			{
				m_OffScreenTime = 0f;
			}
		}
		else
		{
			m_OffScreenTime = 0f;
		}
		if (m_OffScreenTime >= 0.5f)
		{
			rootGo.SetActive(value: true);
			if (vector.z < 0f)
			{
				vector.x = 1f - vector.x;
				vector.y = 1f - vector.y;
				vector.z = 0f;
				vector = Vector3Maxamize(vector);
			}
			vector = m_MainCamera.ViewportToScreenPoint(vector);
			vector.x = Mathf.Clamp(vector.x, edgeBuffer, (float)Screen.width - edgeBuffer);
			vector.y = Mathf.Clamp(vector.y, edgeBuffer, (float)Screen.height - edgeBuffer);
			vector.x = (vector.x / (float)Screen.width - 0.5f) * m_MainCanvasRectTransform.sizeDelta.x;
			vector.y = (vector.y / (float)Screen.height - 0.5f) * m_MainCanvasRectTransform.sizeDelta.y;
			m_SelfRectTransform.anchoredPosition3D = vector;
			Vector3 vector2 = m_MainCameraTransform.InverseTransformPoint(hipTransform.position);
			float num = (0f - Mathf.Atan2(vector2.x, vector2.y)) * 57.29578f;
			num -= 90f;
			arrowShadowRectTransform.eulerAngles = new Vector3(0f, 0f, num);
			arrowRectTransform.eulerAngles = new Vector3(0f, 0f, num);
		}
		else
		{
			rootGo.SetActive(value: false);
		}
	}

	private Vector3 Vector3Maxamize(Vector3 vector)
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

	private IEnumerator WaitAndGetCamera()
	{
		yield return new WaitForSeconds(3f);
		m_MainCamera = SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera;
		m_MainCameraTransform = m_MainCamera.GetComponent<Transform>();
	}
}
