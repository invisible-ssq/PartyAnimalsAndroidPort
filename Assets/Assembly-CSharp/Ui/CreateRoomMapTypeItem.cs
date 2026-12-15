using UnityEngine.UI;

namespace Ui;

public class CreateRoomMapTypeItem : SbBehaviour
{
	public Text text;

	private GlobalVariables.GameModeType m_GameModeType = GlobalVariables.GameModeType.Unknown;

	public CreateRoomMapTypeSetter createRoomMapTypeSetter { get; set; }

	public GlobalVariables.GameModeType gameModeType
	{
		get
		{
			return m_GameModeType;
		}
		set
		{
			if (m_GameModeType != value)
			{
				m_GameModeType = value;
				text.text = m_GameModeType.ToString().ToUpper();
			}
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		createRoomMapTypeSetter.gameModeType = gameModeType;
	}
}
