using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using UnityEngine;

public class SteamTrainSoundTrigger : MonoBehaviour
{
	public enum TrainType
	{
		Team1,
		Team2
	}

	public TrainType trainType;

	public string steamTrainSound;

	private TrainBrakeSystem m_TrainBrakeSystem;

	private bool m_SteamTrainSoundCreate;

	private EventInstance m_SteamTrainSoundInstance;

	public bool isBraking
	{
		get
		{
			if (m_TrainBrakeSystem != null)
			{
				return m_TrainBrakeSystem.isBraking;
			}
			return false;
		}
	}

	private void Start()
	{
		List<TrainBrakeSystem> list = Object.FindObjectsOfType<TrainBrakeSystem>().ToList();
		m_TrainBrakeSystem = list.Find((TrainBrakeSystem x) => x.teamIndex == (int)(trainType + 1));
		if (m_TrainBrakeSystem != null && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (steamTrainSound != "")
			{
				m_SteamTrainSoundCreate = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(steamTrainSound, out m_SteamTrainSoundInstance);
			}
			if (m_SteamTrainSoundCreate)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(m_SteamTrainSoundInstance, base.transform, null);
			}
		}
	}

	private void Update()
	{
		UpdateBrakingStatus(m_TrainBrakeSystem.isBraking);
	}

	private void OnDestroy()
	{
		if (m_SteamTrainSoundCreate && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_SteamTrainSoundInstance, release: true);
		}
	}

	public void UpdateBrakingStatus(bool isBrakingTrain)
	{
		if (m_TrainBrakeSystem != null && SingletonMonoBehaviour<SoundManager>.singleton != null && m_SteamTrainSoundCreate)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(m_SteamTrainSoundInstance, "TrainSpeed", isBrakingTrain ? 1 : 0);
		}
	}
}
