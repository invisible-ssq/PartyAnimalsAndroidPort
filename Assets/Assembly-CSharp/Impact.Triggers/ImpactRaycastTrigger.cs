using Impact.Materials;
using Impact.Objects;
using UnityEngine;

namespace Impact.Triggers;

public static class ImpactRaycastTrigger
{
	public static void Trigger(RaycastHit hit, ImpactTagMask tagMask, Vector3 velocity, GameObject fromObject, int interactionType, bool useMaterialComposition)
	{
		InteractionData interactionData = default(InteractionData);
		interactionData.TagMask = tagMask;
		interactionData.InteractionType = interactionType;
		interactionData.Velocity = velocity;
		interactionData.ThisObject = fromObject;
		Trigger(interactionData, hit, useMaterialComposition);
	}

	public static void Trigger<T>(T interactionData, RaycastHit hit, bool useMaterialComposition) where T : IInteractionData
	{
		interactionData.OtherObject = hit.collider.gameObject;
		interactionData.Point = hit.point;
		interactionData.Normal = hit.normal;
		interactionData.CompositionValue = 1f;
		ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(interactionData.OtherObject, out var impactObject);
		int physicsMaterialId = 0;
		if (ImpactManagerInstance.UseMaterialMapping && hit.collider.sharedMaterial != null)
		{
			physicsMaterialId = hit.collider.sharedMaterial.GetInstanceID();
		}
		triggerOnHitObject(interactionData, impactObject, physicsMaterialId, useMaterialComposition);
	}

	public static void Trigger2D(RaycastHit2D hit, ImpactTagMask tagMask, Vector3 velocity, GameObject fromObject, int interactionType, bool useMaterialComposition)
	{
		InteractionData interactionData = default(InteractionData);
		interactionData.TagMask = tagMask;
		interactionData.InteractionType = interactionType;
		interactionData.Velocity = velocity;
		interactionData.ThisObject = fromObject;
		Trigger2D(interactionData, hit, useMaterialComposition);
	}

	public static void Trigger2D<T>(T interactionData, RaycastHit2D hit, bool useMaterialComposition) where T : IInteractionData
	{
		interactionData.OtherObject = hit.collider.gameObject;
		interactionData.Point = hit.point;
		interactionData.Normal = hit.normal;
		interactionData.CompositionValue = 1f;
		ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(interactionData.OtherObject, out var impactObject);
		int physicsMaterialId = 0;
		if (ImpactManagerInstance.UseMaterialMapping && hit.collider.sharedMaterial != null)
		{
			physicsMaterialId = hit.collider.sharedMaterial.GetInstanceID();
		}
		triggerOnHitObject(interactionData, impactObject, physicsMaterialId, useMaterialComposition);
	}

	private static void triggerOnHitObject<T>(T interactionData, IImpactObject otherObject, int physicsMaterialId, bool useMaterialComposition) where T : IInteractionData
	{
		IImpactMaterial impactMaterial;
		if (otherObject != null)
		{
			if (useMaterialComposition)
			{
				int materialCompositionNonAlloc = otherObject.GetMaterialCompositionNonAlloc(interactionData.Point, ImpactManagerInstance.MaterialCompositionBuffer);
				for (int i = 0; i < materialCompositionNonAlloc; i++)
				{
					ImpactMaterialComposition impactMaterialComposition = ImpactManagerInstance.MaterialCompositionBuffer[i];
					if (impactMaterialComposition.CompositionValue > 0f)
					{
						IInteractionData interactionData2 = interactionData.Clone();
						interactionData2.CompositionValue = impactMaterialComposition.CompositionValue;
						ImpactManagerInstance.ProcessInteraction(interactionData2, impactMaterialComposition.Material, otherObject);
					}
				}
			}
			else
			{
				ImpactManagerInstance.ProcessInteraction(interactionData, otherObject);
			}
		}
		else if (ImpactManagerInstance.UseMaterialMapping && ImpactManagerInstance.TryGetImpactMaterialFromMapping(physicsMaterialId, out impactMaterial))
		{
			ImpactManagerInstance.ProcessInteraction(interactionData, impactMaterial, null);
		}
	}

