using RecreateMLAgents;
using UnityEngine;

public class WeaponPosReset : MonoBehaviour
{
	private BaseAgentTrainer m_BaseAgentTrainer;

	private ShortRangeWeaponAgentTrainer m_ShortRangeWeaponAgentTrainer;

	private void OnTriggerEnter(Collider other)
	{
		GameObject gameObject = other.gameObject;
		if (gameObject.layer == LayerMask.NameToLayer("Weapon"))
		{
			if (m_ShortRangeWeaponAgentTrainer == null)
			{
				m_ShortRangeWeaponAgentTrainer = Object.FindObjectOfType<ShortRangeWeaponAgentTrainer>();
			}
			if (m_ShortRangeWeaponAgentTrainer != null)
			{
				m_ShortRangeWeaponAgentTrainer.EndEpisode(BaseAgentTrainer.ResultType.Failed);
			}
		}
	}
}
