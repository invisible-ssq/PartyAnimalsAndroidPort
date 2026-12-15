using UnityEngine;

namespace Ui;

public class StartupUi : MonoBehaviour
{
	public RectTransform changeHeroRoot;

	public RectTransform changeWeaponRoot;

	public RectTransform readyToPlay;

	public RectTransform box;

	public GameObject readyRootGo;

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.WinnerGenerated)
		{
			readyRootGo.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		Debug.Log("[StartupUi] OnDestroy");
	}
}
