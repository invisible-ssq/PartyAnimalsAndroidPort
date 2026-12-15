using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class PlayAgain : MonoBehaviour
{
	private Text m_LabelText;

	public Text m_CountdownLabel;

	private float m_StartTime;

	private int m_LastTime;

	private const string kBackToRoomStr = "BACK TO ROOM";

	private const string kNextGameStr = "NEXT GAME";

	public int countdown { get; set; }

	private void Start()
	{
		m_StartTime = Time.time;
		m_LastTime = countdown;
		if (m_CountdownLabel != null)
		{
			m_CountdownLabel.text = countdown.ToString();
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			if (!SingletonMonoBehaviour<MapsLoopController>.singleton.IsMapIndexValid(SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex))
			{
			}
		}
		else
		{
			if (!(SingletonMonoBehaviour<NetworkInfoManager>.singleton != null))
			{
				return;
			}
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				if (!SingletonMonoBehaviour<MapsLoopController>.singleton.IsMapIndexValid(SingletonMonoBehaviour<MapsLoopController>.singleton.sceneIndex))
				{
				}
			}
			else if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType != NetworkInfoManager.NetworkType.MatchMode)
			{
			}
		}
	}

	private void Update()
	{
		float num = Time.time - m_StartTime;
		int value = Mathf.CeilToInt((float)countdown - num);
		value = Mathf.Clamp(value, 0, countdown);
		if (value != m_LastTime)
		{
			if (m_CountdownLabel != null)
			{
				m_CountdownLabel.text = value.ToString();
			}
			m_LastTime = value;
		}
	}
}
