public class CustomBehaviour : NetworkBehaviour
{
	protected virtual void Awake()
	{
		TestUiManager.s_AllCustomBehaviour.Add(this);
	}

	public virtual void CustomFixedUpdate()
	{
	}
}
