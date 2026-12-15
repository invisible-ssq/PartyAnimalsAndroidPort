using Character;
using Ui;
using UnityEngine;
using UnityEngine.UI;

public class BaseCharacterItem : MonoBehaviour, MainController.ICharacterStateChangeCallbacks, MainController.IScoreChangedCallback
{
	public Image portraitImage;

	public Text rankText;

	public AutoStrText nameText;

	public Color selfCharacterColor { get; set; }

	public Color otherCharacterColor { get; set; }

	public MainController mainController { get; private set; }

	public void SetMainController(MainController value)
	{
		if (!(mainController != value))
		{
			return;
		}
		if (mainController != null)
		{
			mainController.RemoveScoreChangedCallback(this);
			mainController.RemoveCharacterStatChangeCallback(this);
			UnregisterCallback();
		}
		mainController = value;
		if (mainController == null)
		{
			Debug.LogFormat("[BaseCharacterItem] new mainController:null, InstanceID:{0}", GetInstanceID());
			return;
		}
		Debug.LogFormat("[BaseCharacterItem] new mainController:{0}, InstanceID:{1}", mainController, GetInstanceID());
		nameText.text = HelperUtil.GetDisplayName(mainController);
		portraitImage.sprite = mainController.GetPortarit();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(mainController))
		{
			nameText.color = selfCharacterColor;
		}
		else
		{
			nameText.color = otherCharacterColor;
		}
		SetNewState();
		UpdateScoreState(mainController.score);
		mainController.AddScoreChangedCallback(this);
		mainController.AddCharacterStatChangeCallback(this);
		RegisterCallback();
	}

	private void OnDestroy()
	{
		SetMainController(null);
	}

	public virtual void UpdateLogic()
	{
	}

	protected virtual void UpdateScoreState(int score)
	{
	}

	protected virtual void SetNewState()
	{
	}

	protected virtual void RegisterCallback()
	{
	}

	protected virtual void UnregisterCallback()
	{
	}

	protected virtual void OnScoreChanged(int score)
	{
		UpdateScoreState(score);
	}

	public void SetRankText(int rank)
	{
		rankText.text = rank.ToString();
	}

	void MainController.ICharacterStateChangeCallbacks.OnCharacterNameChanged(MainController mainController)
	{
		nameText.text = HelperUtil.GetDisplayName(mainController);
	}

	void MainController.IScoreChangedCallback.OnScoreChanged(MainController mainController, int score)
	{
		if (mainController == this.mainController)
		{
			OnScoreChanged(mainController.score);
		}
	}
}
