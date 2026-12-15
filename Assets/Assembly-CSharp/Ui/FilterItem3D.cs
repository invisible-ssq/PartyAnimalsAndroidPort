using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class FilterItem3D : Button3DAnimation
{
	public Color uncheckIconColor;

	public bool isFightClub;

	public bool isLastStand;

	public bool isSnatchSquad;

	public Image checkIcon;

	public Image checkImage;

	public Image unCheckImage;

	public Text text;

	private Sequence m_CheckBoxSequence;

	private Tweener m_PressAnim;

	protected override void Awake()
	{
		base.Awake();
		Material material = mesh.material;
		material.color = new Color(material.color.r, material.color.g, material.color.b, 0f);
		material = m_HoverMeshLeft.material;
		material.color = new Color(material.color.r, material.color.g, material.color.b, 0f);
		material = m_HoverMeshMiddle.material;
		material.color = new Color(material.color.r, material.color.g, material.color.b, 0f);
		material = m_HoverMeshRight.material;
		material.color = new Color(material.color.r, material.color.g, material.color.b, 0f);
		if (m_ShadowMesh != null)
		{
			material = m_ShadowMesh.material;
			material.color = new Color(material.color.r, material.color.g, material.color.b, 0f);
		}
		if (m_ShadowImage != null)
		{
			Color color = m_ShadowImage.color;
			color = new Color(color.r, color.g, color.b, 0f);
			m_ShadowImage.color = color;
		}
		if (text != null)
		{
			if (isFightClub)
			{
				text.text = "Fight Club";
			}
			if (isLastStand)
			{
				text.text = "Last Stand";
			}
			if (isSnatchSquad)
			{
				text.text = "Snatch Squad";
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		UpdateCheckImageStatus();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_CheckBoxSequence);
		HelperUtil.KillTween(m_PressAnim);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		UpdateCheckImageStatus();
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		PressAnim(pressedColor);
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		Color color = ((!m_SpriteButton.GetIsSelected()) ? normalColor : uncheckIconColor);
		PressAnim(color);
	}

	private void PressAnim(Color color)
	{
		HelperUtil.KillTween(m_PressAnim);
		m_PressAnim = checkIcon.DOColor(color, 0.15f);
	}

	public void UpdateCheckImageStatus()
	{
		if (checkImage != null && unCheckImage != null)
		{
			HelperUtil.KillTween(m_CheckBoxSequence);
			m_CheckBoxSequence = DOTween.Sequence();
			if (m_SpriteButton.GetIsSelected())
			{
				m_CheckBoxSequence.Append(checkImage.transform.DOScale(new Vector3(0.5f, 0.5f, 1f), 0.3f));
			}
			else
			{
				m_CheckBoxSequence.Append(checkImage.transform.DOScale(Vector3.zero, 0.3f));
			}
		}
	}
}
