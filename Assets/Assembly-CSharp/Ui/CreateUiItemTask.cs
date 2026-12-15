using UnityEngine;

namespace Ui;

public class CreateUiItemTask
{
	public string assetBundleName;

	public string assetName;

	public Transform parentTransform;

	public UiRootController.CreateUiDelegate createUiDelegateAfterCreate;

	public UiRootController.CreateUiDelegate createUiDelegateAfterUiAnimation;

	public bool dontDestroyOnLoad = false;

	public UiType uiType = UiType._2D;
}
