using Ui;
using UnityEngine;

namespace Network;

public class ServerEventHandler : AutoCreateSingleton<ServerEventHandler>
{
	public enum DispatchType
	{
		Server,
		Offline
	}

	public void HandleEvent(ServerEventId serverEventId, string clientId, string message, DispatchType dispatchType)
	{
		EventParamTemplate eventParamTemplate = new EventParamTemplate();
		eventParamTemplate.AddStringParam(clientId);
		switch (serverEventId)
		{
		case ServerEventId.ReadyToPlay:
		{
			ReadyToPlayEvent readyToPlayEvent = JsonUtility.FromJson<ReadyToPlayEvent>(message);
			eventParamTemplate.AddBoolParam(readyToPlayEvent.isReady);
			eventParamTemplate.AddIntParam(readyToPlayEvent.localIndex);
			eventParamTemplate.AddBoolParam(readyToPlayEvent.isAllReady);
			break;
		}
		case ServerEventId.PlayerNameSetter:
		{
			PlayerNameSetterEvent playerNameSetterEvent = JsonUtility.FromJson<PlayerNameSetterEvent>(message);
			eventParamTemplate.AddStringParam(playerNameSetterEvent.newName);
			break;
		}
		case ServerEventId.ChangeSkin:
		{
			PlayerChangeSkinEvent playerChangeSkinEvent = JsonUtility.FromJson<PlayerChangeSkinEvent>(message);
			eventParamTemplate.AddStringParam(playerChangeSkinEvent.skinShortCode);
			eventParamTemplate.AddIntParam(playerChangeSkinEvent.localIndex);
			break;
		}
		case ServerEventId.ChangeColor:
		{
			CharacterChangeColorEvent characterChangeColorEvent = JsonUtility.FromJson<CharacterChangeColorEvent>(message);
			eventParamTemplate.AddBoolParam(characterChangeColorEvent.isNext);
			eventParamTemplate.AddIntParam(characterChangeColorEvent.localIndex);
			break;
		}
		case ServerEventId.MarkPointForDebug:
			Debug.LogErrorFormat("Mark point for server {0}", message);
			EventSender.SendServerToAllClientEvent(ClientEventId.MarkPointForDebug, message);
			break;
		case ServerEventId.VoteSceneIndex:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.SetPrivateRoom:
			eventParamTemplate.AddStringParam(message);
			break;
		case ServerEventId.AddLocalCharacter:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.RemoveGamer:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.RemoveAllAccountGamer:
			eventParamTemplate.AddStringParam(message);
			break;
		case ServerEventId.CloseSeat:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.OpenSeat:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.UpdateRoomSettings:
			eventParamTemplate.AddStringParam(message);
			break;
		case ServerEventId.AddAi:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.ChangeRoomIndex:
		{
			MoveGamerRequestData moveGamerRequestData = JsonUtility.FromJson<MoveGamerRequestData>(message);
			eventParamTemplate.AddIntParam(moveGamerRequestData.gamerIndex);
			eventParamTemplate.AddIntParam(moveGamerRequestData.newRoomIndex);
			break;
		}
		case ServerEventId.ChangeRoomIndexInRange:
		{
			MoveGamerRequestDataInRange moveGamerRequestDataInRange = JsonUtility.FromJson<MoveGamerRequestDataInRange>(message);
			eventParamTemplate.AddIntParam(moveGamerRequestDataInRange.gamerIndex);
			eventParamTemplate.AddIntParam(moveGamerRequestDataInRange.moveRangeType);
			break;
		}
		case ServerEventId.ChangeOwner:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.ToNextTeam:
		case ServerEventId.ToPrevTeam:
			eventParamTemplate.AddIntParam(int.Parse(message));
			break;
		case ServerEventId.ChangeAiDifficulty:
		{
			SetAiDifficultyEvent setAiDifficultyEvent = JsonUtility.FromJson<SetAiDifficultyEvent>(message);
			eventParamTemplate.AddIntParam(setAiDifficultyEvent.aiRoomIndex);
			eventParamTemplate.AddIntParam(setAiDifficultyEvent.difficulty);
			break;
		}
		case ServerEventId.ExitGame:
			eventParamTemplate.AddStringParam(message);
			break;
		case ServerEventId.BackToRoomScene:
			eventParamTemplate.AddBoolParam(bool.Parse(message));
			break;
		case ServerEventId.ChangeAccountName:
			eventParamTemplate.AddStringParam(message);
			break;
		case ServerEventId.GameSceneLoadDone:
			eventParamTemplate.AddStringParam(message);
			break;
		}
		switch (dispatchType)
		{
		case DispatchType.Server:
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.InvokeEvent(serverEventId, eventParamTemplate);
			break;
		case DispatchType.Offline:
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.InvokeEvent(serverEventId, eventParamTemplate);
			break;
		}
	}
}
