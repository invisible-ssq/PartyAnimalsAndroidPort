using System;
using TMPro;
using UnityEngine;

namespace Ui;

public class SearchAccountRoot : MonoBehaviour
{
	public TMP_InputField inputField;

	public SpriteButton clearSpriteButton;

	private void Start()
	{
		SpriteButton spriteButton = clearSpriteButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnClearButtonClicked));
	}

	private void Update()
	{
		clearSpriteButton.gameObject.SetActive(!string.IsNullOrEmpty(inputField.text));
	}

	private void OnClearButtonClicked(bool isSelected)
	{
		inputField.text = string.Empty;
	}
}
