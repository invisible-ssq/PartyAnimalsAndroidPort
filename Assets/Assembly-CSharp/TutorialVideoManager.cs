using System.Collections.Generic;
using DG.Tweening;
using RenderHeads.Media.AVProVideo;
using UnityEngine;

public class TutorialVideoManager : SingletonMonoBehaviour<TutorialVideoManager>
{
	public string rotateCameraVideoName;

	public string walkVideoName;

	public string runVideoName;

	public string jumpVideoName;

	public string grabVideoName;

	public string grabThrowVideoName;

	public string punchVideoName;

	public string headbuttVideoName;

	public string heavyPunchVideoName;

	public string jumpKickVideoName;

	public string pickUpWeaponVideoName;

	public string weaponAttackVideoName;

	public string dropWeaponVideoName;

	public string climbVideoName;

	public string rollVideoName;

	public string aiFightVideoName;

	public MeshRenderer[] lcdScreens;

	private List<Light> m_TvBackLights;

	public Dictionary<TutorialType, string> m_TaskToVideoDic = new Dictionary<TutorialType, string>();

	private int m_CurrentPlayingIndex;

	private MediaPlayer m_Player;

	private ApplyToMesh m_ApplyToMesh;

	private void Start()
	{
		m_TaskToVideoDic.Add(TutorialType.RotateCamera, rotateCameraVideoName);
		m_TaskToVideoDic.Add(TutorialType.Walk, walkVideoName);
		m_TaskToVideoDic.Add(TutorialType.StatusBar, runVideoName);
		m_TaskToVideoDic.Add(TutorialType.Jump, jumpVideoName);
		m_TaskToVideoDic.Add(TutorialType.Grab, grabVideoName);
		m_TaskToVideoDic.Add(TutorialType.Grab2, grabThrowVideoName);
		m_TaskToVideoDic.Add(TutorialType.Punch, punchVideoName);
		m_TaskToVideoDic.Add(TutorialType.Headbutt, headbuttVideoName);
		m_TaskToVideoDic.Add(TutorialType.HeavyPunch, heavyPunchVideoName);
		m_TaskToVideoDic.Add(TutorialType.JumpKick, jumpKickVideoName);
		m_TaskToVideoDic.Add(TutorialType.PickUpWeapon, pickUpWeaponVideoName);
		m_TaskToVideoDic.Add(TutorialType.WeaponAttack, weaponAttackVideoName);
		m_TaskToVideoDic.Add(TutorialType.DropWeapon, dropWeaponVideoName);
		m_TaskToVideoDic.Add(TutorialType.Climb, climbVideoName);
		m_TaskToVideoDic.Add(TutorialType.Roll, rollVideoName);
		m_TaskToVideoDic.Add(TutorialType.AiFight, aiFightVideoName);
		m_Player = base.gameObject.AddComponent<MediaPlayer>();
		m_ApplyToMesh = base.gameObject.AddComponent<ApplyToMesh>();
		m_Player.m_AutoOpen = false;
		m_Player.m_Loop = true;
		m_Player.Events.AddListener(OnMediaPlayerEventsCallback);
		m_ApplyToMesh.Player = m_Player;
		m_TvBackLights = new List<Light>();
		for (int i = 0; i < lcdScreens.Length; i++)
		{
			Light component = lcdScreens[i].transform.GetChild(0).GetComponent<Light>();
			m_TvBackLights.Add(component);
			component.intensity = 0f;
		}
	}

	public void PlayVideo(TutorialType tutorialType)
	{
		Debug.Log($"[TutorialVideoManager] PlayVideo tutorialType:{tutorialType}");
		if (!m_TaskToVideoDic.ContainsKey(tutorialType))
		{
			return;
		}
		int roomIndex = SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentLevel - 1;
		if (m_CurrentPlayingIndex != roomIndex)
		{
			m_TvBackLights[m_CurrentPlayingIndex].DOIntensity(0f, 1f);
			lcdScreens[m_CurrentPlayingIndex].GetComponent<Renderer>().material.DOColor(Color.black, 1f).onComplete = delegate
			{
				LoadVideoImple(tutorialType, roomIndex);
			};
		}
		else
		{
			LoadVideoImple(tutorialType, roomIndex);
		}
	}

	private void LoadVideoImple(TutorialType tutorialType, int roomIndex)
	{
		m_CurrentPlayingIndex = roomIndex;
		m_ApplyToMesh.MeshRenderer = lcdScreens[m_CurrentPlayingIndex];
		m_Player.OpenVideoFromFile(MediaPlayer.FileLocation.RelativeToStreamingAssetsFolder, m_TaskToVideoDic[tutorialType]);
		m_Player.Play();
		lcdScreens[m_CurrentPlayingIndex].material.color = Color.black;
	}

	private void OnVideoFirstFrameReady()
	{
		lcdScreens[m_CurrentPlayingIndex].material.DOColor(Color.white, 1f);
		m_TvBackLights[m_CurrentPlayingIndex].intensity = 0f;
		m_TvBackLights[m_CurrentPlayingIndex].DOIntensity(10f, 1f);
	}

	private void OnMediaPlayerEventsCallback(MediaPlayer mediaPlayer, RenderHeads.Media.AVProVideo.MediaPlayerEvent.EventType eventType, ErrorCode errorCode)
	{
		if (eventType == RenderHeads.Media.AVProVideo.MediaPlayerEvent.EventType.FirstFrameReady)
		{
			lcdScreens[m_CurrentPlayingIndex].material.DOColor(Color.white, 1f);
			m_TvBackLights[m_CurrentPlayingIndex].intensity = 0f;
			m_TvBackLights[m_CurrentPlayingIndex].DOIntensity(10f, 1f);
		}
	}
}
