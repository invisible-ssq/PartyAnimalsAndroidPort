using UnityEngine;

[ExecuteInEditMode]
public class LobbyPositionsGizmos : MonoBehaviour
{
	private Transform[] m_Self1Transforms = new Transform[8];

	private Transform[] m_Self2Transforms = new Transform[8];

	private Transform[] m_Self3Transforms = new Transform[8];

	private Transform[] m_Self4Transforms = new Transform[8];

	private LobbyController m_LobbyController;

	public float radius = 0.2f;

	private Color m_Self1Color = Color.red;

	private Color m_Self2Color = Color.green;

	private Color m_Self3Color = Color.blue;

	private Color m_Self4Color = Color.white;
}
