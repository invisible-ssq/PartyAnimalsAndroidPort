using UnityEngine;

public class BlackHoleMove : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public AnimationCurve SpeedCurve;

	public float timer = 0f;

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
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			timer += Time.deltaTime / 180f;
			float x = SpeedCurve.Evaluate(timer);
			GetComponent<Rigidbody>().MovePosition(new Vector3(x, 5f, 0f));
			if (timer >= 1f)
			{
				timer = 0f;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			timer = 0f;
		}
	}
}
