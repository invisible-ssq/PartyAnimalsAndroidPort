using DG.Tweening;
using UnityEngine;

public class TutorialBox : PropGrabMonitor
{
	public bool isToThrow;

	private bool m_FirstShine;

	private Material m_Mat;

	private const string kParam = "_HighlightIntensity";

	private void Start()
	{
		m_Mat = GetComponent<Renderer>().material;
	}

	private void Update()
	{
		TutorialType currentTask = SingletonMonoBehaviour<TutorialLevelManager>.singleton.currentTask;
		if (!m_FirstShine && !isToThrow && currentTask == TutorialType.Grab)
		{
			m_Mat.DOFloat(1f, "_HighlightIntensity", 1f);
			m_FirstShine = true;
		}
		else if (m_FirstShine && IsGrabbedBySomeone() && m_Mat.GetFloat("_HighlightIntensity") == 1f)
		{
			m_Mat.DOFloat(0f, "_HighlightIntensity", 1f);
		}
	}
}
