using UnityEngine;

public class MuseBall : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public AnimationCurve Beats;

	public Rigidbody rb;

	public float Volume;

	private float PlayingTime;

	public float PlayingSpeed;

	private void Start()
	{
		rb = GetComponent<Rigidbody>();
		PlayingTime = 1f;
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(other != null))
		{
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (PlayingTime > 0f)
		{
			rb.AddForce(new Vector3(0f, -1f, 0f) * Beats.Evaluate(PlayingTime) * Volume, ForceMode.Impulse);
			PlayingTime -= 0.01f * PlayingSpeed;
		}
		else
		{
			PlayingTime = 1f;
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}
}
