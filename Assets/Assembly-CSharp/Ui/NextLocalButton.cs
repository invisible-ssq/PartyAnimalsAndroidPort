namespace Ui;

public class NextLocalButton : Button3DAnimation
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.ReloadScene)
			{
				return;
			}
			SingletonMonoBehaviour<MapsLoopController>.singleton.SkipReloadCallback();
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			SingletonMonoBehaviour<BaseGameController>.singleton.showLoadingSceneAfterEnding = false;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator != null)
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StopCoroutine(SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.waitAndShowLoadingUiIEnumerator = null;
		}
		if (SingletonMonoBehaviour<LoadingScene>.singleton.ShowLoadingSceneUi(SingletonMonoBehaviour<LoadingScene>.singleton.nextSceneName))
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.SetAnimationCompleteCallback(delegate
			{
				SingletonMonoBehaviour<MapsLoopController>.singleton.ChangeScene();
			});
		}
		else
		{
			SingletonMonoBehaviour<MapsLoopController>.singleton.ChangeScene();
		}
	}
}
