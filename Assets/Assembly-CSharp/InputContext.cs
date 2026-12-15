using System;
using Entitas;

public sealed class InputContext : Context<InputEntity>
{
	public InputContext()
		: base(0, 0, new ContextInfo("Input", InputComponentsLookup.componentNames, InputComponentsLookup.componentTypes), (Func<IEntity, IAERC>)((IEntity entity) => new SafeAERC(entity)), (Func<InputEntity>)(() => new InputEntity()))
	{
	}
}
