namespace NeoAi.CaptureFlag;

public class CfCtrlPlayerDescriptor : ControlledPlayerDescriptor
{
	private Profession m_Profession;

	public Profession Profession
	{
		get
		{
			return m_Profession;
		}
		set
		{
			m_Profession = value;
		}
	}
}
