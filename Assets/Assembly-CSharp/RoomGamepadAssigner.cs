using System.Collections.Generic;
using I2.Loc;
using Network;
using Rewired;
using Ui;
using UnityEngine;

public class RoomGamepadAssigner : GamepadAssigner
{
	private Dictionary<ControllerTypeId, float> m_ControllerAddCalls = new Dictionary<ControllerTypeId, float>();

	private Dictionary<int, float> m_ControllerRemoveCalls = new Dictionary<int, float>();

	private GameObject m_MessageBox;

	private bool m_IsLocalPlayerCallbackAdded = false;

	private const float kCallCoolDown = 2f;

	public override void OnReset()
	{
		SingletonMonoBehaviour<GamepadManager>.singleton.SetOnlyResponseFirstPlayer(isOnlyFirstPlayer: true);
		Player player = ReInput.players.GetPlayer(0);
		if (player != null)
		{
			player.controllers.hasMouse = false;
		}
		m_ControllerAddCalls.Clear();
	}

	public override void OnDeactivate()
	{
		SingletonMonoBehaviour<GamepadManager>.singleton.SaveControllers();
		if (ReInput.isReady)
		{
			Player player = ReInput.players.GetPlayer(0);
			if (player != null)
			{
				player.controllers.hasMouse = true;
			}
		}
	}

	private bool CheckControllerAddTime(ControllerTypeId controllerAddCall, float time)
	{
		if (m_ControllerAddCalls.ContainsKey(controllerAddCall))
		{
			return time - m_ControllerAddCalls[controllerAddCall] > 2f;
		}
		return true;
	}

	private void PushControllerAddCall(ControllerTypeId controllerAddCall, float time)
	{
		if (!m_ControllerAddCalls.ContainsKey(controllerAddCall))
		{
			m_ControllerAddCalls.Add(controllerAddCall, time);
		}
		else
		{
			m_ControllerAddCalls[controllerAddCall] = time;
		}
	}

	private bool CheckControllerRemoveTime(int playerId, float time)
	{
		if (m_ControllerRemoveCalls.ContainsKey(playerId))
		{
			return time - m_ControllerRemoveCalls[playerId] > 2f;
		}
		return true;
	}

	private void PushControllerRemoveCall(int playerId, float time)
	{
		if (!m_ControllerRemoveCalls.ContainsKey(playerId))
		{
			m_ControllerRemoveCalls.Add(playerId, time);
		}
		else
		{
			m_ControllerRemoveCalls[playerId] = time;
		}
	}

