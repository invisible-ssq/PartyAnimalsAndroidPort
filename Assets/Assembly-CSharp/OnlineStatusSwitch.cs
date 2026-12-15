using Ui;

public class OnlineStatusSwitch : SbBehaviour, SwitchOnOff.IStateChangedCallbacks
{
	public SwitchOnOff switchOnOff;

	protected override void Awake()
	{
		base.Awake();
		switchOnOff.AddStateChangedCallback(this);
	}

	protected override void Start()
	{
		base.Start();
		switchOnOff.SetState(SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.isInvisible);
		AddButtonSubmittedAction(switchOnOff.InvokeButtonSubmit);
	}

	void SwitchOnOff.IStateChangedCallbacks.OnStateChanged(SwitchOnOff switchOnOff, bool newState)
	{
		SingletonMonoBehaviour<PlayerOnlineStateManager>.singleton.isInvisible = newState;
		switchOnOff.TweenToState(newState);
	}
}
