using System;
using BestHTTP.Futures;
using BestHTTP.SignalRCore.Messages;

namespace BestHTTP.SignalRCore;

public sealed class UploadItemController<TResult> : IFuture<TResult>, IDisposable
{
	public readonly long invocationId;

	public readonly int[] streamingIds;

	public readonly HubConnection hubConnection;

	public readonly IFuture<TResult> future;

	private object[] streams;

	private bool isFinished;

	public FutureState state => future.state;

	public TResult value => future.value;

	public Exception error => future.error;

	public UploadItemController(HubConnection hub, long iId, int[] sIds, IFuture<TResult> future)
	{
		hubConnection = hub;
		invocationId = iId;
		streamingIds = sIds;
		streams = new object[streamingIds.Length];
		this.future = future;
	}

	public UploadChannel<TResult, T> GetUploadChannel<T>(int paramIdx)
	{
		UploadChannel<TResult, T> uploadChannel = streams[paramIdx] as UploadChannel<TResult, T>;
		if (uploadChannel == null)
		{
			uploadChannel = (UploadChannel<TResult, T>)(streams[paramIdx] = new UploadChannel<TResult, T>(this, paramIdx));
		}
		return uploadChannel;
	}

	public void UploadParam<T>(int streamId, T item)
	{
		if (streamId != 0)
		{
			Message message = default(Message);
			message.type = MessageTypes.StreamItem;
			message.invocationId = streamId.ToString();
			message.item = item;
			Message message2 = message;
			hubConnection.SendMessage(message2);
		}
	}

	public void Finish()
	{
		if (isFinished)
		{
			return;
		}
		isFinished = true;
		for (int i = 0; i < streamingIds.Length; i++)
		{
			if (streamingIds[i] > 0)
			{
				Message message = default(Message);
				message.type = MessageTypes.Completion;
				message.invocationId = streamingIds[i].ToString();
				Message message2 = message;
				hubConnection.SendMessage(message2);
			}
		}
	}

	public void Cancel()
	{
		if (!isFinished)
		{
			isFinished = true;
			Message message = default(Message);
			message.type = MessageTypes.CancelInvocation;
			message.invocationId = invocationId.ToString();
			Message message2 = message;
			hubConnection.SendMessage(message2);
			Array.Clear(streamingIds, 0, streamingIds.Length);
			if (future.value is StreamItemContainer<TResult> streamItemContainer)
			{
				streamItemContainer.IsCanceled = true;
			}
		}
	}

	void IDisposable.Dispose()
	{
		Finish();
	}

	public IFuture<TResult> OnItem(FutureValueCallback<TResult> callback)
	{
		return future.OnItem(callback);
	}

	public IFuture<TResult> OnSuccess(FutureValueCallback<TResult> callback)
	{
		return future.OnSuccess(callback);
	}

	public IFuture<TResult> OnError(FutureErrorCallback callback)
	{
		return future.OnError(callback);
	}

	public IFuture<TResult> OnComplete(FutureCallback<TResult> callback)
	{
		return future.OnComplete(callback);
	}
}
