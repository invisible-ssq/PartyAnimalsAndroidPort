#define UNITY_ASSERTIONS
using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.Assertions;

public class CameraManager : SingletonMonoBehaviour<CameraManager>, CharacterListManager.IControlGainedCharactersSortedCallbacks
{
	public interface IFirstCameraFoundCallbacks
	{
		void OnFirstCameraFound(CameraItem cameraItem);
	}

	private HashSet<IFirstCameraFoundCallbacks> m_FirstCameraFoundCallbackses = new HashSet<IFirstCameraFoundCallbacks>();

	public List<CameraItem> allCameras = new List<CameraItem>();

	private Transform m_MainCameraTransform;

	private Camera m_CurrentActiveCamera;

	public Transform mainCameraTransform
	{
		get
		{
			if (m_MainCameraTransform == null && allCameras.Count > 0 && allCameras[0] != null)
			{
				m_MainCameraTransform = allCameras[0].transform;
			}
			return m_MainCameraTransform;
		}
	}

	public Camera currentActiveCamera
	{
		get
		{
			return m_CurrentActiveCamera;
		}
		set
		{
			if (m_CurrentActiveCamera != value)
			{
				m_CurrentActiveCamera = value;
			}
		}
	}

	public void AddFirstCameraFoundCallbacks(IFirstCameraFoundCallbacks callbacks)
	{
		m_FirstCameraFoundCallbackses.Add(callbacks);
	}

	public void RemoveFirstCameraFoundCallbacks(IFirstCameraFoundCallbacks callbacks)
	{
		m_FirstCameraFoundCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		CameraItem[] array = Object.FindObjectsOfType<CameraItem>();
		Assert.AreEqual(array.Length, 1);
		CameraItem cameraItem = array[0];
		cameraItem.cameraId = 0;
		allCameras.Add(cameraItem);
		currentActiveCamera = cameraItem.unityCamera;
		foreach (IFirstCameraFoundCallbacks firstCameraFoundCallbackse in m_FirstCameraFoundCallbackses)
		{
			firstCameraFoundCallbackse.OnFirstCameraFound(cameraItem);
		}
	}

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddControlGainedCharactersSortedCallback(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveControlGainedCharactersSortedCallback(this);
		}
	}

	public void EnableAllCamaeraItem(bool enable)
	{
		for (int i = 0; i < allCameras.Count; i++)
		{
			CameraItem cameraItem = allCameras[i];
			if (cameraItem != null && cameraItem.gameObject != null)
			{
				cameraItem.gameObject.SetActive(enable);
			}
		}
	}

	public void SetAllCameraItemPosition(Vector3 pos)
	{
		for (int i = 0; i < allCameras.Count; i++)
		{
			CameraItem cameraItem = allCameras[i];
			cameraItem.transform.position = pos;
		}
	}

	void CharacterListManager.IControlGainedCharactersSortedCallbacks.OnControlGainedCharactersSorted()
	{
		for (int i = 0; i < allCameras.Count; i++)
		{
			CameraItem cameraItem = allCameras[i];
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[i];
			cameraItem.mainController = mainController;
		}
	}
}
