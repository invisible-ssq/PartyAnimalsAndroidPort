using System;
using System.Collections.Generic;

namespace SystemConfig;

[Serializable]
public class GraphicsNiche
{
	public string niche;

	public List<GraphicsDeviceInfo> deviceInfos;
}
