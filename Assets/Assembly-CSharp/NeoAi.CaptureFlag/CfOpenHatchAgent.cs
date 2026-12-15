using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfOpenHatchAgent : Agent, ICfOpenHatchContext
{
	protected OpenHatchDescripter m_Desc = new OpenHatchDescripter();

	private OpenHatch m_OpenHatch;

	public OpenHatchDescripter Desc => m_Desc;

	public bool GetIsInCoolDown()
	{
		return m_Desc.isInCoolDown;
	}

	public Vector3 GetPosition()
	{
		return m_Desc.position;
	}

	public Vector3 GetPullDirection()
	{
		return m_Desc.pullDirection;
	}

	public void Sync()
	{
		if (m_OpenHatch == null)
		{
			m_OpenHatch = GetComponent<OpenHatch>();
		}
		m_Desc.position = base.transform.position;
		m_Desc.pullDirection = base.transform.right;
		if (!(m_OpenHatch == null))
		{
			m_Desc.isInCoolDown = m_OpenHatch.redLightOn;
		}
	}
}
