using System.Text;
using UnityEngine;

namespace Recreate.Scripts.Network.Account;

public class Item
{
	public enum Type
	{
		Item,
		Skin,
		Avatar,
		Unknown
	}

	public string shortCode;

	public string name;

	public string description;

	public Type type;

	public Item()
	{
	}

	public Item(Item item)
	{
		shortCode = item.shortCode;
		name = item.name;
		description = item.description;
		type = item.type;
	}

	private Type ConvertStringToType(string s)
	{
		switch (s)
		{
		case "item":
			return Type.Item;
		case "skin":
			return Type.Skin;
		case "avatar":
			return Type.Avatar;
		default:
			Debug.LogWarningFormat("Item.ConvertStringToType: unknown item type = {0}", s);
			return Type.Unknown;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("shortCode:{0}", shortCode);
		stringBuilder.AppendFormat(", name:{0}", name);
		stringBuilder.AppendFormat(", description:{0}", description);
		stringBuilder.AppendFormat(", type:{0}", type);
		return stringBuilder.ToString();
	}
}
