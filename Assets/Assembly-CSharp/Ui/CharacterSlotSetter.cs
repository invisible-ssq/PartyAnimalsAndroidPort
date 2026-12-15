using I2.Loc;
using Network;
using UnityEngine;

namespace Ui;

public class CharacterSlotSetter : CharacterUiItemBase
{
	public int moveRangeType { get; set; }

	public WaitingCharacter waitingCharacter { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (waitingCharacter != null && waitingCharacter.gamerInfo != null)
		{
			int index = waitingCharacter.gamerInfo.index;
			int num = waitingCharacter.indexInRoom;
			Debug.LogFormat("[CharacterSlotSetter] move gamer to range, gamerIndex: {0},, gamerRoomIndex: {1}", index, num);
			if (moveRangeType switch
			{
				1 => SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam1 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam1, 
				2 => SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNumInTeam2 < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInTeam2, 
				3 => SingletonMonoBehaviour<GamerInfoManager>.singleton.characterNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxCharacterNum, 
				4 => SingletonMonoBehaviour<GamerInfoManager>.singleton.spectatorNum < SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNumInSpectator, 
				_ => false, 
			})
			{
				MoveGamerRequestDataInRange moveGamerRequestDataInRange = default(MoveGamerRequestDataInRange);
				moveGamerRequestDataInRange.gamerIndex = index;
				moveGamerRequestDataInRange.moveRangeType = moveRangeType;
				EventSender.SendClientToServerEvent(ServerEventId.ChangeRoomIndexInRange, JsonUtility.ToJson(moveGamerRequestDataInRange));
			}
			else
			{
				string no_positions_left = ScriptLocalization.Tips.No_positions_left;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(no_positions_left);
			}
		}
	}
}
