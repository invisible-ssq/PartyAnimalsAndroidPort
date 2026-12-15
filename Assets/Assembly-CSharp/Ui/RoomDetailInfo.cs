using System;
using UnityEngine;

namespace Ui;

public class RoomDetailInfo : MonoBehaviour
{
	public SpriteButton okButton;

	private void Start()
	{
		SpriteButton spriteButton = okButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OkClicked));
	}

	private void OkClicked(bool isSelected)
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
