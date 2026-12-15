using System.Collections.Generic;
using Network;
using Rewired;
using UnityEngine;

namespace Ui.JoystickEvents;

public class RoomJoystickEvents : MonoBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks
{
	private IList<Player> m_AllPlayer;

	private void Start()
	{
		m_AllPlayer = ReInput.players.Players;
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void OnDestroy()
	{
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (!base.isActiveAndEnabled || !ReInput.isReady || !DefaultSelectable.IsPopupFromButtonSupported())
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (m_AllPlayer[i].GetButtonDown("UIMoveNext"))
			{
				GamerInfo selfGamer = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfGamer(i);
				if (selfGamer != null)
				{
					EventSender.SendClientToServerEvent(ServerEventId.ToNextTeam, selfGamer.index.ToString());
				}
			}
			else if (m_AllPlayer[i].GetButtonDown("UIMovePrev"))
			{
				GamerInfo selfGamer2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfGamer(i);
				if (selfGamer2 != null)
				{
					EventSender.SendClientToServerEvent(ServerEventId.ToPrevTeam, selfGamer2.index.ToString());
				}
			}
		}
	}
}
