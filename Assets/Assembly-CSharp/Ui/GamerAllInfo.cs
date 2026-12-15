using System;
using UnityEngine;

namespace Ui;

public class GamerAllInfo : MonoBehaviour
{
	public SpriteButton okSpriteButton;

	public int roomIndex { get; set; }

	private void Start()
	{
		SpriteButton spriteButton = okSpriteButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnOkButtonClicked));
	}

	private void OnOkButtonClicked(bool isSelected)
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
