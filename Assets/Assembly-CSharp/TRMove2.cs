using UnityEngine;

public class TRMove2 : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float Timer = 0f;

	public AnimationCurve SpeedCurve;

	public int count = 0;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		Timer += Time.deltaTime / 15f;
		float x = SpeedCurve.Evaluate(Timer);
		GetComponent<Rigidbody>().MovePosition(new Vector3(x, 0f, 5.5f));
		if (base.transform.position.x >= 50f)
		{
			Timer = 0f;
		}
	}
}
