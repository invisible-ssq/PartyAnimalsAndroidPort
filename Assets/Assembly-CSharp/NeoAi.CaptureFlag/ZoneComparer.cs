using System.Collections.Generic;

namespace NeoAi.CaptureFlag;

public class ZoneComparer : IEqualityComparer<Zone>
{
	bool IEqualityComparer<Zone>.Equals(Zone x, Zone y)
	{
		return x == y;
	}

	int IEqualityComparer<Zone>.GetHashCode(Zone obj)
	{
		return (int)obj;
	}
}
