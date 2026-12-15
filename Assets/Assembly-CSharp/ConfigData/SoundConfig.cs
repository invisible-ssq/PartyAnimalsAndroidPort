using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class SoundConfig
{
	[Key(0)]
	public int soundType { get; set; }

	[Key(1)]
	public string prefabAssetName { get; set; }

	[Key(2)]
	public string prefabAssetPath { get; set; }

	[Key(3)]
	public string prefabAssetBundleName { get; set; }

	[Key(4)]
	public string audioClipName { get; set; }

	[Key(5)]
	public string audioClipPath { get; set; }

	[Key(6)]
	public int soundGroup { get; set; }

	[Key(7)]
	public string audioClipAssetBundleName { get; set; }

	[Key(8)]
	public string audioMixerGroupName { get; set; }

	[Key(9)]
	public string audioMixerGroupPath { get; set; }

	[Key(10)]
	public string audioMixerGroupAssetBundleName { get; set; }

	[Key(11)]
	public int soundPlayMode { get; set; }

	[Key(12)]
	public bool playOnStart { get; set; }

	[Key(13)]
	public bool isPersist { get; set; }

	[Key(14)]
	public bool mute { get; set; }

	[Key(15)]
	public bool bypassEffects { get; set; }

	[Key(16)]
	public bool bypassListenerEffects { get; set; }

	[Key(17)]
	public bool bypassReverbZones { get; set; }

	[Key(18)]
	public bool loop { get; set; }

	[Key(19)]
	public int priority { get; set; }

	[Key(20)]
	public float volume { get; set; }

	[Key(21)]
	public float pitch { get; set; }

	[Key(22)]
	public float stereoPan { get; set; }

	[Key(23)]
	public float spatialBlend { get; set; }

	[Key(24)]
	public float reverbZoneMix { get; set; }

	[Key(25)]
	public float dopplerLevel { get; set; }

	[Key(26)]
	public float spread { get; set; }

	[Key(27)]
	public int rolloffMode { get; set; }

	[Key(28)]
	public float minDistance { get; set; }

	[Key(29)]
	public float maxDistance { get; set; }
}
