using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class SpawnPointsGizmos : MonoBehaviour
{
	public Transform soloTransform;

	public Transform team1Transform;

	public Transform team2Transorm;

	private SpawnPointsRegister m_SpawnPointsRegister;

	public float radius = 0.2f;

	public Color m_SoloColor = Color.yellow;

	public Color m_Team1Color = Color.green;

	public Color m_Team2Color = Color.gray;

	private List<Transform> m_SoloTransforms = new List<Transform>();

	private List<Transform> m_Team1Transforms = new List<Transform>();

	private List<Transform> m_Team2Transforms = new List<Transform>();
}
