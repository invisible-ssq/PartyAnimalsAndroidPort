using System.Collections.Generic;
using UnityEngine;

public class TRMove : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public float Timer = 0f;

	public AnimationCurve SpeedCurve;

	public int count = 0;

	public List<GameObject> doors;

	public List<Vector3> oriPositions;

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		for (int i = 0; i < 4; i++)
		{
			oriPositions.Add(doors[i].GetComponent<Transform>().position);
		}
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
			Timer += Time.deltaTime / 120f;
		}
		float x = SpeedCurve.Evaluate(Timer);
		GetComponent<Rigidbody>().MovePosition(new Vector3(x, 0f, 0f));
		if (base.transform.position.x <= -92f)
		{
			base.transform.position = new Vector3(92f, 0f, 0f);
			Timer = 0f;
			for (int i = 0; i < 4; i++)
			{
				doors[i].GetComponent<Transform>().position = oriPositions[i];
			}
		}
	}
}
