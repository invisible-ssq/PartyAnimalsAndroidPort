namespace BestHTTP.SignalRCore;

public static class HubConnectionExtensions
{
	public static UploadItemController<StreamItemContainer<TResult>> UploadStreamWithDownStream<TResult, T1>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.UploadStreamWithDownStream<TResult>(target, 1);
	}

	public static UploadItemController<StreamItemContainer<TResult>> UploadStreamWithDownStream<TResult, T1, T2>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.UploadStreamWithDownStream<TResult>(target, 2);
	}

	public static UploadItemController<StreamItemContainer<TResult>> UploadStreamWithDownStream<TResult, T1, T2, T3>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.UploadStreamWithDownStream<TResult>(target, 3);
	}

	public static UploadItemController<StreamItemContainer<TResult>> UploadStreamWithDownStream<TResult, T1, T2, T3, T4>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.UploadStreamWithDownStream<TResult>(target, 4);
	}

	public static UploadItemController<StreamItemContainer<TResult>> UploadStreamWithDownStream<TResult, T1, T2, T3, T4, T5>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.UploadStreamWithDownStream<TResult>(target, 5);
	}

	public static UploadItemController<TResult> Upload<TResult, T1>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.Upload<TResult>(target, 1);
	}

	public static UploadItemController<TResult> UploadStream<TResult, T1, T2>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.Upload<TResult>(target, 2);
	}

	public static UploadItemController<TResult> Upload<TResult, T1, T2, T3>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.Upload<TResult>(target, 3);
	}

	public static UploadItemController<TResult> Upload<TResult, T1, T2, T3, T4>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.Upload<TResult>(target, 4);
	}

	public static UploadItemController<TResult> Upload<TResult, T1, T2, T3, T4, T5>(this HubConnection hub, string target)
	{
		if (hub.State != ConnectionStates.Connected)
		{
			return null;
		}
		return hub.Upload<TResult>(target, 5);
	}
}
