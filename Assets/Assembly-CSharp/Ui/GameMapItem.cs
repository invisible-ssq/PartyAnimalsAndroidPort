using DG.Tweening;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class GameMapItem : SbBehaviour
{
	public Transform thumbTransform;

	public Image image;

	public Localize nameLocalize;

	public GameObject selectedGo;

	public Vector3 thumbHoverScale = new Vector3(1.3f, 1.3f, 1f);

	public Vector3 textHoverScale = new Vector3(1.2f, 1.2f, 1f);

	private Tween m_ThumbScaleTween;

	private Tween m_TextScaleTween;

	private Transform m_TextTransform;

	private Vector3 m_ThumbOriScale = Vector3.one;

	private Vector3 m_TextOriScale = Vector3.one;

	private float m_ScaleTweenTime = 0.3f;

	private CustomEventEmitter m_CustomEventEmitter;

	public SetModeAndMapsRoot setModeAndMapsRoot { get; set; }

	public MapData mapData { get; set; }

	protected override void Awake()
	{
		base.Awake();
		selectedGo.SetActive(value: false);
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
		m_TextTransform = nameLocalize.GetComponent<Transform>();
		m_ThumbOriScale = thumbTransform.localScale;
		m_TextOriScale = m_TextTransform.localScale;
	}

	protected override void Start()
	{
		base.Start();
		Sprite sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", mapData.mapName);
		if (sprite == null)
		{
			sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("gamemap", "Unknown");
		}
		image.sprite = sprite;
		if (!mapData.isFormalMap)
		{
			nameLocalize.GetComponent<Text>().text = mapData.displayName;
		}
		else
		{
			nameLocalize.SetTerm("GameMaps/" + mapData.displayName);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (setModeAndMapsRoot != null)
		{
			bool flag = setModeAndMapsRoot.AddOrRemoveMap(mapData);
			m_CustomEventEmitter.PlayGameMapSound(!flag);
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_ThumbScaleTween);
		m_ThumbScaleTween = thumbTransform.DOScale(thumbHoverScale, m_ScaleTweenTime);
		HelperUtil.KillTween(m_TextScaleTween);
		m_TextScaleTween = m_TextTransform.DOScale(textHoverScale, m_ScaleTweenTime);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_ThumbScaleTween);
		m_ThumbScaleTween = thumbTransform.DOScale(m_ThumbOriScale, m_ScaleTweenTime);
		HelperUtil.KillTween(m_TextScaleTween);
		m_TextScaleTween = m_TextTransform.DOScale(m_TextOriScale, m_ScaleTweenTime);
	}

	public override void SetSelected(bool selected)
	{
		base.SetSelected(selected);
		selectedGo.SetActive(selected);
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_ThumbScaleTween);
		HelperUtil.KillTween(m_TextScaleTween);
	}
}
