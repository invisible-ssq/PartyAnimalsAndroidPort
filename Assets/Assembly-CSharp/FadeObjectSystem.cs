using System.Collections.Generic;

public class FadeObjectSystem : AutoCreateSingleton<FadeObjectSystem>
{
	public static readonly List<FadeObjectMeshrendererManager> SubscribedFadeRendererManagers = new List<FadeObjectMeshrendererManager>();

	public static void Add(FadeObjectMeshrendererManager o)
	{
		if (!SubscribedFadeRendererManagers.Contains(o))
		{
			SubscribedFadeRendererManagers.Add(o);
		}
	}

	public static void Remove(FadeObjectMeshrendererManager o)
	{
		SubscribedFadeRendererManagers.Remove(o);
	}
}
