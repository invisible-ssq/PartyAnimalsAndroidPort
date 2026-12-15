using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class AiDeathMatchDispositionConfigFormatter : IMessagePackFormatter<AiDeathMatchDispositionConfig>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, AiDeathMatchDispositionConfig value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 8);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.map, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameType, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.disposition, formatterResolver);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.attackPreferScale);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.fleePreferScale);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.deadZonePreferScale);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.throwPreferScale);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.grabWeaponPreferScale);
		return offset - num;
	}

	public AiDeathMatchDispositionConfig Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string map = null;
		string gameType = null;
		string disposition = null;
		float attackPreferScale = 0f;
		float fleePreferScale = 0f;
		float deadZonePreferScale = 0f;
		float throwPreferScale = 0f;
		float grabWeaponPreferScale = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				map = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				gameType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				disposition = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 3:
				attackPreferScale = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 4:
				fleePreferScale = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 5:
				deadZonePreferScale = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 6:
				throwPreferScale = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 7:
				grabWeaponPreferScale = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		AiDeathMatchDispositionConfig aiDeathMatchDispositionConfig = new AiDeathMatchDispositionConfig();
		aiDeathMatchDispositionConfig.map = map;
		aiDeathMatchDispositionConfig.gameType = gameType;
		aiDeathMatchDispositionConfig.disposition = disposition;
		aiDeathMatchDispositionConfig.attackPreferScale = attackPreferScale;
		aiDeathMatchDispositionConfig.fleePreferScale = fleePreferScale;
		aiDeathMatchDispositionConfig.deadZonePreferScale = deadZonePreferScale;
		aiDeathMatchDispositionConfig.throwPreferScale = throwPreferScale;
		aiDeathMatchDispositionConfig.grabWeaponPreferScale = grabWeaponPreferScale;
		return aiDeathMatchDispositionConfig;
	}
}
