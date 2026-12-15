using ConfigData;

namespace MessagePack.Formatters.ConfigData;

public sealed class SoundConfigFormatter : IMessagePackFormatter<SoundConfig>, IMessagePackFormatter
{
	public int Serialize(ref byte[] bytes, int offset, SoundConfig value, IFormatterResolver formatterResolver)
	{
		if (value == null)
		{
			return MessagePackBinary.WriteNil(ref bytes, offset);
		}
		int num = offset;
		offset += MessagePackBinary.WriteArrayHeader(ref bytes, offset, 30);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.soundType);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.prefabAssetName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.prefabAssetPath, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.prefabAssetBundleName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioClipName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioClipPath, formatterResolver);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.soundGroup);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioClipAssetBundleName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioMixerGroupName, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioMixerGroupPath, formatterResolver);
		offset += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, offset, value.audioMixerGroupAssetBundleName, formatterResolver);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.soundPlayMode);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.playOnStart);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.isPersist);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.mute);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.bypassEffects);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.bypassListenerEffects);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.bypassReverbZones);
		offset += MessagePackBinary.WriteBoolean(ref bytes, offset, value.loop);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.priority);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.volume);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.pitch);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.stereoPan);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.spatialBlend);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.reverbZoneMix);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.dopplerLevel);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.spread);
		offset += MessagePackBinary.WriteInt32(ref bytes, offset, value.rolloffMode);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.minDistance);
		offset += MessagePackBinary.WriteSingle(ref bytes, offset, value.maxDistance);
		return offset - num;
	}

	public SoundConfig Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
	{
		if (MessagePackBinary.IsNil(bytes, offset))
		{
			readSize = 1;
			return null;
		}
		int num = offset;
		int num2 = MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
		offset += readSize;
		int soundType = 0;
		string prefabAssetName = null;
		string prefabAssetPath = null;
		string prefabAssetBundleName = null;
		string audioClipName = null;
		string audioClipPath = null;
		int soundGroup = 0;
		string audioClipAssetBundleName = null;
		string audioMixerGroupName = null;
		string audioMixerGroupPath = null;
		string audioMixerGroupAssetBundleName = null;
		int soundPlayMode = 0;
		bool playOnStart = false;
		bool isPersist = false;
		bool mute = false;
		bool bypassEffects = false;
		bool bypassListenerEffects = false;
		bool bypassReverbZones = false;
		bool loop = false;
		int priority = 0;
		float volume = 0f;
		float pitch = 0f;
		float stereoPan = 0f;
		float spatialBlend = 0f;
		float reverbZoneMix = 0f;
		float dopplerLevel = 0f;
		float spread = 0f;
		int rolloffMode = 0;
		float minDistance = 0f;
		float maxDistance = 0f;
		for (int i = 0; i < num2; i++)
		{
			switch (i)
			{
			case 0:
				soundType = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 1:
				prefabAssetName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 2:
				prefabAssetPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 3:
				prefabAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 4:
				audioClipName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 5:
				audioClipPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 6:
				soundGroup = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 7:
				audioClipAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 8:
				audioMixerGroupName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 9:
				audioMixerGroupPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 10:
				audioMixerGroupAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, offset, formatterResolver, out readSize);
				break;
			case 11:
				soundPlayMode = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 12:
				playOnStart = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 13:
				isPersist = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 14:
				mute = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 15:
				bypassEffects = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 16:
				bypassListenerEffects = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 17:
				bypassReverbZones = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 18:
				loop = MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
				break;
			case 19:
				priority = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 20:
				volume = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 21:
				pitch = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 22:
				stereoPan = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 23:
				spatialBlend = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 24:
				reverbZoneMix = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 25:
				dopplerLevel = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 26:
				spread = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 27:
				rolloffMode = MessagePackBinary.ReadInt32(bytes, offset, out readSize);
				break;
			case 28:
				minDistance = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			case 29:
				maxDistance = MessagePackBinary.ReadSingle(bytes, offset, out readSize);
				break;
			default:
				readSize = MessagePackBinary.ReadNextBlock(bytes, offset);
				break;
			}
			offset += readSize;
		}
		readSize = offset - num;
		SoundConfig soundConfig = new SoundConfig();
		soundConfig.soundType = soundType;
		soundConfig.prefabAssetName = prefabAssetName;
		soundConfig.prefabAssetPath = prefabAssetPath;
		soundConfig.prefabAssetBundleName = prefabAssetBundleName;
		soundConfig.audioClipName = audioClipName;
		soundConfig.audioClipPath = audioClipPath;
		soundConfig.soundGroup = soundGroup;
		soundConfig.audioClipAssetBundleName = audioClipAssetBundleName;
		soundConfig.audioMixerGroupName = audioMixerGroupName;
		soundConfig.audioMixerGroupPath = audioMixerGroupPath;
		soundConfig.audioMixerGroupAssetBundleName = audioMixerGroupAssetBundleName;
		soundConfig.soundPlayMode = soundPlayMode;
		soundConfig.playOnStart = playOnStart;
		soundConfig.isPersist = isPersist;
		soundConfig.mute = mute;
		soundConfig.bypassEffects = bypassEffects;
		soundConfig.bypassListenerEffects = bypassListenerEffects;
		soundConfig.bypassReverbZones = bypassReverbZones;
		soundConfig.loop = loop;
		soundConfig.priority = priority;
		soundConfig.volume = volume;
		soundConfig.pitch = pitch;
		soundConfig.stereoPan = stereoPan;
		soundConfig.spatialBlend = spatialBlend;
		soundConfig.reverbZoneMix = reverbZoneMix;
		soundConfig.dopplerLevel = dopplerLevel;
		soundConfig.spread = spread;
		soundConfig.rolloffMode = rolloffMode;
		soundConfig.minDistance = minDistance;
		soundConfig.maxDistance = maxDistance;
		return soundConfig;
	}
}