	public static void Trigger(RaycastHit hit, IImpactObject impactObject, Vector3 velocity, int interactionType, bool useMaterialComposition)
	{
		InteractionData interactionData = default(InteractionData);
		interactionData.InteractionType = interactionType;
		interactionData.Velocity = velocity;
		interactionData.ThisObject = impactObject.GameObject;
		Trigger(interactionData, hit, impactObject, useMaterialComposition);
	}

	public static void Trigger<T>(T interactionData, RaycastHit hit, IImpactObject impactObject, bool useMaterialComposition) where T : IInteractionData
	{
		interactionData.Point = hit.point;
		interactionData.Normal = hit.normal;
		interactionData.OtherObject = hit.collider.gameObject;
		interactionData.CompositionValue = 1f;
		ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(interactionData.OtherObject, out var impactObject2);
		int physicsMaterialId = 0;
		if (ImpactManagerInstance.UseMaterialMapping && hit.collider.sharedMaterial != null)
		{
			physicsMaterialId = hit.collider.sharedMaterial.GetInstanceID();
		}
		triggerOnRaycastingObject(interactionData, impactObject, impactObject2, physicsMaterialId, useMaterialComposition);
	}

	public static void Trigger2D(RaycastHit2D hit, IImpactObject impactObject, Vector3 velocity, int interactionType, bool useMaterialComposition)
	{
		InteractionData interactionData = default(InteractionData);
		interactionData.InteractionType = interactionType;
		interactionData.Velocity = velocity;
		interactionData.ThisObject = impactObject.GameObject;
		Trigger2D(interactionData, hit, impactObject, useMaterialComposition);
	}

	public static void Trigger2D<T>(T interactionData, RaycastHit2D hit, IImpactObject impactObject, bool useMaterialComposition) where T : IInteractionData
	{
		interactionData.Point = hit.point;
		interactionData.Normal = hit.normal;
		interactionData.OtherObject = hit.collider.gameObject;
		interactionData.CompositionValue = 1f;
		ImpactManagerInstance.GetInstance().GetImpactObjectByGameObject(interactionData.OtherObject, out var impactObject2);
		int physicsMaterialId = 0;
		if (ImpactManagerInstance.UseMaterialMapping && hit.collider.sharedMaterial != null)
		{
			physicsMaterialId = hit.collider.sharedMaterial.GetInstanceID();
		}
		triggerOnRaycastingObject(interactionData, impactObject, impactObject2, physicsMaterialId, useMaterialComposition);
	}

	private static void triggerOnRaycastingObject<T>(T interactionData, IImpactObject impactObject, IImpactObject otherObject, int physicsMaterialId, bool useMaterialComposition) where T : IInteractionData
	{
		if (otherObject != null)
		{
			if (useMaterialComposition)
			{
				int materialCompositionNonAlloc = otherObject.GetMaterialCompositionNonAlloc(interactionData.Point, ImpactManagerInstance.MaterialCompositionBuffer);
				for (int i = 0; i < materialCompositionNonAlloc; i++)
				{
					ImpactMaterialComposition impactMaterialComposition = ImpactManagerInstance.MaterialCompositionBuffer[i];
					if (impactMaterialComposition.CompositionValue > 0f)
					{
						IInteractionData interactionData2 = interactionData.Clone();
						interactionData2.CompositionValue = impactMaterialComposition.CompositionValue;
						interactionData2.TagMask = impactMaterialComposition.Material.MaterialTagsMask;
						ImpactManagerInstance.ProcessInteraction(interactionData2, impactObject);
					}
				}
			}
			else
			{
				IImpactMaterial impactMaterial = otherObject.GetPrimaryMaterial(interactionData.Point);
				if (impactMaterial != null || (ImpactManagerInstance.UseMaterialMapping && ImpactManagerInstance.TryGetImpactMaterialFromMapping(physicsMaterialId, out impactMaterial)))
				{
					interactionData.TagMask = impactMaterial.MaterialTagsMask;
				}
				ImpactManagerInstance.ProcessInteraction(interactionData, impactObject);
			}
		}
		else if (ImpactManagerInstance.UseMaterialMapping)
		{
			if (ImpactManagerInstance.TryGetImpactMaterialFromMapping(physicsMaterialId, out var impactMaterial2))
			{
				interactionData.TagMask = impactMaterial2.MaterialTagsMask;
			}
			ImpactManagerInstance.ProcessInteraction(interactionData, impactObject);
		}
	}
}
