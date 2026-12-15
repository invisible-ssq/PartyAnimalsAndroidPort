using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

[RequireComponent(typeof(Text))]
public class AutoStrText : MonoBehaviour
{
	protected const string kEllipsis = "...";

	public float maxLength = 0f;

	private string m_Text;

	private RectTransform m_RectTransform;

	private Text m_TextComponent;

	private bool m_IsDirty = false;

	private bool m_IsTextSettingDone = false;

	private TextGenerationSettings m_TextGenerationSettings = default(TextGenerationSettings);

	private TextGenerator m_TextGenerator = new TextGenerator();

	public string text
	{
		get
		{
			return m_Text;
		}
		set
		{
			if (m_Text != value)
			{
				m_Text = value;
				m_IsDirty = true;
			}
		}
	}

	public Color color
	{
		get
		{
			return textComponent.color;
		}
		set
		{
			textComponent.color = value;
		}
	}

	public RectTransform selfRectTransform
	{
		get
		{
			if (m_RectTransform == null)
			{
				m_RectTransform = GetComponent<RectTransform>();
			}
			return m_RectTransform;
		}
	}

	private Text textComponent
	{
		get
		{
			if (m_TextComponent == null)
			{
				m_TextComponent = GetComponent<Text>();
			}
			return m_TextComponent;
		}
	}

	private bool m_NeedUpdateWidth => maxLength > 0f;

	public bool isTextSettingDone
	{
		get
		{
			return m_IsTextSettingDone;
		}
		set
		{
			if (m_IsTextSettingDone != value)
			{
				m_IsTextSettingDone = value;
			}
		}
	}

	private void Update()
	{
		if (m_IsDirty)
		{
			CalculateShowString();
			m_IsDirty = false;
		}
	}

	public float GetWidth(string str)
	{
		GetTextSetting();
		return m_TextGenerator.GetPreferredWidth(str, m_TextGenerationSettings) / textComponent.pixelsPerUnit;
	}

	public void CalculateShowString()
	{
		if (string.IsNullOrEmpty(text))
		{
			textComponent.text = string.Empty;
			if (m_NeedUpdateWidth)
			{
				SetRectTransformWidth(0f);
			}
			return;
		}
		float width = GetWidth(text);
		float num = (m_NeedUpdateWidth ? maxLength : selfRectTransform.sizeDelta.x);
		if (width <= num)
		{
			textComponent.text = text;
			if (m_NeedUpdateWidth)
			{
				SetRectTransformWidth(width);
			}
			return;
		}
		string extraStr = GetExtraStr();
		float width2 = GetWidth(extraStr);
		string arg = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		char[] array = text.ToCharArray();
		char[] array2 = array;
		foreach (char value in array2)
		{
			stringBuilder.Append(value);
			float width3 = GetWidth(stringBuilder.ToString());
			if (width3 + width2 > num)
			{
				break;
			}
			arg = stringBuilder.ToString();
		}
		textComponent.text = $"{arg}{extraStr}";
		if (m_NeedUpdateWidth)
		{
			SetRectTransformWidth(maxLength);
		}
	}

	protected virtual string GetExtraStr()
	{
		return "...";
	}

	private void SetRectTransformWidth(float width)
	{
		selfRectTransform.sizeDelta = new Vector2(width * selfRectTransform.localScale.x, selfRectTransform.sizeDelta.y);
	}

	private void GetTextSetting()
	{
		if (!isTextSettingDone)
		{
			isTextSettingDone = true;
			m_TextGenerationSettings.generationExtents = Vector2.zero;
			if (textComponent.font != null && textComponent.font.dynamic)
			{
				m_TextGenerationSettings.fontSize = textComponent.fontSize;
				m_TextGenerationSettings.resizeTextMinSize = textComponent.resizeTextMinSize;
				m_TextGenerationSettings.resizeTextMaxSize = textComponent.resizeTextMaxSize;
			}
			m_TextGenerationSettings.textAnchor = textComponent.alignment;
			m_TextGenerationSettings.scaleFactor = textComponent.pixelsPerUnit;
			m_TextGenerationSettings.color = color;
			m_TextGenerationSettings.font = textComponent.font;
			m_TextGenerationSettings.pivot = textComponent.rectTransform.pivot;
			m_TextGenerationSettings.richText = textComponent.supportRichText;
			m_TextGenerationSettings.lineSpacing = textComponent.lineSpacing;
			m_TextGenerationSettings.fontStyle = textComponent.fontStyle;
			m_TextGenerationSettings.resizeTextForBestFit = textComponent.resizeTextForBestFit;
			m_TextGenerationSettings.updateBounds = false;
			m_TextGenerationSettings.horizontalOverflow = textComponent.horizontalOverflow;
			m_TextGenerationSettings.verticalOverflow = textComponent.verticalOverflow;
		}
	}

	public void ForceRebuild()
	{
		if (m_IsDirty)
		{
			CalculateShowString();
			m_IsDirty = false;
		}
	}

	public void ForceDirty()
	{
		m_IsDirty = true;
	}
}
