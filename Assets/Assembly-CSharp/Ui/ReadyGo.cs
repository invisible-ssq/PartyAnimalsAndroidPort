using AssetBundles;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ReadyGo : MonoBehaviour
{
	[Header("Sound")]
	public string readySoundId;

	public string goSoundId;

	public string titlePopSoundId;

	public Image readyImage;

	public Image goImage;

	public Image blastImage;

	public AnimationCurve readyScaleCurve;

	public float readyScaleDuration = 0.3f;

	public float readyFadeInDuration = 0.1f;

	public float readyStayTime = 1f;

	public float goStayTime = 1f;

	public float blastDuration = 0.4f;

	public float selfImageFadeInDuration = 0.1f;

	public float selfImageFadeOutDuration = 0.1f;

	private Image m_SelfImage;

	private RectTransform m_ReadyRectTransform;

	private float m_CurrentTime;

	private float m_LastTime;

	private bool m_IsDestroyed = false;

	private Sprite[] m_BlastSpriteArray;

	private int m_CurrentSpriteIndex = 0;

	private Color m_SelfImageColor = Color.white;

	private void Awake()
	{
		m_SelfImage = GetComponent<Image>();
		m_SelfImageColor = m_SelfImage.color;
		m_SelfImage.color = new Color(m_SelfImageColor.r, m_SelfImageColor.g, m_SelfImageColor.b, 0f);
		m_ReadyRectTransform = readyImage.GetComponent<RectTransform>();
		m_BlastSpriteArray = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Transition_Blast");
	}

	private void Start()
	{
		if (!(readySoundId == ""))
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(readySoundId);
		}
	}

	private void Update()
	{
		if (m_IsDestroyed)
		{
			return;
		}
		m_CurrentTime += Time.unscaledDeltaTime;
		float currentTime = m_CurrentTime;
		if (currentTime <= selfImageFadeInDuration)
		{
			float t = currentTime / selfImageFadeInDuration;
			float a = Mathf.Lerp(0f, m_SelfImageColor.a, t);
			m_SelfImage.color = new Color(m_SelfImageColor.r, m_SelfImageColor.g, m_SelfImageColor.b, a);
		}
		if (currentTime <= readyFadeInDuration)
		{
			float t2 = currentTime / readyFadeInDuration;
			float a2 = Mathf.Lerp(0f, 1f, t2);
			Color color = readyImage.color;
			color.a = a2;
			readyImage.color = color;
		}
		if (currentTime <= readyScaleDuration)
		{
			float time = currentTime / readyScaleDuration;
			float num = readyScaleCurve.Evaluate(time);
			m_ReadyRectTransform.localScale = new Vector3(num, num, 1f);
		}
		readyImage.gameObject.SetActive(currentTime <= readyStayTime);
		currentTime -= readyStayTime;
		if (currentTime > 0f && currentTime <= selfImageFadeOutDuration)
		{
			float t3 = currentTime / selfImageFadeOutDuration;
			float a3 = Mathf.Lerp(m_SelfImageColor.a, 0f, t3);
			m_SelfImage.color = new Color(m_SelfImageColor.r, m_SelfImageColor.g, m_SelfImageColor.b, a3);
		}
		goImage.gameObject.SetActive(currentTime > 0f && currentTime <= goStayTime);
		if (m_CurrentTime > readyStayTime && m_LastTime <= readyStayTime && goSoundId != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(goSoundId);
		}
		currentTime -= goStayTime;
		blastImage.gameObject.SetActive(currentTime > 0f && currentTime <= blastDuration);
		if (m_CurrentTime > readyStayTime + goStayTime && m_LastTime <= readyStayTime + goStayTime && titlePopSoundId != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(titlePopSoundId);
		}
		if (currentTime > 0f)
		{
			float num2 = currentTime / blastDuration;
			int value = Mathf.RoundToInt(num2 * (float)m_BlastSpriteArray.Length);
			value = Mathf.Clamp(value, 0, m_BlastSpriteArray.Length - 1);
			blastImage.sprite = m_BlastSpriteArray[value];
			if (currentTime > blastDuration)
			{
				m_IsDestroyed = true;
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
			}
		}
		m_LastTime = m_CurrentTime;
	}
}
