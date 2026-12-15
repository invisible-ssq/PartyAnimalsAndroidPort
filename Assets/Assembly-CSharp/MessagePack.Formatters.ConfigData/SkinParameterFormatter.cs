using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class SkinParameterFormatter : IMessagePackFormatter<SkinParameter>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, SkinParameter value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteArrayHeader(ref bytes, offset, 18);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.maxHealth);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.maxPower);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.powerConsumptionSpeed);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.powerRegenerationSpeed);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.healthRecoverSpeed);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.dizzyRecoverSpeed);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.antiElectrifiedMinDuration);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.antiElectrifiedMaxDuration);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.antiElectrifiedRiseSpeed);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.antiElectrifiedDropSpeed);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.customBankName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.standingId, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.walkingId, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.runningId, formatterResolver);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.useDefaultSound);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.speedThresholdL1);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.speedThresholdL2);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.speedThresholdL3);
		return offset - num;
	}

	public SkinParameter Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int maxHealth = 0;
		int maxPower = 0;
		int powerConsumptionSpeed = 0;
		int powerRegenerationSpeed = 0;
		int healthRecoverSpeed = 0;
		int dizzyRecoverSpeed = 0;
		int antiElectrifiedMinDuration = 0;
		int antiElectrifiedMaxDuration = 0;
		int antiElectrifiedRiseSpeed = 0;
		int antiElectrifiedDropSpeed = 0;
		string customBankName = null;
		string standingId = null;
		string walkingId = null;
		string runningId = null;
		bool useDefaultSound = false;
		float speedThresholdL = 0f;
		float speedThresholdL2 = 0f;
		float speedThresholdL3 = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				maxHealth = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				maxPower = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 2:
				powerConsumptionSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 3:
				powerRegenerationSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 4:
				healthRecoverSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 5:
				dizzyRecoverSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 6:
				antiElectrifiedMinDuration = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 7:
				antiElectrifiedMaxDuration = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 8:
				antiElectrifiedRiseSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 9:
				antiElectrifiedDropSpeed = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 10:
				customBankName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 11:
				standingId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 12:
				walkingId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 13:
				runningId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 14:
				useDefaultSound = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 15:
				speedThresholdL = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 16:
				speedThresholdL2 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 17:
				speedThresholdL3 = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		SkinParameter skinParameter = new SkinParameter();
		skinParameter.maxHealth = maxHealth;
		skinParameter.maxPower = maxPower;
		skinParameter.powerConsumptionSpeed = powerConsumptionSpeed;
		skinParameter.powerRegenerationSpeed = powerRegenerationSpeed;
		skinParameter.healthRecoverSpeed = healthRecoverSpeed;
		skinParameter.dizzyRecoverSpeed = dizzyRecoverSpeed;
		skinParameter.antiElectrifiedMinDuration = antiElectrifiedMinDuration;
		skinParameter.antiElectrifiedMaxDuration = antiElectrifiedMaxDuration;
		skinParameter.antiElectrifiedRiseSpeed = antiElectrifiedRiseSpeed;
		skinParameter.antiElectrifiedDropSpeed = antiElectrifiedDropSpeed;
		skinParameter.customBankName = customBankName;
		skinParameter.standingId = standingId;
		skinParameter.walkingId = walkingId;
		skinParameter.runningId = runningId;
		skinParameter.useDefaultSound = useDefaultSound;
		skinParameter.speedThresholdL1 = speedThresholdL;
		skinParameter.speedThresholdL2 = speedThresholdL2;
		skinParameter.speedThresholdL3 = speedThresholdL3;
		return skinParameter;
	}
}
