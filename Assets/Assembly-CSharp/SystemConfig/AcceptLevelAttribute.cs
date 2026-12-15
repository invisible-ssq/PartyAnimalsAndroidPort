using System;

namespace SystemConfig;

[AttributeUsage(AttributeTargets.Class)]
public class AcceptLevelAttribute : Attribute
{
	public readonly QualityLevel[] acceptedLevels;

	public AcceptLevelAttribute(params QualityLevel[] levels)
	{
		acceptedLevels = levels;
	}
}
