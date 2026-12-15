using System;
using System.Collections;
using Character;
using UnityEngine;
using UnityEngine.UI;

public class CamHolderRotator : MonoBehaviour
{
	public enum DebugState
	{
		Standard,
		Free,
		Normal
	}

	public Vector3 defaultRotation = new Vector3(35f, 180f, 0f);

	[Range(0f, 360f)]
	public float minRotationY;

	[Range(0f, 360f)]
	public float maxRotationY;

	public float overviewRotateSpeed = 60f;

	private float m_LerpSpeed = 0.1f;

	private CamTargetManager m_CamTargetManager;

	private Camera m_MainCamera;

	private Transform m_CamHolderTrans;

	private Transform m_MainCamTrans;

	private Transform m_CamHolderTargetTrans;

	private Transform m_MainCamTargetTrans;

	private Vector3 m_CamHolderTargetForwardDir;

	private Vector3 m_CameraTargetPos;

	private float m_RightStickHorizontal = 0f;

	private float m_RightStickVertical = 0f;

	public bool enableMouseRotate = true;

	public bool requirePressMouse = false;

	private float m_LastFrameRotateDelta;

	private Vector3 m_PlaceHolderPos;

	private Quaternion m_OrigRot;

	private float m_OrigFov;

	private Vector3 m_OrigCamPos;

	private Quaternion m_OrigCamRot;

	private Text m_DebugModeText;

	private Text m_SpeedText;

	private Text m_OverviewText;

	[MinMax(0, 150)]
	public Vector2 fovRange;

	private float m_DefaultHeight;

	private float m_Sprint = 1f;

	private float m_SpeedLevel = 1f;

	private DebugState m_CurrentDebugState = DebugState.Normal;

	private bool m_IsDebugEnabled;

	private IEnumerator m_LerpFov;

	private bool m_DebugModeTextLoading = false;

	private bool m_DebugModeTextLoaded = false;

