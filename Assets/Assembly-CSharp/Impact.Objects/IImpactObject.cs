using Impact.Materials;
using UnityEngine;

namespace Impact.Objects;

public interface IImpactObject
{
	int Priority { get; }

	GameObject GameObject { get; }

	int GetMaterialCompositionNonAlloc(Vector3 point, ImpactMaterialComposition[] results);

	IImpactMaterial GetPrimaryMaterial(Vector3 point);

	IImpactMaterial GetPrimaryMaterial();

	VelocityData GetVelocityDataAtPoint(Vector3 contactPoint);

	Vector3 GetContactPointRelativePosition(Vector3 point);
}
