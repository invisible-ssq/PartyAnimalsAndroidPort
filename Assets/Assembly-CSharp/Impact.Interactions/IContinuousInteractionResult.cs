using System;

namespace Impact.Interactions;

public interface IContinuousInteractionResult : IInteractionResult, IDisposable
{
	long Key { get; set; }

	bool IsAlive { get; }

	void FixedUpdate();

	void KeepAlive(IInteractionResult newResult);
}
