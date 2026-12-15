using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ServerMenu : MonoBehaviour
{
	public Button StartSvrBtn;

	private bool isServerRunning;

	private void Start()
	{
		StartSvrBtn.onClick.AddListener(OnStartServerClicked);
	}

	public void OnStartServerClicked()
	{
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 250, 500f, 500f));
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.box);
		gUIStyle.fontSize = 20;
		if (isServerRunning)
		{
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Cancel", gUIStyle, GUILayout.ExpandWidth(expand: true)))
			{
				BoltLauncher.Shutdown();
				isServerRunning = false;
			}
			GUILayout.FlexibleSpace();
		}
		else if (BoltNetwork.isRunning)
		{
			GUILayout.TextArea("Starting...", gUIStyle, GUILayout.ExpandWidth(expand: true));
		}
		GUILayout.EndArea();
	}
}
