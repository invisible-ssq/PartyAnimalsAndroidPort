using Impact.Objects;

namespace Impact.Interactions;

public static class InteractionResultExtensions
{
	public static int GetPriority(int? priorityOverride, IImpactObject obj)
	{
		if (priorityOverride.HasValue)
		{
			return priorityOverride.Value;
		}
		return obj?.Priority ?? 0;
	}
}
