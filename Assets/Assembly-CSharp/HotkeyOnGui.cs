using UnityEngine;

public class HotkeyOnGui : MonoBehaviour
{
	public float hintTextTimer = 3f;

	private void OnGUI()
	{
		if (hintTextTimer > 0f)
		{
			GUILayout.BeginArea(new Rect(Screen.width - Screen.width / 10, Screen.height - Screen.height / 10, 100f, 100f));
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 30
			};
			GUI.contentColor = new Color(255f, 0f, 0f, hintTextTimer / 3f);
			GUILayout.Label("Debug hotkeys: " + (SingletonMonoBehaviour<HotkeyManager>.singleton.hotkeyEnabled ? "ON" : "OFF"));
			GUILayout.EndArea();
			hintTextTimer -= Time.deltaTime;
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		hintTextTimer = 3f;
	}
}
