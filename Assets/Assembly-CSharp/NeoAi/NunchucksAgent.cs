namespace NeoAi;

public class NunchucksAgent : WeaponAgent
{
	protected NunchucksAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 2f;
	}
}
