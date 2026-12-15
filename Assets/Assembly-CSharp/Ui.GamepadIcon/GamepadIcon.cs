using System;
using UnityEngine;

namespace Ui.GamepadIcon;

public abstract class GamepadIcon : MonoBehaviour
{
	[NonSerialized]
	public string identifierName;

	public abstract void SetIcon(string identifier, bool isLongPress);
}
