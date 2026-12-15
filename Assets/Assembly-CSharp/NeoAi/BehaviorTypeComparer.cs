using System.Collections.Generic;

namespace NeoAi;

public class BehaviorTypeComparer : IEqualityComparer<BehaviorType>
{
	bool IEqualityComparer<BehaviorType>.Equals(BehaviorType x, BehaviorType y)
	{
		return x == y;
	}

	int IEqualityComparer<BehaviorType>.GetHashCode(BehaviorType obj)
	{
		return (int)obj;
	}
}
