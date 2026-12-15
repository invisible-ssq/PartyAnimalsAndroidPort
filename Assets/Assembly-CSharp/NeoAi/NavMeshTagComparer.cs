using System.Collections.Generic;

namespace NeoAi;

public class NavMeshTagComparer : IEqualityComparer<NavMeshTag>
{
	bool IEqualityComparer<NavMeshTag>.Equals(NavMeshTag x, NavMeshTag y)
	{
		return x == y;
	}

	int IEqualityComparer<NavMeshTag>.GetHashCode(NavMeshTag obj)
	{
		return (int)obj;
	}
}
