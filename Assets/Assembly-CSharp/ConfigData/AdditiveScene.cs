using System.Collections.Generic;
using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class AdditiveScene
{
	[Key(0)]
	public List<string> scenes { get; set; }
}
