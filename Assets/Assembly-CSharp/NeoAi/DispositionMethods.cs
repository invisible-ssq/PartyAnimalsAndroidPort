namespace NeoAi;

internal static class DispositionMethods
{
	public static bool IsAi(this Disposition v)
	{
		if (v == Disposition.DeadMatch_Human)
		{
			return false;
		}
		return true;
	}

	public static bool IsHuman(this Disposition v)
	{
		return !v.IsAi();
	}

	public static bool IsDeadMatch(this Disposition v)
	{
		if (v >= Disposition.DeadMatch_Default && v <= Disposition.DeadMatch_Human)
		{
			return true;
		}
		return false;
	}
}
