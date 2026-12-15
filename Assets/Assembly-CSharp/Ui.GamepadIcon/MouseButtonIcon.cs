using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class MouseButtonIcon : GamepadIcon
{
	public enum MoveDirection
	{
		None,
		Left,
		Right
	}

	public Image mouseIcon;

	public Text mouseText;

	public GameObject mouseTextGo;

	public GameObject holdText;

	public MoveDirection moveDirection;

	public Sprite leftMouse;

	public Sprite rightMouse;

	public Sprite middleMouse;

	public Sprite sideMouse;

	public override void SetIcon(string identifier, bool isLongPress)
	{
		identifierName = identifier;
		if (isLongPress)
		{
			identifierName += "_p";
		}
		if (moveDirection == MoveDirection.Left)
		{
			identifierName += "_left";
		}
		else if (moveDirection == MoveDirection.Right)
		{
			identifierName += "_right";
		}
		if (string.IsNullOrEmpty(identifier))
		{
			if (mouseIcon != null)
			{
				mouseIcon.gameObject.SetActive(value: false);
			}
			if (mouseText != null)
			{
				mouseText.text = string.Empty;
			}
			if (holdText != null)
			{
				holdText.SetActive(value: false);
			}
			return;
		}
		string identifier2 = identifier.ToLower();
		if (!(mouseIcon != null))
		{
			return;
		}
		if (mouseIcon != null)
		{
			mouseIcon.gameObject.SetActive(value: true);
			mouseIcon.sprite = GetMouseSprite(identifier2);
		}
		if (mouseText != null)
		{
			string text = GetMouseText(identifier2);
			if (text == string.Empty)
			{
				mouseTextGo.SetActive(value: false);
			}
			else
			{
				mouseTextGo.SetActive(value: true);
				mouseText.text = text;
			}
		}
		if (holdText != null)
		{
			holdText.SetActive(isLongPress);
		}
	}

	private Sprite GetMouseSprite(string identifier)
	{
		if (identifier.Contains("left"))
		{
			return leftMouse;
		}
		if (identifier.Contains("right"))
		{
			return rightMouse;
		}
		if (identifier.Contains("wheel"))
		{
			return middleMouse;
		}
		if (identifier.Contains("3"))
		{
			return middleMouse;
		}
		return sideMouse;
	}

	private string GetMouseText(string identifier)
	{
		if (identifier.Contains("wheel"))
		{
			return identifier.Contains("up") ? "↑" : "↓";
		}
		if (identifier.Contains("3"))
		{
			return string.Empty;
		}
		return identifier.Where(char.IsDigit).Aggregate(string.Empty, (string current, char c) => current + c);
	}
}
