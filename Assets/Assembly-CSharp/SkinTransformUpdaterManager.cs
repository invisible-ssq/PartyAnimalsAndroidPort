using System.Collections.Generic;

public class SkinTransformUpdaterManager : AutoCreateSingleton<SkinTransformUpdaterManager>
{
	private List<SkinTransformUpdater> m_SkinTransformUpdaters = new List<SkinTransformUpdater>();

	private HashSet<CharacterSkinRoot> m_SkinRoots = new HashSet<CharacterSkinRoot>();

	public void FixedUpdateClientLogic()
	{
		foreach (CharacterSkinRoot skinRoot in m_SkinRoots)
		{
			skinRoot.FixedUpdateClientLogic();
		}
	}

	public void AddSkinRoot(CharacterSkinRoot skinRoot)
	{
		m_SkinRoots.Add(skinRoot);
	}

	public void RemoveSkinRoot(CharacterSkinRoot skinRoot)
	{
		m_SkinRoots.Remove(skinRoot);
	}

	public void ClearSkinTransformUpdaters()
	{
	}

	public void AddSkinTransformUpdater(SkinTransformUpdater skinTransformUpdater)
	{
		m_SkinTransformUpdaters.Add(skinTransformUpdater);
	}

	public void RemoveSkinTransformUpdater(SkinTransformUpdater skinTransformUpdater)
	{
		m_SkinTransformUpdaters.Remove(skinTransformUpdater);
	}
}
