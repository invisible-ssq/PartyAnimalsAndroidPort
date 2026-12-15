using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.32f, 0.13f, 0.13f)]
[TrackClipType(typeof(AkTimelineRtpcPlayable))]
[TrackBindingType(typeof(GameObject))]
public class AkTimelineRtpcTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
	{
		ScriptPlayable<AkTimelineRtpcPlayableBehaviour> scriptPlayable = ScriptPlayable<AkTimelineRtpcPlayableBehaviour>.Create(graph, inputCount);
		IEnumerable<TimelineClip> enumerable = GetClips();
		foreach (TimelineClip item in enumerable)
		{
			AkTimelineRtpcPlayable akTimelineRtpcPlayable = item.asset as AkTimelineRtpcPlayable;
			akTimelineRtpcPlayable.owningClip = item;
			akTimelineRtpcPlayable.SetupClipDisplay();
		}
		return scriptPlayable;
	}

	public void OnValidate()
	{
		IEnumerable<TimelineClip> enumerable = GetClips();
		foreach (TimelineClip item in enumerable)
		{
			(item.asset as AkTimelineRtpcPlayable).SetupClipDisplay();
		}
	}
}
