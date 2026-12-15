using System.Collections.Generic;
using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class ConfigDataDictFormatter : IMessagePackFormatter<ConfigDataDict>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, ConfigDataDict value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 12);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, AccountPortrait>>().Serialize(ref bytes, offset, value.accountPortrait, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, AdditiveScene>>().Serialize(ref bytes, offset, value.additiveScene, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<int, AiDeathMatchDispositionConfig>>().Serialize(ref bytes, offset, value.aiDeathMatchDispositionConfig, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<int, AiSceneAotLoadData>>().Serialize(ref bytes, offset, value.aiSceneAotLoadData, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, GameConfig>>().Serialize(ref bytes, offset, value.gameConfig, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<int, LevelExperience>>().Serialize(ref bytes, offset, value.levelExperience, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, RoomListForDebug>>().Serialize(ref bytes, offset, value.roomListForDebug, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<int, SelectableScene>>().Serialize(ref bytes, offset, value.selectableScene, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, Skin>>().Serialize(ref bytes, offset, value.skin, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, SkinParameter>>().Serialize(ref bytes, offset, value.skinParameter, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<int, SoundConfig>>().Serialize(ref bytes, offset, value.soundConfig, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<Dictionary<string, global::ConfigData.Weapon>>().Serialize(ref bytes, offset, value.weapon, formatterResolver);
		return offset - num;
	}

	public ConfigDataDict Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		Dictionary<string, AccountPortrait> accountPortrait = null;
		Dictionary<string, AdditiveScene> additiveScene = null;
		Dictionary<int, AiDeathMatchDispositionConfig> aiDeathMatchDispositionConfig = null;
		Dictionary<int, AiSceneAotLoadData> aiSceneAotLoadData = null;
		Dictionary<string, GameConfig> gameConfig = null;
		Dictionary<int, LevelExperience> levelExperience = null;
		Dictionary<string, RoomListForDebug> roomListForDebug = null;
		Dictionary<int, SelectableScene> selectableScene = null;
		Dictionary<string, Skin> skin = null;
		Dictionary<string, SkinParameter> skinParameter = null;
		Dictionary<int, SoundConfig> soundConfig = null;
		Dictionary<string, global::ConfigData.Weapon> weapon = null;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				accountPortrait = formatterResolver.GetFormatterWithVerify<Dictionary<string, AccountPortrait>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				additiveScene = formatterResolver.GetFormatterWithVerify<Dictionary<string, AdditiveScene>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				aiDeathMatchDispositionConfig = formatterResolver.GetFormatterWithVerify<Dictionary<int, AiDeathMatchDispositionConfig>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 3:
				aiSceneAotLoadData = formatterResolver.GetFormatterWithVerify<Dictionary<int, AiSceneAotLoadData>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 4:
				gameConfig = formatterResolver.GetFormatterWithVerify<Dictionary<string, GameConfig>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 5:
				levelExperience = formatterResolver.GetFormatterWithVerify<Dictionary<int, LevelExperience>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 6:
				roomListForDebug = formatterResolver.GetFormatterWithVerify<Dictionary<string, RoomListForDebug>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 7:
				selectableScene = formatterResolver.GetFormatterWithVerify<Dictionary<int, SelectableScene>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 8:
				skin = formatterResolver.GetFormatterWithVerify<Dictionary<string, Skin>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 9:
				skinParameter = formatterResolver.GetFormatterWithVerify<Dictionary<string, SkinParameter>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 10:
				soundConfig = formatterResolver.GetFormatterWithVerify<Dictionary<int, SoundConfig>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 11:
				weapon = formatterResolver.GetFormatterWithVerify<Dictionary<string, global::ConfigData.Weapon>>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		ConfigDataDict configDataDict = new ConfigDataDict();
		configDataDict.accountPortrait = accountPortrait;
		configDataDict.additiveScene = additiveScene;
		configDataDict.aiDeathMatchDispositionConfig = aiDeathMatchDispositionConfig;
		configDataDict.aiSceneAotLoadData = aiSceneAotLoadData;
		configDataDict.gameConfig = gameConfig;
		configDataDict.levelExperience = levelExperience;
		configDataDict.roomListForDebug = roomListForDebug;
		configDataDict.selectableScene = selectableScene;
		configDataDict.skin = skin;
		configDataDict.skinParameter = skinParameter;
		configDataDict.soundConfig = soundConfig;
		configDataDict.weapon = weapon;
		return configDataDict;
	}
}
