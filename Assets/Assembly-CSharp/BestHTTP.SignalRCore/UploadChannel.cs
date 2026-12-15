using System;
using BestHTTP.SignalRCore.Messages;

namespace BestHTTP.SignalRCore;

public sealed class UploadChannel<TResult, T> : IDisposable
{
	public UploadItemController<TResult> Controller { get; private set; }

	public int ParamIdx { get; private set; }

	public bool IsFinished
	{
		get
		{
			return Controller.streamingIds[ParamIdx] == 0;
		}
		private set
		{
			if (value)
			{
				Controller.streamingIds[ParamIdx] = 0;
			}
		}
	}

	public int StreamingId => Controller.streamingIds[ParamIdx];

	internal UploadChannel(UploadItemController<TResult> ctrl, int paramIdx)
	{
		Controller = ctrl;
		ParamIdx = paramIdx;
	}

	public void Upload(T item)
	{
		int streamingId = StreamingId;
		if (streamingId > 0)
		{
			Controller.UploadParam(streamingId, item);
		}
	}

	public void Cancel()
	{
		if (!IsFinished)
		{
			Controller.Cancel();
		}
	}

	public void Finish()
	{
		if (!IsFinished)
		{
			int streamingId = StreamingId;
			if (streamingId > 0)
			{
				IsFinished = true;
				Message message = default(Message);
				message.type = MessageTypes.Completion;
				message.invocationId = streamingId.ToString();
				Message message2 = message;
				Controller.hubConnection.SendMessage(message2);
			}
		}
	}

	void IDisposable.Dispose()
	{
		if (!IsFinished)
		{
			Finish();
		}
		GC.SuppressFinalize(this);
	}
}
