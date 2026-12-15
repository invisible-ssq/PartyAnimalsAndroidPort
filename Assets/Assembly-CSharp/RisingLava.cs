using System.Collections;
using UnityEngine;

public class RisingLava : MonoBehaviour
{
	public float HighestLevel;

	public float LowestLevel;

	public float CurrentLevel;

	public float MovingDirection;

	private bool isMoving = true;

	private bool isCountDown = false;

	public void Start()
	{
		MovingDirection = 1f;
	}

	public void FixedUpdate()
	{
		if (!isCountDown && CurrentLevel >= HighestLevel)
		{
			isMoving = false;
			MovingDirection = -1f;
			StartCoroutine(CountDown(Random.Range(5, 20)));
			isCountDown = true;
		}
		else if (!isCountDown && CurrentLevel <= LowestLevel)
		{
			isMoving = false;
			MovingDirection = 1f;
			StartCoroutine(CountDown(Random.Range(20, 30)));
			isCountDown = true;
		}
		if (isMoving)
		{
			base.transform.position += new Vector3(0f, 0.01f * MovingDirection, 0f);
			CurrentLevel = base.transform.position.y;
		}
	}

	private IEnumerator CountDown(float Time)
	{
		yield return new WaitForSeconds(Time);
		isMoving = true;
		yield return new WaitForSeconds(1f);
		isCountDown = false;
	}
}
