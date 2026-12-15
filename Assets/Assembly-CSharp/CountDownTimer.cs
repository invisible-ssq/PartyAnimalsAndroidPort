using UnityEngine;
using UnityEngine.UI;

public class CountDownTimer : MonoBehaviour
{
	private Text txtTimer;

	private float nextTime = 1f;

	public int second = 180;

	private void Start()
	{
		txtTimer = GetComponent<Text>();
	}

	private void Update()
	{
		if (Time.time >= nextTime && second > 0)
		{
			second--;
			txtTimer.text = $"{second / 60:d2}:{second % 60:d2}";
			nextTime = Time.time + 1f;
		}
	}
}