	private bool m_RotationEnabled
	{
		get
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isTutorialMode)
			{
				return true;
			}
			return SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig != null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig.isAutoRotateCamera;
		}
	}

	public bool forceRotationEnabled { get; set; }

	public bool isRotating => m_RightStickHorizontal != 0f || m_RightStickVertical != 0f;

	public DebugState currentDebugState
	{
		get
		{
			return m_CurrentDebugState;
		}
		private set
		{
			if (currentDebugState == value)
			{
				return;
			}
			if (currentDebugState == DebugState.Normal)
			{
				m_CamHolderTargetTrans.rotation = m_CamHolderTrans.rotation;
				m_MainCamTargetTrans.localPosition = m_MainCamTrans.localPosition;
			}
			if (currentDebugState == DebugState.Free)
			{
				m_CamTargetManager.enabled = true;
			}
			if (value == DebugState.Normal)
			{
				foreach (MainController allControlledCharacter in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
				{
					allControlledCharacter.isLocalInputEnable = true;
				}
				ResetCamera();
				m_CamTargetManager.isOverviewPaused = false;
			}
			else
			{
				m_MainCamTargetTrans.localPosition = m_MainCamTrans.localPosition;
				switch (value)
				{
				case DebugState.Standard:
					m_CamTargetManager.isOverviewPaused = true;
					break;
				case DebugState.Free:
					m_CamTargetManager.enabled = false;
					break;
				default:
					throw new ArgumentOutOfRangeException("value", value, null);
				}
				LookAtCharacter();
				foreach (MainController allControlledCharacter2 in SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters)
				{
					allControlledCharacter2.isLocalInputEnable = false;
				}
			}
			m_CurrentDebugState = value;
			UpdateText();
		}
	}

	private void Awake()
	{
		m_IsDebugEnabled = HelperUtil.IsRedPillExist();
		m_CamHolderTrans = base.transform;
		m_CamHolderTargetTrans = new GameObject("CamHolderLeader").transform;
		m_MainCamTargetTrans = new GameObject("MainCamLeader").transform;
	}

	private void Start()
	{
		m_CamTargetManager = GetComponent<CamTargetManager>();
		m_MainCamera = Camera.main;
		m_MainCamTrans = m_MainCamera.transform;
		m_OrigRot = Quaternion.Euler(defaultRotation);
		m_OrigFov = m_MainCamera.fieldOfView;
		m_OrigCamPos = m_MainCamTrans.localPosition;
		m_OrigCamRot = m_MainCamTrans.localRotation;
		m_CamHolderTargetTrans.rotation = Quaternion.Euler(defaultRotation);
		m_MainCamTargetTrans.SetParent(m_CamHolderTrans.GetChild(0));
		m_MainCamTargetTrans.localPosition = m_MainCamTrans.localPosition;
		m_MainCamTargetTrans.rotation = m_MainCamTrans.rotation;
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			enableMouseRotate = true;
		}
	}

	private void Update()
	{
		if (KMInput.GetKey(KeyCode.LeftControl) && KMInput.GetKeyDown(KeyCode.R))
		{
			requirePressMouse = !requirePressMouse;
		}
	}

	private void LateUpdate()
	{
		m_CamHolderTrans.rotation = Quaternion.Lerp(m_CamHolderTrans.rotation, m_CamHolderTargetTrans.rotation, m_LerpSpeed);
		if (m_CamTargetManager.isInLobbyTransition)
		{
			return;
		}
		m_RightStickHorizontal = RecreateInput.GetAxis(35);
		m_RightStickVertical = RecreateInput.GetAxis(36);
		if (!m_IsDebugEnabled)
		{
			if (forceRotationEnabled || m_RotationEnabled)
			{
				RotateCamera();
			}
		}
		else
		{
			if (HelperUtil.IsRedPillExist() && (KMInput.GetKey(KeyCode.RightAlt) || (RecreateInput.GetButton(52) && RecreateInput.GetButton(53))) && (KMInput.GetKeyDown(KeyCode.P) || RecreateInput.GetButtonDown(41)))
			{
				currentDebugState = ((currentDebugState != DebugState.Normal) ? DebugState.Normal : DebugState.Standard);
			}
			switch (currentDebugState)
			{
			case DebugState.Normal:
				if (forceRotationEnabled || m_RotationEnabled)
				{
					RotateCamera();
				}
				break;
			case DebugState.Standard:
				DollyZoom();
				ZoomCamera();
				RotateCamHolderWithMouse();
				FreeRotateCamera();
				if (RecreateInput.GetButtonDown(42))
				{
					currentDebugState = DebugState.Free;
				}
				if (RecreateInput.GetButtonDown(54))
				{
					m_CamTargetManager.isOverviewPaused = !m_CamTargetManager.isOverviewPaused;
					m_MainCamTargetTrans.localPosition = (m_CamTargetManager.isOverviewPaused ? m_MainCamTrans.localPosition : m_OrigCamPos);
					m_OverviewText.color = new Color(m_OverviewText.color.r, m_OverviewText.color.g, m_OverviewText.color.b, 1f);
					m_OverviewText.text = "Overview: " + (m_CamTargetManager.isOverviewPaused ? "Off" : "On");
				}
				break;
			case DebugState.Free:
				DollyZoom();
				FreeFlying();
				RotateMainCamWithMouse();
				if (RecreateInput.GetButtonDown(42))
				{
					currentDebugState = DebugState.Standard;
				}
				if (RecreateInput.GetButtonDown(44))
				{
					LookAtCharacter();
				}
				break;
			}
			if (RecreateInput.GetButtonDown(43) && currentDebugState != DebugState.Normal)
			{
				ResetCamera();
			}
			if (m_CamTargetManager.isOverviewPaused || currentDebugState == DebugState.Free)
			{
				m_MainCamTrans.localPosition = Vector3.Lerp(m_MainCamTrans.localPosition, m_MainCamTargetTrans.localPosition, 0.1f);
			}
			m_MainCamTrans.rotation = Quaternion.Lerp(m_MainCamTrans.rotation, m_MainCamTargetTrans.rotation, 0.1f);
			if (currentDebugState != DebugState.Normal)
			{
				if (RecreateInput.GetButtonDown(51) || KMInput.mouseScrollDelta.y < -0.5f)
				{
					if (m_SpeedLevel > 0.3f)
					{
						m_SpeedLevel /= 2f;
						m_SpeedText.color = new Color(m_SpeedText.color.r, m_SpeedText.color.g, m_SpeedText.color.b, 1f);
						m_SpeedText.text = "Speed level: " + m_SpeedLevel + "x";
					}
				}
				else if ((RecreateInput.GetButtonDown(50) || KMInput.mouseScrollDelta.y > 0.5f) && m_SpeedLevel < 4f)
				{
					m_SpeedLevel *= 2f;
					m_SpeedText.color = new Color(m_SpeedText.color.r, m_SpeedText.color.g, m_SpeedText.color.b, 1f);
					m_SpeedText.text = "Speed level: " + m_SpeedLevel + "x";
				}
				if (RecreateInput.GetButton(37))
				{
					m_Sprint = 3f;
				}
				else
				{
					m_Sprint = 1f;
				}
			}
		}
		if (m_DebugModeText != null)
		{
			m_DebugModeText.color = new Color(m_DebugModeText.color.r, m_DebugModeText.color.g, m_DebugModeText.color.b, m_DebugModeText.color.a - Time.deltaTime / 2f);
			m_SpeedText.color = new Color(m_SpeedText.color.r, m_SpeedText.color.g, m_SpeedText.color.b, m_SpeedText.color.a - Time.deltaTime / 2f);
			m_OverviewText.color = new Color(m_OverviewText.color.r, m_OverviewText.color.g, m_OverviewText.color.b, m_OverviewText.color.a - Time.deltaTime / 2f);
		}
	}

	private void RotateCamera()
	{
		RotateCameraWithMouse();
		float num = ((m_CamTargetManager.observing.Count == 1) ? 120f : overviewRotateSpeed);
		m_CamHolderTargetTrans.Rotate(Vector3.up, m_RightStickHorizontal * Time.deltaTime * num, Space.World);
		Vector3 eulerAngles = m_CamHolderTargetTrans.eulerAngles;
		eulerAngles.y = ClampRotation(eulerAngles.y, minRotationY, maxRotationY);
		m_CamHolderTargetTrans.eulerAngles = eulerAngles;
	}

	private void RotateCameraWithMouse()
	{
		if (!enableMouseRotate || (requirePressMouse && !RecreateInput.GetButtonTimedPress(79, 0.1f)))
		{
			return;
		}
		float axis = RecreateInput.GetAxis(78);
		m_CamHolderTargetTrans.eulerAngles += new Vector3(0f, axis, 0f);
		m_LastFrameRotateDelta = axis;
		if (axis != 0f)
		{
			if (m_LastFrameRotateDelta == 0f)
			{
				m_CamHolderTargetTrans.rotation = m_CamHolderTrans.rotation;
			}
			m_CamHolderTrans.rotation = m_CamHolderTargetTrans.rotation;
		}
	}

	private float ClampRotation(float yRot, float min, float max)
	{
		if (min > max && (yRot > min || yRot < max))
		{
			return yRot;
		}
		if (yRot > max || yRot < min)
		{
			if (max % 360f == 0f)
			{
				max = ((yRot > 180f) ? 360 : 0);
			}
			if (min % 360f == 0f)
			{
				min = ((yRot > 180f) ? 360 : 0);
			}
			return (Mathf.Abs(yRot - max) < Mathf.Abs(yRot - min)) ? max : min;
		}
		return yRot;
	}

	private void FreeRotateCamera()
	{
		if (RecreateInput.GetAnyButton() || m_RightStickHorizontal != 0f || m_RightStickVertical != 0f)
		{
			float num = ((m_CamTargetManager.observing.Count == 1) ? 120f : overviewRotateSpeed);
			if (RecreateInput.GetButton(48))
			{
				m_CamHolderTargetTrans.Rotate(Vector3.up, -1f * m_SpeedLevel * m_Sprint * Time.deltaTime * num, Space.World);
			}
			else if (RecreateInput.GetButton(49))
			{
				m_CamHolderTargetTrans.Rotate(Vector3.up, 1f * m_SpeedLevel * m_Sprint * Time.deltaTime * num, Space.World);
			}
			if (!KMInput.GetKey(KeyCode.Q) && !KMInput.GetKey(KeyCode.E))
			{
				m_CamHolderTargetTrans.Rotate(Vector3.up, m_RightStickHorizontal * m_SpeedLevel * m_Sprint * Time.deltaTime * num, Space.World);
			}
			m_CamHolderTargetTrans.Rotate(Vector3.left, m_RightStickVertical * m_SpeedLevel * m_Sprint / 2f * Time.deltaTime * num);
		}
	}

	private void ZoomCamera()
	{
		if (!m_CamTargetManager.isOverviewPaused)
		{
			return;
		}
		float axis = RecreateInput.GetAxis(34);
		if (axis != 0f)
		{
			float magnitude = (m_MainCamTargetTrans.position - m_CamHolderTrans.position).magnitude;
			if (!(magnitude < 2f) || !(axis > 0f))
			{
				m_MainCamTargetTrans.position += m_MainCamTrans.forward * axis / 10f * (m_SpeedLevel * m_Sprint);
			}
		}
	}

	private void DollyZoom()
	{
		if (RecreateInput.GetButton(51) || RecreateInput.GetAxis(34) != 0f)
		{
			return;
		}
		Vector3 vector;
		if (RecreateInput.GetButton(38) && !RecreateInput.GetButton(39))
		{
			vector = m_MainCamTrans.position + m_MainCamTrans.forward * (Time.deltaTime * 5f * m_SpeedLevel);
			if (m_LerpFov != null)
			{
				StopCoroutine(m_LerpFov);
				m_LerpFov = null;
			}
		}
		else
		{
			if (!RecreateInput.GetButton(39) || RecreateInput.GetButton(38))
			{
				float num = Vector3.Distance(m_MainCamTrans.position, m_CamHolderTrans.position);
				m_DefaultHeight = 2f * num * Mathf.Tan(m_MainCamera.fieldOfView * 0.5f * ((float)Math.PI / 180f));
				return;
			}
			vector = m_MainCamTrans.position - m_MainCamTrans.forward * (Time.deltaTime * 5f * m_SpeedLevel);
			if (m_LerpFov != null)
			{
				StopCoroutine(m_LerpFov);
				m_LerpFov = null;
			}
		}
		float distance = Vector3.Distance(vector, m_CamHolderTrans.position);
		float num2 = FOVForHeightAndDistance(m_DefaultHeight, distance);
		if (num2 >= fovRange.x && num2 <= fovRange.y)
		{
			m_MainCamera.fieldOfView = num2;
			m_MainCamTargetTrans.position += vector - m_MainCamTrans.position;
			m_MainCamTrans.position = m_MainCamTargetTrans.position;
		}
	}

	private float FOVForHeightAndDistance(float height, float distance)
	{
		return 2f * Mathf.Atan(height * 0.5f / distance) * 57.29578f;
	}

	private void FreeFlying()
	{
		float axis = RecreateInput.GetAxis(33);
		float axis2 = RecreateInput.GetAxis(34);
		m_MainCamTargetTrans.position += m_MainCamTrans.right * (Time.deltaTime * axis * 5f * m_SpeedLevel * m_Sprint) + m_MainCamTrans.forward * (Time.deltaTime * axis2 * 5f * m_Sprint * m_SpeedLevel);
		Vector3 eulerAngles = m_MainCamTargetTrans.eulerAngles;
		if (!RecreateInput.GetButton(45) && !RecreateInput.GetButton(46))
		{
			m_MainCamTargetTrans.rotation = Quaternion.Euler(new Vector3((0f - m_RightStickVertical) * m_SpeedLevel * m_Sprint + eulerAngles.x, m_RightStickHorizontal * m_SpeedLevel * m_Sprint + eulerAngles.y, eulerAngles.z));
		}
		if (RecreateInput.GetButton(45))
		{
			m_MainCamTargetTrans.position += new Vector3(0f, Time.deltaTime * 5f * m_SpeedLevel * m_Sprint, 0f);
		}
		if (RecreateInput.GetButton(46))
		{
			m_MainCamTargetTrans.position -= new Vector3(0f, Time.deltaTime * 5f * m_SpeedLevel * m_Sprint, 0f);
		}
	}

	private void RotateMainCamWithMouse()
	{
		Vector3 zero = Vector3.zero;
		if (KMInput.GetKey(KeyCode.Mouse0))
		{
			zero.y += KMInput.GetAxis("Mouse X");
			zero.x -= KMInput.GetAxis("Mouse Y");
		}
		Vector3 eulerAngles = m_MainCamTargetTrans.eulerAngles;
		m_MainCamTargetTrans.rotation = Quaternion.Euler(new Vector3(zero.x * 2f + eulerAngles.x, zero.y * 2f + eulerAngles.y, eulerAngles.z));
	}

	private void RotateCamHolderWithMouse()
	{
		Vector3 zero = Vector3.zero;
		if (KMInput.GetKey(KeyCode.Mouse0))
		{
			zero.y += KMInput.GetAxis("Mouse X");
			zero.x -= KMInput.GetAxis("Mouse Y");
		}
		Vector3 eulerAngles = m_CamHolderTargetTrans.eulerAngles;
		m_CamHolderTargetTrans.rotation = Quaternion.Euler(new Vector3(zero.x * 2f + eulerAngles.x, zero.y * 2f + eulerAngles.y, eulerAngles.z));
	}

	private void LookAtCharacter()
	{
		Vector3 position = m_MainCamTargetTrans.position;
		Quaternion rotation = m_MainCamTrans.rotation;
		Quaternion rotation2 = Quaternion.LookRotation(m_CamHolderTrans.position - position);
		m_CamHolderTrans.rotation = rotation2;
		m_CamHolderTargetTrans.rotation = rotation2;
		m_MainCamTargetTrans.position = position;
		m_MainCamTrans.position = position;
		m_MainCamTrans.rotation = rotation;
		m_MainCamTargetTrans.localRotation = Quaternion.identity;
	}

	private void ResetCamera()
	{
		if (m_LerpFov == null)
		{
			m_LerpFov = LerpBackFov();
		}
		StartCoroutine(m_LerpFov);
		m_CamHolderTargetTrans.rotation = m_OrigRot;
		m_MainCamTargetTrans.localRotation = m_OrigCamRot;
		m_MainCamTargetTrans.localPosition = m_OrigCamPos;
	}

	private IEnumerator LerpBackFov()
	{
		while (Mathf.Abs(m_MainCamera.fieldOfView - m_OrigFov) > 0.001f)
		{
			m_MainCamera.fieldOfView = Mathf.Lerp(m_MainCamera.fieldOfView, m_OrigFov, 0.1f);
			yield return null;
		}
	}

	private void UpdateText()
	{
		if (m_DebugModeTextLoading && !m_DebugModeTextLoaded)
		{
			return;
		}
		if (m_DebugModeText == null)
		{
			m_DebugModeTextLoading = true;
			StartCoroutine(SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("mapui", "CamDebugMode", "CamDebugModeText", null, delegate(GameObject go)
			{
				m_DebugModeText = go.transform.GetChild(0).GetComponent<Text>();
				m_SpeedText = go.transform.GetChild(1).GetComponent<Text>();
				m_OverviewText = go.transform.GetChild(2).GetComponent<Text>();
				m_DebugModeText.color = new Color(m_DebugModeText.color.r, m_DebugModeText.color.g, m_DebugModeText.color.b, 1f);
				m_DebugModeText.text = currentDebugState.ToString() + " Mode";
				m_DebugModeTextLoading = false;
				m_DebugModeTextLoaded = true;
			}));
		}
		else
		{
			m_DebugModeText.color = new Color(m_DebugModeText.color.r, m_DebugModeText.color.g, m_DebugModeText.color.b, 1f);
			m_DebugModeText.text = currentDebugState.ToString() + " Mode";
		}
	}
}
