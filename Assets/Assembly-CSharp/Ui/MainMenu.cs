using System;
using System.Collections;
using AssetBundles;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class MainMenu : MonoBehaviour
{
	public SpriteButton exitToDesktopButton;

	private void Awake()
	{
		SpriteButton spriteButton = exitToDesktopButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnExitToDesktopButtonClicked));
	}

	public void OnOnlineBtnClicked()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("LoginMenu");
	}

	public void OnLanBtnClicked()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("LanMenu");
	}

	private void OnlocalModeBtnClicked()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("LocalMenu");
	}

	private IEnumerator LoadScene(string sceneName)
	{
		string assetBundleName = $"{sceneName.ToLower()}--scene";
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		SingletonMonoBehaviour<AssetLoader>.singleton.LoadLevel(assetBundleName, sceneName, isAdditive: false);
	}

	private void OnExitToDesktopButtonClicked(bool isSelected)
	{
		string exit_to_desktop_ = ScriptLocalization.MessageBox.Exit_to_desktop_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowQuitMessgeBox(exit_to_desktop_, delegate(bool isOk)
		{
			if (isOk)
			{
				Application.Quit();
			}
		});
	}
}
