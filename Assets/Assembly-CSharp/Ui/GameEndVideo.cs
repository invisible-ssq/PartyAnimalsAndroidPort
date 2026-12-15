using UnityEngine;
using UnityEngine.Video;

namespace Ui;

public class GameEndVideo : MonoBehaviour
{
	public enum GameEndType
	{
		Draw,
		Victory,
		Defeat,
		GameSet
	}

	public string victorySoundId;

	public string defeatSoundId;

	public string drawSoundId;

	public MediaPlayerCtrl mediaPlayerCtrl;

	public float heightRatio = 0.2f;

	private VideoClip m_VictoryVideoClip;

	private RectTransform m_RawImageRectTransform;

	private string m_VideoClipName;

	private string m_SoundStr;

	public float mainCanvasHeight { get; set; }

	private void Start()
	{
		if (m_SoundStr != string.Empty && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(m_SoundStr);
		}
		m_RawImageRectTransform = GetComponent<RectTransform>();
		mediaPlayerCtrl.Load(m_VideoClipName + ".webm");
		Vector2 sizeDelta = m_RawImageRectTransform.sizeDelta;
		sizeDelta.y = mainCanvasHeight * heightRatio;
		sizeDelta.x = sizeDelta.y * 2.3703704f;
		m_RawImageRectTransform.sizeDelta = sizeDelta;
	}

	public void LoadVideoClip(GameEndType gameEndType)
	{
		switch (gameEndType)
		{
		case GameEndType.Draw:
			m_VideoClipName = "Draw";
			m_SoundStr = drawSoundId;
			break;
		case GameEndType.Victory:
			m_VideoClipName = "Victory";
			m_SoundStr = victorySoundId;
			break;
		case GameEndType.Defeat:
			m_VideoClipName = "Defeat";
			m_SoundStr = defeatSoundId;
			break;
		case GameEndType.GameSet:
			m_VideoClipName = "GameSet";
			m_SoundStr = string.Empty;
			break;
		}
	}
}
