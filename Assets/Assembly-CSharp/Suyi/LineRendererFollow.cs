using UnityEngine;

namespace Suyi;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(Collider))]
public class LineRendererFollow : MonoBehaviour
{
	public Collider Target;

	private LineRenderer m_LineRenderer;

	private Collider m_Collider;

	private void Start()
	{
		m_LineRenderer = GetComponent<LineRenderer>();
		m_Collider = GetComponent<Collider>();
	}

	private void Update()
	{
		m_LineRenderer.SetPosition(0, m_Collider.bounds.center);
		m_LineRenderer.SetPosition(1, Target.bounds.center);
	}
}
