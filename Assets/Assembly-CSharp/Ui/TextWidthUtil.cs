using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class TextWidthUtil
{
	public static float GetPreferWidth(Text text)
	{
		TextGenerationSettings settings = default(TextGenerationSettings);
		TextGenerator textGenerator = new TextGenerator();
		settings.generationExtents = Vector2.zero;
		if (text.font != null && text.font.dynamic)
		{
			settings.fontSize = text.fontSize;
			settings.resizeTextMinSize = text.resizeTextMinSize;
			settings.resizeTextMaxSize = text.resizeTextMaxSize;
		}
		settings.textAnchor = text.alignment;
		settings.scaleFactor = text.pixelsPerUnit;
		settings.font = text.font;
		settings.pivot = text.rectTransform.pivot;
		settings.richText = text.supportRichText;
		settings.lineSpacing = text.lineSpacing;
		settings.fontStyle = text.fontStyle;
		settings.resizeTextForBestFit = text.resizeTextForBestFit;
		settings.updateBounds = false;
		settings.horizontalOverflow = text.horizontalOverflow;
		settings.verticalOverflow = text.verticalOverflow;
		return textGenerator.GetPreferredWidth(text.text, settings) / text.pixelsPerUnit;
	}
}
