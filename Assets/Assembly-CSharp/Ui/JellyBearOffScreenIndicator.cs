using System.Collections;
using UnityEngine;

namespace Ui;

public class JellyBearOffScreenIndicator : MonoBehaviour
{
	public RectTransform arrowRectTransform;

	public RectTransform arrowShadowRectTransform;

	public GameObject rootGo;

	public float edgeBuffer = 50f;

	private float m_OffScreenTime = 0f;

	private Camera m_MainCamera;

	private Transform m_MainCameraTransform;

	private RectTransform m_SelfRectTransform;

	private RectTransform m_MainCanvasRectTransform;

	private ScoreBag m_ScoreBag;

	private Transform m_JellyBearTrans;

	public Canvas mainCanvas { get; set; }

	public Transform jellyBearTrans
	{
		get
		{
			return m_JellyBearTrans;
		}
		set
		{
			if (m_JellyBearTrans != value)
			{
				m_JellyBearTrans = value;
				if (m_JellyBearTrans != null)
				{
					m_ScoreBag = m_JellyBearTrans.parent.GetComponent<ScoreBag>();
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
		if (m_MainCamera == null || jellyBearTrans == null)
		{
			return;
		}
		if (m_ScoreBag == null || m_ScoreBag.isInvalid)
		{
			rootGo.SetActive(value: false);
			return;
		}
		Vector3 vector = m_MainCamera.WorldToScreenPoint(jellyBearTrans.position);
		float num = 0f;
		float num2 = 0f;
		Vector3 rhs = jellyBearTrans.position - m_MainCameraTransform.position;
		bool flag = Vector3.Dot(m_MainCameraTransform.forward, rhs) < 0f;
		if (vector.x > (float)Screen.width || vector.x < 0f || vector.y > (float)Screen.height || vector.y < 0f || flag)
		{
			m_OffScreenTime += Time.unscaledDeltaTime;
			int num3 = Screen.width / 2;
			int num4 = Screen.height / 2;
			float f = Mathf.Atan2(vector.y - (float)num4, vector.x - (float)num3);
			if (vector.x - (float)num3 > 0f)
			{
				num = (float)num3 - edgeBuffer;
				num2 = num * Mathf.Tan(f);
			}
			else
			{
				num = (float)(-num3) + edgeBuffer;
				num2 = num * Mathf.Tan(f);
			}
			if (num2 > (float)num4 - edgeBuffer)
			{
				num2 = (float)num4 - edgeBuffer;
				num = num2 / Mathf.Tan(f);
			}
			if (num2 < (float)(-num4) + edgeBuffer)
			{
				num2 = (float)(-Screen.height / 2) + edgeBuffer;
				num = num2 / Mathf.Tan(f);
			}
			if (flag)
			{
				num = 0f - num;
				num2 = 0f - num2;
			}
			num = num / (float)Screen.width * m_MainCanvasRectTransform.sizeDelta.x;
			num2 = num2 / (float)Screen.height * m_MainCanvasRectTransform.sizeDelta.y;
		}
		else
		{
			m_OffScreenTime = 0f;
		}
		if (m_OffScreenTime >= 0.5f)
		{
			rootGo.SetActive(value: true);
			m_SelfRectTransform.anchoredPosition = new Vector2(num, num2);
			float num5 = (0f - Mathf.Atan2(num, num2)) * 57.29578f;
			num5 -= 90f;
			arrowShadowRectTransform.eulerAngles = new Vector3(0f, 0f, num5);
			arrowRectTransform.eulerAngles = new Vector3(0f, 0f, num5);
		}
		else
		{
			rootGo.SetActive(value: false);
		}
	}

	private IEnumerator WaitAndGetCamera()
	{
		yield return new WaitForSeconds(3f);
		m_MainCamera = SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera;
		m_MainCameraTransform = m_MainCamera.GetComponent<Transform>();
	}
}
