using UnityEngine;

public class WaterWheel : NetworkBehaviour, GameStateManager.IGamePhaseChangeCallBacks, GreenBehaviour.IGreenBehaviour
{
	public Rigidbody rb;

	public float spinSpeed = 0.1f;

	public float spinAngle = 0f;

	[SyncField]
	public float rotateValue;

	public void Awake()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	public void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (spinAngle < 180f)
		{
			spinAngle += 1f * Time.fixedDeltaTime;
		}
		else
		{
			spinAngle = 0f;
		}
		spinSpeed += 0.038f * Time.fixedDeltaTime;
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			rotateValue = (0f - spinAngle) * spinSpeed;
		}
		rb.MoveRotation(Quaternion.Euler(rotateValue, 0f, 90f));
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Ending)
		{
			spinSpeed = 5f;
		}
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
