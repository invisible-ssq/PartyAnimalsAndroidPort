using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class AiSceneAotLoadDataFormatter : IMessagePackFormatter<AiSceneAotLoadData>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, AiSceneAotLoadData value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 10);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.map, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.gameType, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.sceneCtrl, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.aiModule, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.assetBundle_NavMesh, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.assetBundle_HeightMap, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.aiCtrlType_HostedAi, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.aiCtrlType_Ai, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.aiCtrlType_HostedCtrl, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.aiCtrlType_Ctrl, formatterResolver);
		return offset - num;
	}

	public AiSceneAotLoadData Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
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
		string sceneCtrl = null;
		string aiModule = null;
		string assetBundle_NavMesh = null;
		string assetBundle_HeightMap = null;
		string aiCtrlType_HostedAi = null;
		string aiCtrlType_Ai = null;
		string aiCtrlType_HostedCtrl = null;
		string aiCtrlType_Ctrl = null;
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
				sceneCtrl = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 3:
				aiModule = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 4:
				assetBundle_NavMesh = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 5:
				assetBundle_HeightMap = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 6:
				aiCtrlType_HostedAi = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 7:
				aiCtrlType_Ai = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 8:
				aiCtrlType_HostedCtrl = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 9:
				aiCtrlType_Ctrl = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		AiSceneAotLoadData aiSceneAotLoadData = new AiSceneAotLoadData();
		aiSceneAotLoadData.map = map;
		aiSceneAotLoadData.gameType = gameType;
		aiSceneAotLoadData.sceneCtrl = sceneCtrl;
		aiSceneAotLoadData.aiModule = aiModule;
		aiSceneAotLoadData.assetBundle_NavMesh = assetBundle_NavMesh;
		aiSceneAotLoadData.assetBundle_HeightMap = assetBundle_HeightMap;
		aiSceneAotLoadData.aiCtrlType_HostedAi = aiCtrlType_HostedAi;
		aiSceneAotLoadData.aiCtrlType_Ai = aiCtrlType_Ai;
		aiSceneAotLoadData.aiCtrlType_HostedCtrl = aiCtrlType_HostedCtrl;
		aiSceneAotLoadData.aiCtrlType_Ctrl = aiCtrlType_Ctrl;
		return aiSceneAotLoadData;
	}
}
