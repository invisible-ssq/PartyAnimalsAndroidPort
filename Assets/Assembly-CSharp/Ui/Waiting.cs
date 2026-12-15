using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class Waiting : MonoBehaviour
{
	public Text text;

	public void SetText(string str)
	{
		text.text = str;
	}

	public void DestroySelf()
	{
		Object.Destroy(base.gameObject);
	}
}
