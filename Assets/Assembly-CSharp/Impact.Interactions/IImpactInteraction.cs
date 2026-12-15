namespace Impact.Interactions;

public interface IImpactInteraction
{
	IInteractionResult GetInteractionResult<T>(T interactionData) where T : IInteractionData;

	void Preload();
}
