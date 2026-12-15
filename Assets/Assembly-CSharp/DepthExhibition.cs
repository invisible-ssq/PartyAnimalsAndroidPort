using NeoAi;
using UnityEngine;

public class DepthExhibition : MonoBehaviour
{
	protected AiSceneController m_SceneController = null;

	private void Start()
	{
		m_SceneController = Object.FindObjectOfType<AiSceneController>();
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		Vector3 position = base.gameObject.transform.position;
		float y = position.y;
		if (m_SceneController != null)
		{
			y = m_SceneController.GetSceneHeight(position);
		}
		Vector3 vector = new Vector3(position.x, y, position.z);
	}
}
