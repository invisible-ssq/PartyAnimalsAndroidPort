using System;
using Impact.Objects;

namespace Impact.Interactions;

public interface IInteractionResult : IDisposable
{
	bool IsValid { get; }

	void Process(IImpactObject parent, bool continuous);
}
