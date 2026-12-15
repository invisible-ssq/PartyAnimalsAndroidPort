using System.Text;
using Character;
using UnityEngine.UI;

namespace Ui;

public class CharacterItem : BaseCharacterItem, MainController.IDeathNumberChangedCallback
{
	public Text killNumberText;

	public Text deathNumberText;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[nameText:{0}", nameText.text);
		stringBuilder.AppendFormat(", rankTextColor:{0}", rankText.color);
		stringBuilder.AppendFormat(", mainController:{0}", base.mainController);
		stringBuilder.AppendFormat(", killNumberText:{0}", killNumberText.text);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	protected override void UpdateScoreState(int score)
	{
		killNumberText.text = score.ToString();
	}

	protected override void SetNewState()
	{
		deathNumberText.text = base.mainController.deathNumber.ToString();
	}

	protected override void RegisterCallback()
	{
		base.mainController.AddDeathNumberChangedCallback(this);
		base.mainController.AddCharacterStatChangeCallback(this);
	}

	protected override void UnregisterCallback()
	{
		base.mainController.RemoveDeathNumberChangedCallback(this);
		base.mainController.RemoveCharacterStatChangeCallback(this);
	}

	void MainController.IDeathNumberChangedCallback.OnDeathNumberChanged(MainController mainController, int oriDeathNumber, int newDeathNumber)
	{
		deathNumberText.text = mainController.deathNumber.ToString();
	}
}
