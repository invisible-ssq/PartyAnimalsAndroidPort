using System;
using I2.Loc;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class QueueUiRoot : WindowUiBase
{
	public Text queuePosText;

	public Text queueTimeText;

	public SpriteButton cancelButton;

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = cancelButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
	}

	public void UpdateInfo(long resultNumberInLine, long resultTimeInLine)
	{
		string postion = ScriptLocalization.Queuing.Postion;
		queuePosText.text = string.Format(postion, resultNumberInLine);
		string estimated = ScriptLocalization.Queuing.Estimated;
		if (resultTimeInLine <= 0)
		{
			string calculating___ = ScriptLocalization.Queuing.Calculating___;
			queueTimeText.text = string.Format(estimated, calculating___);
		}
		else if (resultTimeInLine < 60)
		{
			string less_than = ScriptLocalization.Queuing.Less_than;
			queueTimeText.text = string.Format(estimated, less_than + " 1 m");
		}
		else if (resultTimeInLine < 3600)
		{
			int num = Mathf.FloorToInt(resultTimeInLine / 60);
			queueTimeText.text = string.Format(estimated, $"{num} m");
		}
		else if (resultTimeInLine < 86400)
		{
			int num2 = Mathf.FloorToInt(resultTimeInLine / 60);
			int num3 = Mathf.FloorToInt(num2 / 60);
			int num4 = num2 - num3 * 60;
			queueTimeText.text = string.Format(estimated, $"{num3} h {num4} m");
		}
		else
		{
			string more_than = ScriptLocalization.Queuing.More_than;
			queueTimeText.text = string.Format(estimated, more_than + " 24 h");
		}
	}

	private void OnCancelButtonClicked(bool obj)
	{
		AccountManager.singleton.StopServerQueueCheck();
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}
}
