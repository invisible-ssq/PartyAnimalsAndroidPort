using Bolt;
using Network;

public class CustomizedDebuffNetworkEntity : BaseNetworkEntity<IDebuffBoxState>
{
	private IDebuffBoxState m_DebuffBoxState;

	private bool isAttached;

	private CustomizedDebuff m_CustomizedDebuff;

	protected override void Awake()
	{
		base.Awake();
		m_CustomizedDebuff = GetComponent<CustomizedDebuff>();
	}

	private void Start()
	{
		if (BoltNetwork.isClient)
		{
			m_CustomizedDebuff.isDisabled = true;
		}
	}

	protected void Update()
	{
		if (BoltNetwork.isServer && isAttached)
		{
			m_DebuffBoxState.Scale = m_CustomizedDebuff.transform.localScale;
		}
	}

	public override void Attached()
	{
		base.Attached();
		m_DebuffBoxState = base.state;
		isAttached = true;
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("Scale", OnScaleChangedC);
		}
	}

	private void OnScaleChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IDebuffBoxState debuffBoxState = (IDebuffBoxState)state;
		if (!m_CustomizedDebuff.sleep)
		{
			m_CustomizedDebuff.transform.localScale = debuffBoxState.Scale;
		}
	}

	public bool IsDestroyable()
	{
		return false;
	}
}
