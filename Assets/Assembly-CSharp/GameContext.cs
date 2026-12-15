using System;
using Entitas;

public sealed class GameContext : Context<GameEntity>
{
	public GameContext()
		: base(0, 0, new ContextInfo("Game", GameComponentsLookup.componentNames, GameComponentsLookup.componentTypes), (Func<IEntity, IAERC>)((IEntity entity) => new SafeAERC(entity)), (Func<GameEntity>)(() => new GameEntity()))
	{
	}
}
