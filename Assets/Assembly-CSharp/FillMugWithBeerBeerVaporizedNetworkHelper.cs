using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class FillMugWithBeerBeerVaporizedNetworkHelper : PrimitiveTypeNetworkHelper
{
	public FillMugWithBeer targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "BeerVaporized";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<FillMugWithBeer>();
		FieldInfo field = typeof(FillMugWithBeer).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.BeerVaporized = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.BeerVaporized;
	}
}
