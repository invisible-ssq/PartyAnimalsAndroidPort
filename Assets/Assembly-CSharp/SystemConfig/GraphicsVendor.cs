using System;
using System.Collections.Generic;

namespace SystemConfig;

[Serializable]
public class GraphicsVendor
{
	public string vendor;

	public List<GraphicsProduct> products;
}
