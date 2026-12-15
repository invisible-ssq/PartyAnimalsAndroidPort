using UnityEngine;

public class HangingBall : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private Rigidbody rb;

	private Vector3 _oldPosition;

	private bool _isNegative = true;

	private float _movingXValue = -5f;

	public AnimationCurve hangingCurve;

	private float _curveTimer = 0f;

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		rb = GetComponent<Rigidbody>();
		_oldPosition = rb.position;
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenFixedUpdate()
	{
		if (_curveTimer <= 4f)
		{
			_curveTimer += GreenUtility.DeltaTime;
			rb.MovePosition(new Vector3(_movingXValue * hangingCurve.Evaluate(_curveTimer), _oldPosition.y, _oldPosition.z));
		}
		else
		{
			_curveTimer = 0f;
		}
	}
}
