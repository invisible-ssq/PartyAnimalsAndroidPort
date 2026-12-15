using UnityEngine;

namespace Impact.Interactions;

public abstract class ImpactInteractionBase : ScriptableObject, IImpactInteraction
{
	public abstract IInteractionResult GetInteractionResult<T>(T interactionData) where T : IInteractionData;

	public abstract void Preload();
}
