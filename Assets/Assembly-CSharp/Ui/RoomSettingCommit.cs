using UnityEngine;

namespace Ui;

public class RoomSettingCommit : SbBehaviour
{
	public GameObject rootGo;

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		Object.Destroy(rootGo);
	}
}
