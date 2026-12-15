public class IdleGamepadAssigner : GamepadAssigner
{
	public override void OnReset()
	{
		RemoveAllPlayerControllers();
		AssignFreeControllersToFirstPlayer();
	}
}
