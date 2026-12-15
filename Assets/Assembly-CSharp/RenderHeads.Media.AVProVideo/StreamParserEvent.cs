using System;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo;

[Serializable]
public class StreamParserEvent : UnityEvent<StreamParser, StreamParserEvent.EventType>
{
	public enum EventType
	{
		Success,
		Failed
	}
}
