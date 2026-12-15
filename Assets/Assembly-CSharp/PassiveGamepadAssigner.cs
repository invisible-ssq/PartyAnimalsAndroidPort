using System.Collections.Generic;
using Rewired;
using UnityEngine;

public class PassiveGamepadAssigner : GamepadAssigner
{
	private List<int> m_PreviousControllerIds = new List<int>();

	public override void OnReset()
	{
		SingletonMonoBehaviour<GamepadManager>.singleton.SetOnlyResponseFirstPlayer(isOnlyFirstPlayer: false);
		m_PreviousControllerIds = SingletonMonoBehaviour<GamepadManager>.singleton.GetSavedControllers(m_PreviousControllerIds);
		if (!(SingletonMonoBehaviour<GamerInfoManager>.singleton != null) || SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo == null)
		{
			return;
		}
		foreach (GamerInfo item in SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo)
		{
			if (item != null && item.localId > 0)
			{
				AssignNewPlayer(item.localId);
			}
		}
	}

	public override void AssignNewPlayer(int playerId)
	{
		Debug.LogFormat("[PassiveGamepadAssigner] Assign New Player: {0}", playerId);
		if (playerId == 0 || m_PreviousControllerIds == null || m_PreviousControllerIds.Count <= playerId)
		{
			return;
		}
		if (IsPlayerAssigned(playerId))
		{
			Debug.LogFormat("[PassiveGamepadAssigner] Player {0} Is already assigned", playerId);
			return;
		}
		int num = m_PreviousControllerIds[playerId];
		Debug.LogFormat("[PassiveGamepadAssigner] Previous controllerId {0} of Player {1}", num, playerId);
		if (num >= 0)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			Joystick joystick = ReInput.controllers.GetJoystick(num);
			if (joystick != null)
			{
				AssignJoystickToPlayer(joystick, player);
			}
		}
	}

	public override void OnJoystickConnected(int joystickId)
	{
		Joystick joystick = ReInput.controllers.GetJoystick(joystickId);
		AssignJoystickToPlayer(joystick, ReInput.players.GetSystemPlayer());
		Player player = FindPlayerWithoutController();
		if (GetAssignedPlayerCount() < SingletonMonoBehaviour<GamepadManager>.singleton.localCharacterNum)
		{
			AssignJoystickToPlayer(joystick, player);
			return;
		}
		Player firstPlayer = SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstPlayer();
		AssignJoystickToPlayer(joystick, firstPlayer);
	}

	public override void RemoveDeletingPlayer(int playerId)
	{
		if (playerId >= ReInput.players.playerCount)
		{
			Debug.LogWarning("Deleting out bound player, cancel removing");
		}
		else
		{
			RemoveController(playerId);
		}
	}
}
