using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class SelectableSceneFormatter : IMessagePackFormatter<SelectableScene>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, SelectableScene value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 6);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.sceneName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.disPlayName, formatterResolver);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.isTeamMode);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameModeType, formatterResolver);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.isFormalMap);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameMode, formatterResolver);
		return offset - num;
	}

	public SelectableScene Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		string sceneName = null;
		string disPlayName = null;
		bool isTeamMode = false;
		string gameModeType = null;
		bool isFormalMap = false;
		string gameMode = null;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				sceneName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 1:
				disPlayName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				isTeamMode = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 3:
				gameModeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 4:
				isFormalMap = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 5:
				gameMode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		SelectableScene selectableScene = new SelectableScene();
		selectableScene.sceneName = sceneName;
		selectableScene.disPlayName = disPlayName;
		selectableScene.isTeamMode = isTeamMode;
		selectableScene.gameModeType = gameModeType;
		selectableScene.isFormalMap = isFormalMap;
		selectableScene.gameMode = gameMode;
		return selectableScene;
	}
}
