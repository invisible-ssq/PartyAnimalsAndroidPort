using Rewired;
using UnityEngine;

public class TestInput : MonoBehaviour
{
	private GUIStyle m_GuiStyle;

	private Player m_Player;

	private bool m_HeadPunch = false;

	private void Start()
	{
		m_Player = ReInput.players.GetPlayer(0);
		m_GuiStyle = new GUIStyle();
		m_GuiStyle.alignment = TextAnchor.UpperCenter;
		m_GuiStyle.normal.textColor = new Color(0f, 0f, 0.5f, 1f);
	}

	private void Update()
	{
		CheckButton("Interact");
		CheckButton("Jump");
		CheckButton("HeadPunch");
		CheckButton("Kick");
		CheckButton("LB");
		CheckButton("RB");
		m_HeadPunch = m_Player.GetButton("HeadPunch");
	}

	private void OnGUI()
	{
		int width = Screen.width;
		int height = Screen.height;
		m_GuiStyle.fontSize = height * 2 / 50;
		GUILayout.BeginVertical();
		GUILayout.Label(m_HeadPunch.ToString(), m_GuiStyle);
		GUILayout.Label(m_HeadPunch.ToString(), m_GuiStyle);
		GUILayout.EndVertical();
	}

	private void CheckButton(string buttonName)
	{
		for (int i = 1; i <= 3; i++)
		{
			string text = $"{buttonName}{i}";
			if (KMInput.GetButtonDown(text))
			{
				Debug.LogFormat("{0} button down", text);
			}
			if (KMInput.GetButtonUp(text))
			{
				Debug.LogFormat("{0} button up", text);
			}
		}
	}
}
