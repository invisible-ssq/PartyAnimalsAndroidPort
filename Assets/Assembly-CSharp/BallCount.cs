using UnityEngine;
using UnityEngine.UI;

public class BallCount : MonoBehaviour
{
	public int ballcounts;

	public int DeltaWeights;

	public Text textcount;

	private void Start()
	{
		ballcounts = 0;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null)
		{
			if (other.name.StartsWith("Score"))
			{
				ballcounts += 50;
			}
			if (other.name.StartsWith("GreenHip"))
			{
				ballcounts += 33;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null)
		{
			if (other.name.StartsWith("Score"))
			{
				ballcounts -= 50;
			}
			if (other.name.StartsWith("GreenHip"))
			{
				ballcounts -= 33;
				textcount.text = ballcounts.ToString();
			}
		}
	}

	private void Update()
	{
		if (ballcounts > DeltaWeights)
		{
			DeltaWeights++;
		}
		else if (ballcounts < DeltaWeights)
		{
			DeltaWeights--;
		}
		textcount.text = DeltaWeights.ToString();
	}
}
