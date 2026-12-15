using UnityEngine;

public class TongueMove : MonoBehaviour
{
	public AnimationCurve RotationCurve;

	public int Frequency = 4;

	public float timer = -1f;

	private void Start()
	{
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			timer += Time.deltaTime / (float)Frequency;
			float z = RotationCurve.Evaluate(timer);
			base.transform.rotation = Quaternion.Euler(0f, 0f, z);
			if (timer >= 1f)
			{
				timer = -1f;
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			timer = -1f;
			base.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}
}
