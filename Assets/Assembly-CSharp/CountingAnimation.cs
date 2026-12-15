using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.ProceduralImage;

public class CountingAnimation : MonoBehaviour
{
	public bool autoStart;

	private Transform m_CircleTrans;

	private Transform m_StartTrans;

	private ProceduralImage m_Circle;

	private Sequence m_AnimationSequence;

	public float animationTime { get; set; }

	private void Awake()
	{
		m_CircleTrans = base.transform.Find("Circle");
		m_StartTrans = base.transform.Find("Start");
		m_Circle = m_CircleTrans.GetComponent<ProceduralImage>();
		m_Circle.fillClockwise = true;
	}

	private void Start()
	{
		if (autoStart)
		{
			StartAnimation();
		}
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_AnimationSequence);
	}

	public void StartAnimation(float startFillAmount = 0f, int endFillAmount = 1)
	{
		if (m_AnimationSequence != null && m_AnimationSequence.active)
		{
			m_AnimationSequence.Kill();
			m_AnimationSequence = null;
			m_Circle.fillAmount = 0f;
		}
		m_Circle.fillAmount = startFillAmount;
		m_StartTrans.localRotation = Quaternion.Euler(new Vector3(0f, 0f, (1f - startFillAmount) * (float)((endFillAmount == 0) ? 360 : (-360))));
		m_AnimationSequence = DOTween.Sequence();
		m_AnimationSequence.Append(m_Circle.DOFillAmount(endFillAmount, animationTime).SetEase(Ease.Linear));
		m_AnimationSequence.Join(m_StartTrans.DOLocalRotate(new Vector3(0f, 0f, startFillAmount * (float)((endFillAmount == 0) ? 360 : (-360))), animationTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
	}
}
