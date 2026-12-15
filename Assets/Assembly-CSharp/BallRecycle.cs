using UnityEngine;

public class BallRecycle : MonoBehaviour
{
	private GameObject _ball;

	private Vector3 _ballStartPosition;

	private Rigidbody _ballRigidbody;

	public float BallRecycleTime = 0f;

	private float _timer;

	private void Start()
	{
		_ball = GameObject.Find("Ball");
		_ballStartPosition = _ball.transform.position;
		_ballRigidbody = _ball.GetComponent<Rigidbody>();
	}

	private void OnTriggerStay(Collider other)
	{
		if (other != null && other.name.StartsWith("Ball"))
		{
			_timer += GreenUtility.DeltaTime;
			if (_timer >= BallRecycleTime)
			{
				other.transform.SetPositionAndRotation(_ballStartPosition, Quaternion.Euler(0f, 0f, 0f));
				_ballRigidbody.velocity *= 0f;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name.StartsWith("Ball"))
		{
			_timer = 0f;
		}
	}
}
