using System;

namespace SystemConfig;

[Serializable]
[AcceptLevel(new QualityLevel[]
{
	QualityLevel.Low,
	QualityLevel.Medium,
	QualityLevel.High,
	QualityLevel.Ultra
})]
public class OverallPreset
{
	public QualityLevel overallLevel;

	public QualityLevel ssrLevel;

	public QualityLevel aoLevel;

	public QualityLevel shadowLevel;

	public QualityLevel textureLevel;

	public bool antiAliasingEnabled;

	public QualityLevel bloomLevel;

	public QualityLevel motionBlurLevel;

	public QualityLevel cloudLevel;

	public QualityLevel waterLevel;

	public QualityLevel particleLevel;

	public QualityLevel xfurLevel;

	public QualityLevel dofLevel;

	public QualityLevel uiSceneLevel;

	public bool uiBlurEnabled;
}
