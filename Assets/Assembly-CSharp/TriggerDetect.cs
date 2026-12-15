using UnityEngine;

public class TriggerDetect : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public GameObject _panel;

	private Rigidbody _rigidbody;

	public AnimationCurve _AddForceCurve;

	private float forceCurveValue;

	private bool _isStartMove;

	private float _ballStayTimer;

	public float isNagtiveNumber = -1f;

	private float _treasureValueTimer = 0f;

	private bool _isChangeTreasure = false;

	private Treasure _treasure;

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		_rigidbody = _panel.GetComponent<Rigidbody>();
		_treasure = Object.FindObjectOfType<Treasure>();
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.name.StartsWith("Ball"))
		{
			if (_ballStayTimer <= 1.5f)
			{
				_ballStayTimer += GreenUtility.DeltaTime;
				return;
			}
			_ballStayTimer = 0f;
			_isStartMove = true;
		}
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (_isStartMove)
		{
			if (forceCurveValue <= 1f)
			{
				forceCurveValue += GreenUtility.DeltaTime;
				_rigidbody.MoveRotation(Quaternion.Euler(isNagtiveNumber * 75f * _AddForceCurve.Evaluate(forceCurveValue), 0f, 0f));
				_isChangeTreasure = true;
			}
			else
			{
				forceCurveValue = 0f;
				_isStartMove = false;
			}
		}
		if (_isChangeTreasure)
		{
			if (_treasureValueTimer <= 5f)
			{
				_treasureValueTimer += GreenUtility.DeltaTime;
				_treasure.score = 3;
			}
			else
			{
				_treasureValueTimer = 0f;
				_treasure.score = 1;
				_isChangeTreasure = false;
			}
		}
	}
}
