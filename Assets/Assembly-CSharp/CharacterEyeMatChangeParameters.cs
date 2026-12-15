using Character;
using UnityEngine;

public class CharacterEyeMatChangeParameters : MonoBehaviour, MainController.IIsInGameChangedCallback
{
	public Renderer eyeRenderer;

	private Material eyeMat;

	public float inGameAlbedoBoost = 0.5f;

	public float inGameHorizontalMoveRange = 0.2f;

	public float inGameHorizontalBiasNear = -0.3f;

	public float inGameHorizontalBiasFar = 0.3f;

	private MainController cachedMainController;

	private void Awake()
	{
		eyeMat = eyeRenderer.material;
	}

	public void AddThisToOnIsInGameChangedCallback(MainController mc)
	{
		cachedMainController = mc;
		mc.AddIsInGameChangedCallback(this);
	}

	public void RemoveThisToOnIsInGameChangedCallback()
	{
		if (cachedMainController != null)
		{
			cachedMainController.RemoveIsInGameChangedCallback(this);
		}
	}

	void MainController.IIsInGameChangedCallback.OnIsInGameChanged(MainController mainController, bool isInGame)
	{
		if (isInGame)
		{
			eyeMat.SetFloat("_AlbedoBoost", inGameAlbedoBoost);
		}
	}

	private void OnDestroy()
	{
		RemoveThisToOnIsInGameChangedCallback();
	}
}
