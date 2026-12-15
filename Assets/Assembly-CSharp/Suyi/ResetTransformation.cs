using UnityEngine;

namespace Suyi;

public class ResetTransformation : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public bool RoundEndingReset;

	public bool RoundStartReset;

	[Tooltip("Check you want to reset velocity and angular velocity")]
	public bool ResetRigidbody;

	private Vector3 m_Position;

	private Quaternion m_Rotation;

	private Vector3 m_Scale;

	private void Awake()
	{
		m_Position = new Vector3(base.transform.position.x, base.transform.position.y, base.transform.position.z);
		m_Rotation = new Quaternion(base.transform.rotation.x, base.transform.rotation.y, base.transform.rotation.z, base.transform.rotation.w);
		m_Scale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
	}

	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void OnDestroy()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
	}

	public void GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	public void RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if ((RoundEndingReset && roundState == GameStateManager.RoundState.Ending) || (RoundStartReset && roundState == GameStateManager.RoundState.Fighting))
		{
			base.transform.position = m_Position;
			base.transform.rotation = m_Rotation;
			base.transform.localScale = m_Scale;
			if (ResetRigidbody)
			{
				GetComponent<Rigidbody>().velocity = Vector3.zero;
				GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
			}
		}
	}
}
