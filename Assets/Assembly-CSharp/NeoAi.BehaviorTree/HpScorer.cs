namespace NeoAi.BehaviorTree;

public class HpScorer : iSteeringScorer
{
	private const float m_Scaler = 10f;

	private IPlayerContext m_Hoster = null;

	public HpScorer(IPlayerContext hoster)
	{
		m_Hoster = hoster;
	}

	public float CalculateSteeringScore()
	{
		float hp = m_Hoster.GetHp();
		float hpMax = m_Hoster.GetHpMax();
		float num = hp / hpMax;
		float num2 = num - 0.5f;
		if (num2 < 0f)
		{
			return num2 * 10f * 5f;
		}
		return num2 * 10f;
	}

	public bool IsValid()
	{
		return m_Hoster.IsAlive();
	}
}
