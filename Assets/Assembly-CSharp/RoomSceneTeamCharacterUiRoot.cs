using Network;

public class RoomSceneTeamCharacterUiRoot : RoomSceneBaseCharacterUiRoot, WaitingCharacter.IWaitingCharacterTeamNameChangedCallbacks
{
	void WaitingCharacter.IWaitingCharacterTeamNameChangedCallbacks.OnWaitingCharacterTeamNameChanged(WaitingCharacter waitingCharacter, string oriWaitingCharacterTeamName)
	{
		ClearWaitingCharacterNetworkEntity(waitingCharacter);
		ApplyPosForCharacter(waitingCharacter);
	}
}
