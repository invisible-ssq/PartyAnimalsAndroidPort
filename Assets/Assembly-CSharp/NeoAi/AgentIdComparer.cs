using System.Collections.Generic;

namespace NeoAi;

public class AgentIdComparer : IEqualityComparer<AgentId>
{
	bool IEqualityComparer<AgentId>.Equals(AgentId x, AgentId y)
	{
		return x == y;
	}

	int IEqualityComparer<AgentId>.GetHashCode(AgentId obj)
	{
		return obj;
	}
}
