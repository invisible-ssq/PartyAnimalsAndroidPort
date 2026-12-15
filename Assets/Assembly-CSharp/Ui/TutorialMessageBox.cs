using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class TutorialMessageBox : MonoBehaviour
{
	public Text messageTxt;

	public void Show(string message)
	{
		messageTxt.text = message;
		base.gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}
}
