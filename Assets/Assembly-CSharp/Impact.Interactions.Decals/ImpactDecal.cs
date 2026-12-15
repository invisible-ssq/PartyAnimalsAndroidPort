using Impact.Utility;
using UnityEngine;

namespace Impact.Interactions.Decals;

[AddComponentMenu("Impact/Impact Decal")]
public class ImpactDecal : ImpactDecalBase
{
	[SerializeField]
	private int _poolSize = 50;

	[SerializeField]
	private float _decalDistance = 0.01f;

	[SerializeField]
	private bool _parentToObject = true;

	private DestroyMessenger parentObject;

	public override int PoolSize
	{
		get
		{
			return _poolSize;
		}
		set
		{
			_poolSize = value;
		}
	}

	public float DecalDistance
	{
		get
		{
			return _decalDistance;
		}
		set
		{
			_decalDistance = value;
		}
	}

	public bool ParentToObject
	{
		get
		{
			return _parentToObject;
		}
		set
		{
			_parentToObject = value;
		}
	}

	public override void SetupDecal(DecalInteractionResult interactionResult, Vector3 point, Vector3 normal)
	{
		base.transform.position = point + normal * _decalDistance;
		base.transform.rotation = Quaternion.LookRotation(-normal);
		base.transform.Rotate(new Vector3(0f, 0f, Random.value * 360f), Space.Self);
		if (ParentToObject && (bool)interactionResult.OriginalData.OtherObject)
		{
			base.transform.SetParent(interactionResult.OriginalData.OtherObject.transform);
			parentObject = interactionResult.OriginalData.OtherObject.GetOrAddComponent<DestroyMessenger>();
			parentObject.OnDestroyed += onParentDestroyed;
		}
		else
		{
			base.transform.SetParent(base.OriginalParent, worldPositionStays: true);
		}
	}

	private void onParentDestroyed()
	{
		MakeAvailable();
	}

	public override void Retrieve()
	{
		if ((bool)parentObject)
		{
			parentObject.OnDestroyed -= onParentDestroyed;
		}
		parentObject = null;
		base.Retrieve();
	}

	public override void MakeAvailable()
	{
		if ((bool)parentObject)
		{
			parentObject.OnDestroyed -= onParentDestroyed;
		}
		parentObject = null;
		base.MakeAvailable();
	}
}
