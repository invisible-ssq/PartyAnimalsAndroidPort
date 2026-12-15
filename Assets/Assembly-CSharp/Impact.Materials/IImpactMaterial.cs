using Impact.Interactions;

namespace Impact.Materials;

public interface IImpactMaterial
{
	ImpactTagMask MaterialTagsMask { get; }

	int GetInteractionResultsNonAlloc<T>(T data, IInteractionResult[] results) where T : IInteractionData;

	void Preload();

	bool HasInteractionWithTagMask(ImpactTagMask tag);
}
