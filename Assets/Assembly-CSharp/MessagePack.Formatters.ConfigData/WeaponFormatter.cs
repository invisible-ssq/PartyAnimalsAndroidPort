using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class WeaponFormatter : IMessagePackFormatter<global::ConfigData.Weapon>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, global::ConfigData.Weapon value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.assetBundleName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameObjectName, formatterResolver);
		return offset - num;
	}

	public global::ConfigData.Weapon Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string assetBundleName = null;
		string gameObjectName = null;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				assetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				gameObjectName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		global::ConfigData.Weapon weapon = new global::ConfigData.Weapon();
		weapon.assetBundleName = assetBundleName;
		weapon.gameObjectName = gameObjectName;
		return weapon;
	}
}
