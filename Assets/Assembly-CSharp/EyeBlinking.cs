using UnityEngine;

public class EyeBlinking : MonoBehaviour
{
	public EyeAniData eyeAnimationData;

	public SkinnedMeshRenderer skinnedMeshRenderer;

	private bool m_isBlinking = false;

	private float blinkTimeSpan;

	private float blinkSpeed = 1f;

	private bool blinkTwice = false;

	private float customTime = 0f;

	private float customTimeOnAniChanged;

	private float[] targetShapeWeights = new float[4];

	private float[] shapeWeightsOnAniChanged = new float[4];

	private float[] shapeWeights = new float[4];

	private float[] directionWeights = new float[4];

	private bool isBlinking
	{
		get
		{
			return m_isBlinking;
		}
		set
		{
			if (m_isBlinking != value)
			{
				customTimeOnAniChanged = customTime;
				CacheShapeWeightsOnAniChanged();
				m_isBlinking = value;
			}
		}
	}

	private float durationSinceAnimationChanged => customTime - customTimeOnAniChanged;

	private void Update()
	{
		customTime += Time.deltaTime;
		BlinkRandomly(Time.deltaTime);
		if (isBlinking)
		{
			BlinkAnimation(durationSinceAnimationChanged, targetShapeWeights, blinkSpeed);
			TransitionAnimation(durationSinceAnimationChanged, eyeAnimationData.data.blinkTransitionDuration, shapeWeightsOnAniChanged, targetShapeWeights, shapeWeights);
		}
		else
		{
			NormalAnimation(targetShapeWeights);
			TransitionAnimation(durationSinceAnimationChanged, eyeAnimationData.data.normalTransitionDuration, shapeWeightsOnAniChanged, targetShapeWeights, shapeWeights);
		}
		SetBlendShapeWeights(shapeWeights, directionWeights);
	}

	private void BlinkRandomly(float deltaTime)
	{
		if (isBlinking)
		{
			return;
		}
		if (blinkTimeSpan > 0f)
		{
			blinkTimeSpan -= deltaTime;
			return;
		}
		if (!blinkTwice)
		{
			blinkSpeed = Random.Range(eyeAnimationData.data.blinkSpeedMin, eyeAnimationData.data.blinkSpeedMax);
		}
		if (Random.Range(0f, 1f) < eyeAnimationData.data.blinkTwiceProbability && !blinkTwice)
		{
			blinkTwice = true;
			blinkTimeSpan = Random.Range(eyeAnimationData.data.blinkTwiceSpanMin, eyeAnimationData.data.blinkTwiceSpanMin);
		}
		else
		{
			blinkTwice = false;
			blinkTimeSpan = Random.Range(eyeAnimationData.data.blinkTimeSpanMin, eyeAnimationData.data.blinkTimeSpanMax);
		}
		isBlinking = true;
	}

	private void BlinkAnimation(float t, float[] outputShapeWeights, float randomSpeed)
	{
		float num = t / (eyeAnimationData.data.blinkDuration / randomSpeed);
		if (num > 1f)
		{
			isBlinking = false;
			return;
		}
		outputShapeWeights[0] = eyeAnimationData.data.blink_ShrunkCurve.Evaluate(num) * 100f;
		outputShapeWeights[1] = eyeAnimationData.data.blink_ExpandCurve.Evaluate(num) * 100f;
		outputShapeWeights[2] = 0f;
		outputShapeWeights[3] = 0f;
	}

	private void TransitionAnimation(float t, float transDuration, float[] shapeWeightA, float[] shapeWeightB, float[] outputShapeWeight)
	{
		float t2 = Mathf.Lerp(0f, 1f, eyeAnimationData.data.transitionCurve.Evaluate(t / transDuration));
		outputShapeWeight[0] = Mathf.Lerp(shapeWeightA[0], shapeWeightB[0], t2);
		outputShapeWeight[1] = Mathf.Lerp(shapeWeightA[1], shapeWeightB[1], t2);
		outputShapeWeight[2] = Mathf.Lerp(shapeWeightA[2], shapeWeightB[2], t2);
		outputShapeWeight[3] = Mathf.Lerp(shapeWeightA[3], shapeWeightB[3], t2);
	}

	private void NormalAnimation(float[] outputShapeWeights)
	{
		outputShapeWeights[0] = 0f;
		outputShapeWeights[1] = 0f;
		outputShapeWeights[2] = 0f;
		outputShapeWeights[3] = 0f;
	}

	private void SetBlendShapeWeights(float[] _shapeWeights, float[] _dirWeights)
	{
		if (skinnedMeshRenderer.sharedMesh.blendShapeCount != 0)
		{
			skinnedMeshRenderer.SetBlendShapeWeight(0, _shapeWeights[0]);
			skinnedMeshRenderer.SetBlendShapeWeight(1, _shapeWeights[1]);
			skinnedMeshRenderer.SetBlendShapeWeight(2, _shapeWeights[2]);
			skinnedMeshRenderer.SetBlendShapeWeight(3, _shapeWeights[3]);
			skinnedMeshRenderer.SetBlendShapeWeight(4, _dirWeights[0]);
			skinnedMeshRenderer.SetBlendShapeWeight(5, _dirWeights[1]);
			skinnedMeshRenderer.SetBlendShapeWeight(6, _dirWeights[2]);
			skinnedMeshRenderer.SetBlendShapeWeight(7, _dirWeights[3]);
		}
	}

	private void CacheShapeWeightsOnAniChanged()
	{
		shapeWeightsOnAniChanged[0] = skinnedMeshRenderer.GetBlendShapeWeight(0);
		shapeWeightsOnAniChanged[1] = skinnedMeshRenderer.GetBlendShapeWeight(1);
		shapeWeightsOnAniChanged[2] = skinnedMeshRenderer.GetBlendShapeWeight(2);
		shapeWeightsOnAniChanged[3] = skinnedMeshRenderer.GetBlendShapeWeight(3);
	}
}
