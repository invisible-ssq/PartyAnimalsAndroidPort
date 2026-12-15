using Network;
using UnityEngine;

namespace Ui;

public class AiDifficultySetter : CharacterUiItemBase
{
	public GlobalVariables.AiDifficulty aiDifficulty { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SetAiDifficultyEvent setAiDifficultyEvent = new SetAiDifficultyEvent();
		setAiDifficultyEvent.aiRoomIndex = base.indexInRoom;
		setAiDifficultyEvent.difficulty = (int)aiDifficulty;
		EventSender.SendClientToServerEvent(ServerEventId.ChangeAiDifficulty, JsonUtility.ToJson(setAiDifficultyEvent));
	}
}
