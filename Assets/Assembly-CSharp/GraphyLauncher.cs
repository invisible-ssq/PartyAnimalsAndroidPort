using UnityEngine;

public class GraphyLauncher
{
	private GameObject m_GraphyGo;

	public void Update()
	{
		if ((KMInput.GetKey(KeyCode.LeftControl) || KMInput.GetKey(KeyCode.RightControl)) && KMInput.GetKeyDown(KeyCode.G))
		{
			if (m_GraphyGo == null)
			{
				m_GraphyGo = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("[Graphy]-Custom", "[Graphy]-Custom", "[Graphy]-Custom");
				return;
			}
			Object.Destroy(m_GraphyGo);
			m_GraphyGo = null;
		}
	}
}
