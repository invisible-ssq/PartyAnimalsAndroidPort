using System.Collections.Generic;
using Rewired;
using UnityEngine;

public abstract class GamepadAssigner
{
	private IList<Joystick> m_JoystickToDelete = new List<Joystick>();

	public virtual void OnReset()
	{
	}

	public virtual void OnDeactivate()
	{
	}

	public void AssignSystemPlayer()
	{
		if (!ReInput.isReady)
		{
			Debug.LogError("Rewired not ready");
		}
		else if (ReInput.controllers.joystickCount > 0)
		{
			IList<Joystick> joysticks = ReInput.controllers.Joysticks;
			Player systemPlayer = ReInput.players.GetSystemPlayer();
			for (int i = 0; i < joysticks.Count; i++)
			{
				AssignJoystickToPlayer(joysticks[i], systemPlayer);
			}
		}
	}

	protected void AssignFreeControllersToFirstPlayer()
	{
		Player firstPlayer = SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstPlayer();
		IList<Joystick> joysticks = ReInput.controllers.Joysticks;
		for (int i = 0; i < joysticks.Count; i++)
		{
			if (!IsControllerAssigned(joysticks[i], out var _))
			{
				AssignJoystickToPlayer(joysticks[i], firstPlayer);
			}
		}
	}

	public void AssignActiveControllersToPlayers()
	{
		AssignJoysticksToPlayers();
	}

	public int GetAssignedPlayerCount()
	{
		int num = 0;
		for (int i = 0; i < ReInput.players.playerCount; i++)
		{
			if (IsPlayerAssigned(i))
			{
				num++;
			}
		}
		return num;
	}

	protected virtual void AssignJoysticksToPlayers()
	{
	}

	public virtual void OnJoystickConnected(int joystickId)
	{
		Joystick joystick = ReInput.controllers.GetJoystick(joystickId);
		AssignJoystickToPlayer(joystick, ReInput.players.GetSystemPlayer());
		Player firstPlayer = SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstPlayer();
		AssignJoystickToPlayer(joystick, firstPlayer);
	}

	public virtual void OnJoystickPreDisconnected(int controllerControllerId)
	{
	}

	public virtual void OnJoystickDisconnected(int joystickId)
	{
	}

	public virtual void AssignNewPlayer(int playerId)
	{
	}

	public virtual void RemoveDeletingPlayer(int playerId)
	{
	}

	protected void AssignJoystickToPlayer(Joystick joystick, Player player)
	{
		if (player.id != 0)
		{
			Player firstPlayer = SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstPlayer();
			firstPlayer.controllers.RemoveController(joystick);
		}
		player.controllers.AddController(joystick, removeFromOtherPlayers: false);
		SingletonMonoBehaviour<GamepadManager>.singleton.OnControllerAdded(player, joystick);
		SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SetJoystickMapToPlayer(player, joystick);
	}

	protected Player FindPlayerWithoutController()
	{
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (player.controllers.joystickCount <= 0 && !player.controllers.hasKeyboard)
			{
				return player;
			}
		}
		return null;
	}

	public bool IsPlayerAssigned(int playerId)
	{
		if (playerId == 0)
		{
			return true;
		}
		IList<Player> players = ReInput.players.Players;
		if (playerId < players.Count && (players[playerId].controllers.hasKeyboard || players[playerId].controllers.joystickCount > 0))
		{
			return true;
		}
		return false;
	}

	protected bool IsControllerAssigned(Controller controller, out int playerId)
	{
		IList<Player> players = ReInput.players.Players;
		for (int i = 1; i < players.Count; i++)
		{
			if (ReInput.controllers.IsControllerAssignedToPlayer(controller.type, controller.id, players[i].id))
			{
				playerId = i;
				return true;
			}
		}
		playerId = 0;
		return false;
	}

	protected void RemoveController(int playerId)
	{
		Player player = ReInput.players.GetPlayer(playerId);
		if (player != null)
		{
			RemoveController(player);
		}
	}

	protected void RemoveController(Player player)
	{
		m_JoystickToDelete.Clear();
		IList<Joystick> joysticks = player.controllers.Joysticks;
		for (int i = 0; i < joysticks.Count; i++)
		{
			m_JoystickToDelete.Add(joysticks[i]);
		}
		foreach (Joystick item in m_JoystickToDelete)
		{
			player.controllers.RemoveController(item);
		}
		if (player.id != 0)
		{
			AssignFreeControllersToFirstPlayer();
		}
	}

	public void AutoAssignPlayers(int playerCount)
	{
		IList<Player> players = ReInput.players.Players;
		IList<Joystick> joysticks = ReInput.controllers.Joysticks;
		for (int i = 0; i < players.Count && i < playerCount; i++)
		{
			if (i == 0)
			{
				if (playerCount == 1)
				{
					for (int j = 0; j < joysticks.Count; j++)
					{
						AssignJoystickToPlayer(joysticks[j], players[i]);
					}
				}
			}
			else
			{
				int num = i - 1;
				if (num < joysticks.Count)
				{
					AssignJoystickToPlayer(joysticks[num], players[i]);
				}
			}
		}
	}

	public virtual void RequestRemovePlayer(int playerId)
	{
	}

	public void AssignPlayerController(int playerId, ControllerType controllerType, int controllerId)
	{
	}

	public void RemoveAllPlayerControllers()
	{
		IList<Player> players = ReInput.players.Players;
		for (int i = 0; i < players.Count; i++)
		{
			RemoveController(players[i]);
		}
	}
}
