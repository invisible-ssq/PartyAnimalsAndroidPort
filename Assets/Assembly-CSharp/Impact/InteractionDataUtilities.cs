namespace Impact;

public static class InteractionDataUtilities
{
	public static InteractionData ToInteractionData<T>(T original) where T : IInteractionData
	{
		InteractionData result = default(InteractionData);
		result.InteractionType = original.InteractionType;
		result.Velocity = original.Velocity;
		result.Point = original.Point;
		result.Normal = original.Normal;
		result.TagMask = original.TagMask;
		result.CompositionValue = original.CompositionValue;
		result.PriorityOverride = original.PriorityOverride;
		result.ThisObject = original.ThisObject;
		result.OtherObject = original.OtherObject;
		result.MyRigidbody = original.MyRigidbody;
		return result;
	}
}
