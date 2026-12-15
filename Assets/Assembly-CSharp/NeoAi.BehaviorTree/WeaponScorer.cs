namespace NeoAi.BehaviorTree;

public class WeaponScorer : iSteeringScorer
{
	protected readonly float m_Scaler = 2f;

	protected IPlayerContext m_Hoster = null;

	public WeaponScorer(IPlayerContext hoster)
	{
		m_Hoster = hoster;
	}

	public virtual float CalculateSteeringScore()
	{
		return 0f;
	}

	public bool IsValid()
	{
		return m_Hoster.IsAlive();
	}
}
