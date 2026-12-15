using UnityEngine;

public class ScoreBoardContentTransSetter : MonoBehaviour
{
	public RectTransform stretchArea;

	public MeshRenderer topBackground;

	public MeshRenderer middleBackground;

	public MeshRenderer BottomBackground;

	public MeshRenderer stretchBoxEffect;

	public float scaleRadioY = 10000f;

	private Material m_StretchBoxEffectMat;

	private float m_BottomLength;

	private float m_MidAreaBaseLength;

	private float m_BaseScaleRadio = 10000f;

	private float m_StretchBoxEffectMatBaseScale = 1.75f;

	private void Awake()
	{
		m_StretchBoxEffectMat = stretchBoxEffect.material;
		m_MidAreaBaseLength = stretchArea.sizeDelta.y;
		m_BottomLength = ((RectTransform)base.transform).sizeDelta.y - m_MidAreaBaseLength;
	}

	public void SetBackgroundScaleRadio(float contentLength)
	{
		float num = contentLength - m_BottomLength;
		scaleRadioY = m_BaseScaleRadio * num / m_MidAreaBaseLength;
		Vector3 localScale = middleBackground.transform.localScale;
		localScale = new Vector3(localScale.x, scaleRadioY, localScale.z);
		middleBackground.transform.localScale = localScale;
		localScale = topBackground.transform.localScale;
		localScale = new Vector3(localScale.x, 10000f / scaleRadioY, localScale.z);
		topBackground.transform.localScale = localScale;
		BottomBackground.transform.localScale = localScale;
		float num2 = scaleRadioY / 10000f * m_StretchBoxEffectMatBaseScale;
		m_StretchBoxEffectMat.mainTextureOffset = new Vector2(num2, num2);
	}
}
