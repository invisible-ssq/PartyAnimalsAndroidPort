using UnityEngine;

public class CameraBoxTrainFollower : TrainFollower
{
	private BoxCollider m_CameraBox;

	private Vector3 m_OrigSize;

	protected override void Awake()
	{
		base.Awake();
		m_CameraBox = GetComponent<BoxCollider>();
		m_OrigSize = m_CameraBox.size;
	}

	protected override void Update()
	{
		base.Update();
		float x = Mathf.Abs(m_Train1Transform.position.x - m_Train2Transform.position.x);
		m_CameraBox.size = m_OrigSize + new Vector3(x, 0f, 0f);
	}
}
