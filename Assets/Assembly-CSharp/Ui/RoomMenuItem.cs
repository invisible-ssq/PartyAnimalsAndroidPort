using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomMenuItem : MonoBehaviour
{
	public enum RoomMenuItemType
	{
		Unknown,
		RemoveGamer,
		RemoveAccount,
		ChangeOwner,
		AddFriend,
		MoreInfo,
		EasyAi,
		NormalAi,
		HardAi,
		MoveToTeam1,
		MoveToTeam2,
		MoveToPlayer,
		MoveToSpectator
	}

	public struct RoomMenuItemData
	{
		public RoomMenuItemType roomMenuItemType;

		public bool enableItem;

		public RoomMenuItemData(RoomMenuItemType roomMenuItemType, bool enableItem)
		{
			this.roomMenuItemType = roomMenuItemType;
			this.enableItem = enableItem;
		}
	}

	public Text text;

	public Image image;

	private Color m_NormalColor;

	private Color m_DisableColor;

	private Localize m_TextLocalize;

	private RoomMenuItemType m_RoomMenuItemType = RoomMenuItemType.Unknown;

	public int indexInRoom { get; set; }

	public RoomMenu roomMenu { get; set; }

	public RoomMenuItemType roomMenuItemType
	{
		get
		{
			return m_RoomMenuItemType;
		}
		set
		{
			if (m_RoomMenuItemType != value)
			{
				m_RoomMenuItemType = value;
				switch (m_RoomMenuItemType)
				{
				case RoomMenuItemType.RemoveGamer:
				{
					RemoveGamer removeGamer = base.gameObject.AddComponent<RemoveGamer>();
					removeGamer.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Remove Player");
					break;
				}
				case RoomMenuItemType.RemoveAccount:
				{
					RemoveAccountGamer removeAccountGamer = base.gameObject.AddComponent<RemoveAccountGamer>();
					removeAccountGamer.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Remove Player");
					break;
				}
				case RoomMenuItemType.ChangeOwner:
					base.gameObject.AddComponent<ChangeOwner>();
					m_TextLocalize.SetTerm("RightClickMenu/Pass Ownership");
					break;
				case RoomMenuItemType.AddFriend:
					base.gameObject.AddComponent<AddFriendInMenu>();
					m_TextLocalize.SetTerm("RightClickMenu/Add Friend");
					break;
				case RoomMenuItemType.MoreInfo:
					base.gameObject.AddComponent<ShowGamerInfo>();
					m_TextLocalize.SetTerm("RightClickMenu/View Profile");
					break;
				case RoomMenuItemType.EasyAi:
				{
					AiDifficultySetter aiDifficultySetter = base.gameObject.AddComponent<AiDifficultySetter>();
					aiDifficultySetter.aiDifficulty = GlobalVariables.AiDifficulty.Easy;
					m_TextLocalize.SetTerm("RightClickMenu/Easy AI");
					break;
				}
				case RoomMenuItemType.NormalAi:
				{
					AiDifficultySetter aiDifficultySetter = base.gameObject.AddComponent<AiDifficultySetter>();
					aiDifficultySetter.aiDifficulty = GlobalVariables.AiDifficulty.Normal;
					m_TextLocalize.SetTerm("RightClickMenu/Normal AI");
					break;
				}
				case RoomMenuItemType.HardAi:
				{
					AiDifficultySetter aiDifficultySetter = base.gameObject.AddComponent<AiDifficultySetter>();
					aiDifficultySetter.aiDifficulty = GlobalVariables.AiDifficulty.Hard;
					m_TextLocalize.SetTerm("RightClickMenu/Hard AI");
					break;
				}
				case RoomMenuItemType.MoveToTeam1:
				{
					CharacterSlotSetter characterSlotSetter = base.gameObject.AddComponent<CharacterSlotSetter>();
					characterSlotSetter.moveRangeType = 1;
					characterSlotSetter.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Move to Team 1");
					break;
				}
				case RoomMenuItemType.MoveToTeam2:
				{
					CharacterSlotSetter characterSlotSetter = base.gameObject.AddComponent<CharacterSlotSetter>();
					characterSlotSetter.moveRangeType = 2;
					characterSlotSetter.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Move to Team 2");
					break;
				}
				case RoomMenuItemType.MoveToPlayer:
				{
					CharacterSlotSetter characterSlotSetter = base.gameObject.AddComponent<CharacterSlotSetter>();
					characterSlotSetter.moveRangeType = 3;
					characterSlotSetter.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Move to Player");
					break;
				}
				case RoomMenuItemType.MoveToSpectator:
				{
					CharacterSlotSetter characterSlotSetter = base.gameObject.AddComponent<CharacterSlotSetter>();
					characterSlotSetter.moveRangeType = 4;
					characterSlotSetter.waitingCharacter = roomMenu.waitingCharacter;
					m_TextLocalize.SetTerm("RightClickMenu/Move to Spectator");
					break;
				}
				}
				CharacterUiItemBase component = base.gameObject.GetComponent<CharacterUiItemBase>();
				if (component != null)
				{
					component.roomMenu = roomMenu;
					component.indexInRoom = indexInRoom;
				}
			}
		}
	}

	private void Awake()
	{
		m_NormalColor = text.color;
		m_DisableColor = new Color(m_NormalColor.r, m_NormalColor.g, m_NormalColor.b, m_NormalColor.a / 2f);
		m_TextLocalize = text.GetComponent<Localize>();
	}

	private void Start()
	{
		int cellSize = (int)((float)GetWidthOfContentText(text) * text.rectTransform.localScale.x + text.rectTransform.anchoredPosition.x * 2f);
		roomMenu.UpdateSizeDelta(cellSize);
	}

	private int GetWidthOfContentText(Text text)
	{
		int num = 0;
		Font font = text.font;
		char[] array = text.text.ToCharArray();
		char[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			char ch = array2[i];
			font.RequestCharactersInTexture(ch.ToString(), text.fontSize, text.fontStyle);
			font.GetCharacterInfo(ch, out var info, text.fontSize);
			num += info.advance;
		}
		return num;
	}

	public void EnableItem(bool enable)
	{
		text.color = (enable ? m_NormalColor : m_DisableColor);
		image.raycastTarget = enable;
	}
}
