using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[TrackColor(0.855f, 0.8623f, 0.87f)]
[TrackClipType(typeof(AkEventPlayable))]
[TrackBindingType(typeof(GameObject))]
[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkEventTrack : TrackAsset
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<AkEventPlayableBehavior> scriptPlayable = ScriptPlayable<AkEventPlayableBehavior>.Create(graph);
		scriptPlayable.SetInputCount(inputCount);
		IEnumerable<TimelineClip> enumerable = GetClips();
		foreach (TimelineClip item in enumerable)
		{
			AkEventPlayable akEventPlayable = item.asset as AkEventPlayable;
			akEventPlayable.owningClip = item;
		}
		return scriptPlayable;
	}
}