	protected override void AssignJoysticksToPlayers()
	{
		if (!ReInput.isReady || !CheckAddPlayerUiValid())
		{
			return;
		}
		Player player = FindPlayerWithoutController();
		bool flag = player == null;
		Player systemPlayer = ReInput.players.SystemPlayer;
		IList<InputActionSourceData> list = null;
		if (systemPlayer.GetButtonDown("AddLocalPlayer"))
		{
			list = systemPlayer.GetCurrentInputSources("AddLocalPlayer");
		}
		IList<Joystick> joysticks = ReInput.controllers.Joysticks;
		for (int i = 0; i < joysticks.Count; i++)
		{
			Joystick joystick = joysticks[i];
			int playerId;
			bool flag2 = IsControllerAssigned(joystick, out playerId);
			if (list == null)
			{
				continue;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].controller.id == joystick.id)
				{
					if (flag2)
					{
						RequestRemovePlayer(playerId);
					}
					else if (!flag)
					{
						RequestAddPlayer(joystick.id, ScriptLocalization.MessageBox.Add_local_player_);
					}
					if (m_MessageBox != null && m_MessageBox.gameObject.activeSelf)
					{
						break;
					}
				}
			}
		}
	}

	public override void AssignNewPlayer(int playerId)
	{
		Debug.LogFormat("[RoomGamepadAssigner] Assign New Player: {0}", playerId);
		if (IsPlayerAssigned(playerId) || m_ControllerAddCalls.Count == 0)
		{
			return;
		}
		Player player = ReInput.players.GetPlayer(playerId);
		foreach (ControllerTypeId key in m_ControllerAddCalls.Keys)
		{
			if (key.type == ControllerType.Joystick)
			{
				Joystick joystick = ReInput.controllers.GetJoystick(key.id);
				AssignJoystickToPlayer(joystick, player);
				m_ControllerAddCalls.Remove(key);
				break;
			}
		}
	}

	public override void RemoveDeletingPlayer(int playerId)
	{
		Debug.LogFormat("[RoomGamepadAssigner] Remove Player {0}", playerId);
		RemoveController(playerId);
		if (m_ControllerRemoveCalls.ContainsKey(playerId))
		{
			m_ControllerRemoveCalls.Remove(playerId);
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
		if (!(m_MessageBox != null) || !m_MessageBox.gameObject.activeSelf)
		{
			RequestAddPlayer(joystickId, ScriptLocalization.MessageBox.New_controller_detected);
		}
	}

	public override void OnJoystickPreDisconnected(int joystickId)
	{
		int playerId = -1;
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i].controllers.ContainsController(ControllerType.Joystick, joystickId))
			{
				playerId = i;
				break;
			}
		}
		RequestRemovePlayer(playerId);
	}

	public override void RequestRemovePlayer(int playerId)
	{
		if (playerId == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (!CheckControllerRemoveTime(playerId, unscaledTime))
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			SingletonMonoBehaviour<OfflineManager>.singleton.RemoveLocalGamerInfo(playerId);
		}
		else
		{
			if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton == null)
			{
				Debug.LogWarning("WaitingCharacterManager not exist");
				return;
			}
			int localPlayerGamerIndex = SingletonMonoBehaviour<WaitingCharacterManager>.singleton.GetLocalPlayerGamerIndex(playerId);
			if (localPlayerGamerIndex <= 0)
			{
				Debug.LogWarning("Requested player has not sync yet.");
				return;
			}
			EventSender.SendClientToServerEvent(ServerEventId.RemoveGamer, localPlayerGamerIndex.ToString());
		}
		PushControllerRemoveCall(playerId, unscaledTime);
	}

	private void RequestAddPlayer(int joystickId, string content)
	{
		string empty = string.Empty;
		float time = Time.unscaledTime;
		ControllerTypeId controllerAddCall = new ControllerTypeId(ControllerType.Joystick, joystickId);
		if (!CheckControllerAddTime(controllerAddCall, time))
		{
			return;
		}
		int num = (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode ? 8 : SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNum);
		bool flag = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= num;
		bool flag2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count >= 4;
		if (flag && !flag2)
		{
			empty = ScriptLocalization.Tips.Lobby_is_full;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(empty);
			return;
		}
		if (!flag && flag2)
		{
			empty = ScriptLocalization.Tips.You_can_only_have_4_local_players;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(empty);
			return;
		}
		SingletonMonoBehaviour<GamepadManager>.singleton.ChangeLastSubmitControllerType(ControllerType.Joystick);
		empty = content;
		MessageBox messageBox = SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(empty, delegate(bool isOk)
		{
			if (isOk)
			{
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
				{
					Player player = FindPlayerWithoutController();
					if (player != null)
					{
						Joystick joystick = ReInput.controllers.GetJoystick(joystickId);
						if (joystick != null && SingletonMonoBehaviour<OfflineManager>.singleton.AddLocalGamerInfo(player.id))
						{
							AssignJoystickToPlayer(joystick, player);
						}
					}
				}
				else
				{
					Joystick joystick2 = ReInput.controllers.GetJoystick(joystickId);
					if (joystick2 != null && !IsControllerAssigned(joystick2, out var _))
					{
						EventSender.SendClientToServerEvent(ServerEventId.AddLocalCharacter, joystickId.ToString());
						PushControllerAddCall(controllerAddCall, time);
					}
				}
			}
		});
		m_MessageBox = messageBox.gameObject;
	}

	private bool CheckAddPlayerUiValid()
	{
		if (!DefaultSelectable.IsPopupFromButtonSupported())
		{
			return false;
		}
		if (m_MessageBox != null && m_MessageBox.gameObject.activeSelf)
		{
			return false;
		}
		return true;
	}
}
