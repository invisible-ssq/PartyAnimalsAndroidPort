using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class Weapon
{
	[Key(0)]
	public string assetBundleName { get; set; }

	[Key(1)]
	public string gameObjectName { get; set; }
}
