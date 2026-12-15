using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class AccountPortraitFormatter : IMessagePackFormatter<AccountPortrait>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, AccountPortrait value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.name, formatterResolver);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.getWay);
		return offset - num;
	}

	public AccountPortrait Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string name = null;
		int getWay = 0;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				getWay = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		AccountPortrait accountPortrait = new AccountPortrait();
		accountPortrait.name = name;
		accountPortrait.getWay = getWay;
		return accountPortrait;
	}
}
