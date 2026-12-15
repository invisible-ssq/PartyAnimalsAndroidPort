using Impact.Materials;
using UnityEngine;

namespace Impact.Objects;

public abstract class ImpactObjectBase : MonoBehaviour, IImpactObject
{
	[SerializeField]
	protected int _priority;

	public int Priority
	{
		get
		{
			return _priority;
		}
		set
		{
			_priority = value;
		}
	}

	public GameObject GameObject => base.gameObject;

	protected virtual void Awake()
	{
		AddImpactObjectToDic();
	}

	protected virtual void OnDestroy()
	{
		if (ImpactManagerInstance.GetInstance(createIfNull: false) != null)
		{
			ImpactManagerInstance.GetInstance().RemoveImpactObjectOnDic(base.gameObject);
		}
	}

	public virtual VelocityData GetVelocityDataAtPoint(Vector3 point)
	{
		return default(VelocityData);
	}

	public virtual Vector3 GetContactPointRelativePosition(Vector3 point)
	{
		return base.transform.InverseTransformPoint(point);
	}

	public abstract int GetMaterialCompositionNonAlloc(Vector3 point, ImpactMaterialComposition[] results);

	public abstract IImpactMaterial GetPrimaryMaterial(Vector3 point);

	public abstract IImpactMaterial GetPrimaryMaterial();

	public void AddImpactObjectToDic()
	{
		ImpactManagerInstance.GetInstance().AddImpactObjectToDic(base.gameObject, this);
	}
}
