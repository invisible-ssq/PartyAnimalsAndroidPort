using UnityEngine;

public class KMInput
{
	public static Vector3 mousePosition => Input.mousePosition;

	public static Vector2 mouseScrollDelta => Input.mouseScrollDelta;

	public static bool anyKey => Input.anyKey;

	public static bool anyKeyDown => Input.anyKeyDown;

	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
	}

	public static bool GetKeyDown(KeyCode keyCode)
	{
		return Input.GetKeyDown(keyCode);
	}

	public static bool GetKey(KeyCode keyCode)
	{
		return Input.GetKey(keyCode);
	}

	public static bool GetKeyUp(KeyCode keyCode)
	{
		return Input.GetKeyUp(keyCode);
	}

	public static bool GetMouseButtonDown(int button)
	{
		return Input.GetMouseButtonDown(button);
	}

	public static bool GetMouseButton(int button)
	{
		return Input.GetMouseButton(button);
	}

	public static bool GetMouseButtonUp(int button)
	{
		return Input.GetMouseButtonUp(button);
	}

	public static float GetAxis(string axisName)
	{
		return Input.GetAxis(axisName);
	}

	public static bool GetButtonDown(string buttonName)
	{
		return Input.GetButtonDown(buttonName);
	}

	public static bool GetButton(string buttonName)
	{
		return Input.GetButton(buttonName);
	}

	public static bool GetButtonUp(string buttonName)
	{
		return Input.GetButtonUp(buttonName);
	}
}
