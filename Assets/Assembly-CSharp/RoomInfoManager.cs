using System.Collections.Generic;
using UnityEngine;

public class RoomInfoManager : SingletonMonoBehaviour<RoomInfoManager>
{
	public interface IRoomNameChangedCallbacks
	{
		void OnRoomNameChanged(string oldName, string newName);
	}

	public string roomId = string.Empty;

	private string m_RoomName;

	private HashSet<IRoomNameChangedCallbacks> m_RoomNameChangedCallbackses = new HashSet<IRoomNameChangedCallbacks>();

	public string roomName
	{
		get
		{
			return m_RoomName;
		}
		set
		{
			if (!(m_RoomName != value))
			{
				return;
			}
			string text = m_RoomName;
			m_RoomName = value;
			foreach (IRoomNameChangedCallbacks roomNameChangedCallbackse in m_RoomNameChangedCallbackses)
			{
				roomNameChangedCallbackse.OnRoomNameChanged(text, m_RoomName);
			}
			Debug.LogFormat("[RoomInfoManager] Room Name Change oldName: {0}, newName: {1}", text, m_RoomName);
		}
	}

	public int currentSelectIndexInRoom { get; set; }

	public void AddRoomNameChangeCallback(IRoomNameChangedCallbacks callbacks)
	{
		m_RoomNameChangedCallbackses.Add(callbacks);
	}

	public void RemoveRoomNameChangeCallback(IRoomNameChangedCallbacks callbacks)
	{
		m_RoomNameChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		Debug.LogFormat("[RoomInfoManager] Awake");
	}
}
