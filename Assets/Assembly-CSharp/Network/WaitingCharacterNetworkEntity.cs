using Bolt;

namespace Network;

public class WaitingCharacterNetworkEntity : BaseNetworkEntity<IWaitingCharacterState>
{
	private WaitingCharacter m_WaitingCharacter;

	protected override void Awake()
	{
		base.Awake();
		m_WaitingCharacter = base.gameObject.GetComponent<WaitingCharacter>();
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (m_IsAttached && BoltNetwork.isServer)
		{
			base.state.index = m_WaitingCharacter.index;
		}
	}

	private void OnIndexChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IWaitingCharacterState waitingCharacterState = (IWaitingCharacterState)state;
		m_WaitingCharacter.index = waitingCharacterState.index;
	}

	public override void Attached()
	{
		base.Attached();
		if (!BoltNetwork.isServer && BoltNetwork.isClient)
		{
			base.state.AddCallback("index", OnIndexChanged);
		}
	}

	public override void ControlGained()
	{
		base.ControlGained();
		if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton != null)
		{
			SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Add(m_WaitingCharacter);
		}
	}

	public override void ControlLost()
	{
		base.ControlLost();
		if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton != null)
		{
			SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Remove(m_WaitingCharacter);
		}
	}
}
