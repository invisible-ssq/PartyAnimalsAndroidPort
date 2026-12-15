using Rewired;

public abstract class ControllerMapDataStore
{
	public bool isMapChanged;

	protected Player m_Player;

	protected const int kCategoryCount = 3;

	protected readonly int[] m_AssignableCategoryIds = new int[3] { 0, 4, 9 };

	public virtual void Initialize(Player player)
	{
		m_Player = player;
	}

	public abstract void LoadMaps(bool resetIfNoPreviousSetting);

	public abstract void ClearMap();
}
