using UnityEngine.UI;

namespace Ui;

public class CreateRoomMapItem : SbBehaviour, CreateRoomMapsRoot.ISelectedMapChangedCallbacks, CreateRoomMapsRoot.IRandomModeChangedCallbacks
{
	public Text order;

	public Text text;

	private int m_MapIndex;

	private string m_MapName;

	private CreateRoomMapsRoot m_CreateRoomMapsRoot;

	public int mapIndex
	{
		get
		{
			return m_MapIndex;
		}
		set
		{
			if (m_MapIndex != value)
			{
				m_MapIndex = value;
			}
		}
	}

	public string mapName
	{
		get
		{
			return m_MapName;
		}
		set
		{
			if (m_MapName != value)
			{
				m_MapName = value;
				if (!string.IsNullOrEmpty(m_MapName))
				{
					text.text = m_MapName.ToString().ToUpper();
				}
				else
				{
					text.text = string.Empty;
				}
			}
		}
	}

	public CreateRoomMapsRoot createRoomMapsRoot
	{
		get
		{
			return m_CreateRoomMapsRoot;
		}
		set
		{
			if (!(m_CreateRoomMapsRoot != value))
			{
				return;
			}
			if (m_CreateRoomMapsRoot != null)
			{
				m_CreateRoomMapsRoot.RemoveSelectedMapChangeCallback(this);
				m_CreateRoomMapsRoot.RemoveRandomModeChangeCallback(this);
			}
			m_CreateRoomMapsRoot = value;
			if (m_CreateRoomMapsRoot != null)
			{
				if (mapName == "Random")
				{
					m_CreateRoomMapsRoot.AddRandomModeChangeCallback(this);
					SetSelected(createRoomMapsRoot.isRandomMode);
				}
				else
				{
					m_CreateRoomMapsRoot.AddSelectedMapChangeCallback(this);
					SetSelected(createRoomMapsRoot.allSelectedMapItem.Contains(this));
				}
			}
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (mapName == "Random")
		{
			createRoomMapsRoot.isRandomMode = !createRoomMapsRoot.isRandomMode;
		}
		else
		{
			createRoomMapsRoot.AddOrRemoveItem(this);
		}
	}

	private void OnDestroy()
	{
		createRoomMapsRoot = null;
	}

	void CreateRoomMapsRoot.ISelectedMapChangedCallbacks.OnSelectedMapChanged()
	{
		if (createRoomMapsRoot.allSelectedMapItem.Contains(this))
		{
			SetSelected(selected: true);
			int num = createRoomMapsRoot.allSelectedMapItem.IndexOf(this);
			order.text = (num + 1).ToString();
		}
		else
		{
			SetSelected(selected: false);
			order.text = string.Empty;
		}
	}

	void CreateRoomMapsRoot.IRandomModeChangedCallbacks.OnRandomModeChanged(bool randomMode)
	{
		SetSelected(randomMode);
	}
}
