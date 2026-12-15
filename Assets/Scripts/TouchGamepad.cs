using UnityEngine;

// Virtual touch controls for the Android port.
// - Joystick: touch zone = bottom-left quarter of the screen. Slide finger inside the zone.
// - Buttons: OnGUI buttons in the bottom-right, handled automatically by GUI for touch.
// MainController.GetInputData() reads TouchGamepad.GetState() each FixedUpdate.
public class TouchGamepad : MonoBehaviour
{
	public struct TouchState
	{
		public float moveX;
		public float moveY;
		public bool jump;
		public bool punch;
		public bool grab;
		public bool headbutt;
		public bool kick;
		public bool run;
		public bool mouseAction;
	}

	private static TouchState s_State = new TouchState();

	[SerializeField] private float m_JoystickRadiusScale = 0.5f; // fraction of zone half-width as full stick travel
	private int m_JoyTouchId = -1;
	private Vector2 m_JoyOrigin;
	private Vector2 m_StickVector; // -1..1

	private void Update()
	{
		Touch[] touches = Input.touches;
		bool joyFound = false;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch t = touches[i];
			bool inJoyZone = t.position.x < Screen.width * 0.45f && t.position.y < Screen.height * 0.55f;
			if (t.phase == TouchPhase.Began && inJoyZone && m_JoyTouchId == -1)
			{
				m_JoyTouchId = t.fingerId;
				m_JoyOrigin = t.position;
				joyFound = true;
			}
			if (t.fingerId == m_JoyTouchId)
			{
				joyFound = true;
				Vector2 delta = t.position - m_JoyOrigin;
				float radius = Screen.width * 0.25f * m_JoystickRadiusScale;
				m_StickVector = new Vector2(delta.x / radius, delta.y / radius);
				float mag = m_StickVector.magnitude;
				if (mag > 1f)
				{
					m_StickVector /= mag;
				}
				joyFound = true;
			}
		}
		if (!joyFound)
		{
			m_JoyTouchId = -1;
			m_StickVector = Vector2.zero;
		}

		s_State.moveX = Mathf.Abs(m_StickVector.x) < 0.1f ? 0f : m_StickVector.x;
		s_State.moveY = Mathf.Abs(m_StickVector.y) < 0.1f ? 0f : m_StickVector.y;
	}

	private void OnGUI()
	{
		float bh = Mathf.Min(110f, Screen.width * 0.14f);
		float gap = 10f;
		float baseX = Screen.width - bh - 10f;
		float baseY = Screen.height - bh - 10f;

		s_State.jump = GUI.Button(new Rect(baseX, baseY, bh, bh), "JUMP");
		s_State.punch = GUI.Button(new Rect(baseX, baseY - (bh + gap), bh, bh), "PUNCH");
		s_State.kick = GUI.Button(new Rect(baseX - (bh + gap), baseY, bh, bh), "KICK");
		s_State.grab = GUI.Button(new Rect(baseX - (bh + gap), baseY - (bh + gap), bh, bh), "GRAB");
		s_State.run = GUI.Button(new Rect(baseX, baseY - 2f * (bh + gap), bh, bh), "RUN");
		s_State.headbutt = GUI.Button(new Rect(baseX - (bh + gap), baseY - 2f * (bh + gap), bh, bh), "HEAD");
	}

	public static TouchState GetState()
	{
		return s_State;
	}

	public static void ClearState()
	{
		s_State = new TouchState();
	}
}
