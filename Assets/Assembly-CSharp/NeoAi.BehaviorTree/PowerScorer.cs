namespace NeoAi.BehaviorTree;

public class PowerScorer : iSteeringScorer
{
	protected readonly float m_Scaler = 2f;

	protected IPlayerContext m_Hoster = null;

	public PowerScorer(IPlayerContext hoster)
	{
		m_Hoster = hoster;
	}

	public virtual float CalculateSteeringScore()
	{
		return (m_Hoster.GetPower() / m_Hoster.GetPowerMax() - 0.3f) * m_Scaler;
	}

	public bool IsValid()
	{
		return m_Hoster.IsAlive();
	}
}
