using AssetBundles;
using UnityEngine;

public class TrainController : MonoBehaviour
{
	private Animator m_Animator;

	private float m_TimePassed = 0f;

	private float m_RandomTime = 5f;

	private LoopMechanicsConfig config;

	private void Start()
	{
		m_Animator = GetComponent<Animator>();
		config = AssetBundleManager.LoadAssetFromFile<LoopMechanicsConfig>("mechanicsconfig", "LoopMechanicsConfig");
	}

	private void Update()
	{
		if (!(m_Animator == null))
		{
			m_TimePassed += Time.deltaTime;
			if (m_TimePassed >= m_RandomTime)
			{
				m_Animator.Play("subway Animation dontstop", 0, 0f);
				m_RandomTime = Random.Range(28f, config.maxTimeInterval);
				m_TimePassed = 0f;
			}
		}
	}
}
