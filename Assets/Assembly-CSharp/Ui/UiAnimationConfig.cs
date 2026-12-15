using DG.Tweening;
using UnityEngine;

namespace Ui;

public class UiAnimationConfig : SingletonMonoBehaviour<UiAnimationConfig>
{
	[Header("Slide")]
	public Ease slideBlurEase = Ease.InOutQuad;

	public AnimationCurve slidePosAnimationCurve;

	public AnimationCurve slideOutPosAnimationCurve;

	[Header("Slide in")]
	public float slideInTweenTime = 0.5f;

	public float slideInBackgroundTweenTime = 0.25f;

	public float slideInBlurTweenTime = 0.25f;

	public float slideInBackgroundDesFade = 0.15f;

	public AnimationCurve slideInScaleCurve;

	[Header("Slide out")]
	public float slideOutTweenTime = 0.5f;

	public float slideOutBackgroundTweenTime = 0.25f;

	public float slideOutBackgroundDelayTime = 0.25f;

	public float slideOutBlurTweenTime = 0.25f;

	public float slideOutBackgroundDesFade = 0f;

	[Header("Slide 2")]
	public Ease slideBlurEase2 = Ease.InOutQuad;

	public AnimationCurve slidePosAnimationCurve2;

	public AnimationCurve slideOutPosAnimationCurve2;

	[Header("Slide in 2")]
	public float slideInTweenTime2 = 0.5f;

	public float slideInBackgroundTweenTime2 = 0.25f;

	public float slideInBlurTweenTime2 = 0.25f;

	public float slideInBackgroundDesFade2 = 0.15f;

	public AnimationCurve slideInScaleCurve2;

	[Header("Slide out 2")]
	public float slideOutTweenTime2 = 0.5f;

	public float slideOutBackgroundTweenTime2 = 0.25f;

	public float slideOutBackgroundDelayTime2 = 0.25f;

	public float slideOutBlurTweenTime2 = 0.25f;

	public float slideOutBackgroundDesFade2 = 0f;

	public AnimationCurve slideOutScaleCurve2;

	[Header("Notification Slide in")]
	public Ease slideInNotificationEase = Ease.Linear;

	public float slideInNotificationTweenTime = 0.25f;

	public Vector2 firstNotificationPos;

	public Vector2 secondPosWithInvitationOnTop;

	public Vector2 secondPosWithRequestOnTop;

	public float showScoreboardDelay = 1.5f;

	public float backgroundInTweenTime = 1.5f;

	public float backgroundOutTweenTime = 1f;

	public float roomItemFadeTime = 0.15f;

	public float noFriendsIconFadeTime = 0.15f;

	public Ease cameraAnimEase = Ease.OutQuart;

	[Header("LastStand")]
	public float backgroundShowTime = 2f;

	public float backgroundFadeInDuration = 0.3f;

	public float characterListShowTime = 2f;

	public float characterListHideTime = 6.3f;

	public float backgroundHideTime = 6.3f;

	public float backgroundFadeOutDuration = 0.3f;

	public float nextRoundShowTime = 3.5f;

	[Header("Self score change")]
	public AnimationCurve flareScaleCurve;

	public AnimationCurve flareAlphaCurve;

	public AnimationCurve valueScaleCurve;

	public AnimationCurve rootScaleCurve;

	public AnimationCurve backgroundColorCurve;

	[Header("Left score change")]
	public AnimationCurve leftScoreValueScaleCurve;

	public AnimationCurve leftScoreRootScaleCurve;

	public float showGameEndVideoDelayTime = 2f;

	public float nameFadeInDuration = 0.3f;

	public float nameFadeOutDuration = 0.3f;
}
