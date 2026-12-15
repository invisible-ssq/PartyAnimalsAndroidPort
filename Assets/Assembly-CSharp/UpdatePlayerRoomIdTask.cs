public class UpdatePlayerRoomIdTask
{
	private string m_RoomId;

	private bool m_IsProcessing = false;

	private bool m_HasNewRoomId = false;

	public void Start(string roomId)
	{
		if (m_IsProcessing)
		{
			if (m_RoomId != roomId)
			{
				m_HasNewRoomId = true;
			}
			m_RoomId = roomId;
		}
		else
		{
			m_RoomId = roomId;
			UpdateRoomId();
		}
	}

	private void UpdateRoomId()
	{
	}
}
