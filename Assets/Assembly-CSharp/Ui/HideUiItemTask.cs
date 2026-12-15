using System;
using UnityEngine;

namespace Ui;

public struct HideUiItemTask
{
	public GameObject go;

	public Action completeAction;

	public bool needDestroy;

	public UiBaseAnimation.UiAnimationType animationType;

	public HideUiItemTask(GameObject _go)
	{
		go = _go;
		completeAction = null;
		needDestroy = true;
		animationType = UiBaseAnimation.UiAnimationType.All;
	}
}
