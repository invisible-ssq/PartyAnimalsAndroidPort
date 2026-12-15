using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class TutorialLightController : MonoBehaviour
{
	public string lightSound;

	public List<GameObject> roomLights;

	private int m_LastFrameInRoom;

	private float m_CheckCd = 0.5f;

	public float flashDuration;

	public AnimationCurve flashCurve;

	private TutorialLevelManager m_LevelManager;

	private TutorialVideoManager m_VideoManager;

	private Dictionary<Light, float> m_LightOrigIntensityDic = new Dictionary<Light, float>();

	private Dictionary<int, List<Light>> m_RoomLightsDic = new Dictionary<int, List<Light>>();

	private Dictionary<int, List<ReflectionProbe>> m_RoomReflectionProbeDic = new Dictionary<int, List<ReflectionProbe>>();

	private void Start()
	{
		for (int i = 0; i < roomLights.Count; i++)
		{
			List<Light> list = new List<Light>();
			List<ReflectionProbe> list2 = new List<ReflectionProbe>();
			Light[] componentsInChildren = roomLights[i].transform.GetComponentsInChildren<Light>();
			foreach (Light light in componentsInChildren)
			{
				list.Add(light);
				m_LightOrigIntensityDic.Add(light, light.intensity);
			}
			ReflectionProbe[] componentsInChildren2 = roomLights[i].transform.GetComponentsInChildren<ReflectionProbe>();
			foreach (ReflectionProbe item in componentsInChildren2)
			{
				list2.Add(item);
			}
			m_RoomLightsDic.Add(i, list);
			m_RoomReflectionProbeDic.Add(i, list2);
		}
		m_LevelManager = SingletonMonoBehaviour<TutorialLevelManager>.singleton;
		m_VideoManager = SingletonMonoBehaviour<TutorialVideoManager>.singleton;
	}

	private void Update()
	{
		if (m_LastFrameInRoom != m_LevelManager.currentInRoom)
		{
			if (m_CheckCd > 0f)
			{
				m_CheckCd -= Time.unscaledDeltaTime;
				return;
			}
			CheckLights();
			m_CheckCd = 0.5f;
		}
		m_LastFrameInRoom = m_LevelManager.currentInRoom;
	}

	private void CheckLights()
	{
		Debug.LogFormat("[TutorialLightController]Room{0} lights turned on", m_LevelManager.currentInRoom);
		for (int i = 0; i < roomLights.Count; i++)
		{
			if (i == m_LevelManager.currentInRoom - 1)
			{
				TurnOnLightsInRoom(i);
			}
			else
			{
				TurnOffLightsInRoom(i);
			}
		}
	}

	private void TurnOnLightsInRoom(int roomIndex)
	{
		if (lightSound != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<TutorialLevelManager>.singleton != null)
		{
			MainController tutorialCharacter = SingletonMonoBehaviour<TutorialLevelManager>.singleton.GetTutorialCharacter();
			if (tutorialCharacter != null && tutorialCharacter.characterSoundManager != null)
			{
				Rigidbody chestRigidbody = tutorialCharacter.chestRigidbody;
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(lightSound, chestRigidbody.transform, chestRigidbody);
			}
		}
		foreach (Light item in m_RoomLightsDic[roomIndex])
		{
			StartCoroutine(FlashLight(item, m_LightOrigIntensityDic[item]));
		}
		foreach (ReflectionProbe item2 in m_RoomReflectionProbeDic[roomIndex])
		{
			item2.intensity = 1.2f;
		}
	}

	private void TurnOffLightsInRoom(int roomIndex)
	{
		foreach (Light item in m_RoomLightsDic[roomIndex])
		{
			item.intensity = 0f;
		}
		foreach (ReflectionProbe item2 in m_RoomReflectionProbeDic[roomIndex])
		{
			item2.intensity = 1f;
		}
	}

	private IEnumerator FlashLight(Light light, float maxIntensity)
	{
		float progress = 0f;
		while (progress < flashDuration)
		{
			progress += Time.deltaTime;
			light.intensity = maxIntensity * flashCurve.Evaluate(progress / flashDuration);
			yield return null;
		}
	}
}
