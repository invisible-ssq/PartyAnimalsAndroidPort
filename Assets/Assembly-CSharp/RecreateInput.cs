using System.Collections;
using Rewired;
using UnityEngine;

public class RecreateInput : MonoBehaviour
{
	public GameObject[] inputSystemGroup;

	public GameObject[] rewiredInputGroup;

	private static Player s_SystemPlayer;

	private void Awake()
	{
		if (rewiredInputGroup != null)
		{
			GameObject[] array = rewiredInputGroup;
			foreach (GameObject original in array)
			{
				Object.Instantiate(original);
			}
		}
	}

	private IEnumerator Start()
	{
		yield return new WaitUntil(() => ReInput.isReady);
		s_SystemPlayer = ReInput.players.GetSystemPlayer();
	}

	public static float GetAxis(int actionId)
	{
		if (s_SystemPlayer == null)
		{
			return 0f;
		}
		return s_SystemPlayer.GetAxis(actionId);
	}

	public static bool GetButtonTimedPress(int actionId, float time)
	{
		if (s_SystemPlayer == null)
		{
			return false;
		}
		return s_SystemPlayer.GetButtonTimedPress(actionId, time);
	}

	public static bool GetButton(int actionId)
	{
		if (s_SystemPlayer == null)
		{
			return false;
		}
		return s_SystemPlayer.GetButton(actionId);
	}

	public static bool GetButtonDown(int actionId)
	{
		if (s_SystemPlayer == null)
		{
			return false;
		}
		return s_SystemPlayer.GetButtonDown(actionId);
	}

	public static bool GetAnyButton()
	{
		if (s_SystemPlayer == null)
		{
			return false;
		}
		return s_SystemPlayer.GetAnyButton() || s_SystemPlayer.GetAnyNegativeButton();
	}
}
