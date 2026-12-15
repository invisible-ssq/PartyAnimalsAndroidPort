using DG.Tweening;
using UnityEngine;

public class TutorialCheckPoint : MonoBehaviour
{
	public TutorialDoor levelDoor;

	private int m_ColliderCount;

	[ColorUsage(false, true)]
	public Color onColor;

	[ColorUsage(false, true)]
	public Color offColor;

	public float transitionTime;

	public Renderer renderer;

	public bool isPressed { get; set; }

	private void Start()
	{
		renderer.material.SetColor("_EmissionColor", offColor);
	}

	private void OnTriggerEnter(Collider other)
	{
		m_ColliderCount++;
		renderer.material.DOColor(onColor, "_EmissionColor", transitionTime);
		levelDoor.isPassable = true;
		isPressed = true;
	}

	private void OnTriggerExit(Collider other)
	{
		m_ColliderCount--;
		if (m_ColliderCount <= 0)
		{
			renderer.material.DOColor(offColor, "_EmissionColor", transitionTime);
			levelDoor.isPassable = false;
			isPressed = false;
		}
	}
}
