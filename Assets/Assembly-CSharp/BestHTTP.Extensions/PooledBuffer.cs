using System;

namespace BestHTTP.Extensions;

public struct PooledBuffer : IDisposable
{
	public byte[] Data;

	public int Length;

	public void Dispose()
	{
		if (Data != null)
		{
			VariableSizedBufferPool.Release(Data);
		}
		Data = null;
	}
}
