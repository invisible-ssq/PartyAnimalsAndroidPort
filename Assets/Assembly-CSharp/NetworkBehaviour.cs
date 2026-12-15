using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class NetworkBehaviour : MonoBehaviour
{
	protected virtual void OnEnable()
	{
		List<FieldInfo> list = (from field in GetType().GetFields()
			where field.IsDefined(typeof(SyncFieldAttribute), inherit: false)
			select field).ToList();
		string text = GetType().Name;
		foreach (FieldInfo item in list)
		{
			string typeName = text + UpperFirst(item.Name) + "NetworkHelper";
			Type type = Type.GetType(typeName);
			if (type != null)
			{
				base.gameObject.AddComponent(type);
			}
		}
	}

	private string UpperFirst(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		if (char.IsLower(str, 0))
		{
			str = char.ToUpperInvariant(str[0]) + str.Substring(1);
		}
		return str;
	}
}
