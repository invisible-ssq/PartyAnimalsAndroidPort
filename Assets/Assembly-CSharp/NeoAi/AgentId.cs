using System;

namespace NeoAi;

public struct AgentId : IEquatable<AgentId>
{
	public int Id;

	public AgentId(int id = int.MinValue)
	{
		Id = id;
	}

	public override int GetHashCode()
	{
		return Id;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		return ((AgentId)obj).Equals(this);
	}

	bool IEquatable<AgentId>.Equals(AgentId other)
	{
		return Equals(other);
	}

	public bool Equals(AgentId other)
	{
		return other.Id == Id;
	}

	public static bool operator ==(AgentId c1, AgentId c2)
	{
		return c1.Equals(c2);
	}

	public static bool operator !=(AgentId c1, AgentId c2)
	{
		return !c1.Equals(c2);
	}

	public static implicit operator int(AgentId value)
	{
		return value.Id;
	}
}
