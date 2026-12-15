using System;
using System.Collections.Generic;
using System.Threading;

namespace BestHTTP.Authentication;

public static class DigestStore
{
	private static Dictionary<string, Digest> Digests = new Dictionary<string, Digest>();

	private static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private static string[] SupportedAlgorithms = new string[2] { "digest", "basic" };

	public static Digest Get(Uri uri)
	{
		rwLock.EnterReadLock();
		try
		{
			Digest value = null;
			if (Digests.TryGetValue(uri.Host, out value) && !value.IsUriProtected(uri))
			{
				return null;
			}
			return value;
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	public static Digest GetOrCreate(Uri uri)
	{
		rwLock.EnterUpgradeableReadLock();
		try
		{
			Digest value = null;
			if (!Digests.TryGetValue(uri.Host, out value))
			{
				rwLock.EnterWriteLock();
				try
				{
					Digests.Add(uri.Host, value = new Digest(uri));
				}
				finally
				{
					rwLock.ExitWriteLock();
				}
			}
			return value;
		}
		finally
		{
			rwLock.ExitUpgradeableReadLock();
		}
	}

	public static void Remove(Uri uri)
	{
		rwLock.EnterWriteLock();
		try
		{
			Digests.Remove(uri.Host);
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
	}

	public static string FindBest(List<string> authHeaders)
	{
		if (authHeaders == null || authHeaders.Count == 0)
		{
			return string.Empty;
		}
		List<string> list = new List<string>(authHeaders.Count);
		for (int j = 0; j < authHeaders.Count; j++)
		{
			list.Add(authHeaders[j].ToLower());
		}
		int i = 0;
		while (i < SupportedAlgorithms.Length)
		{
			int num = list.FindIndex((string header) => header.StartsWith(SupportedAlgorithms[i]));
			if (num != -1)
			{
				return authHeaders[num];
			}
			int num2 = i + 1;
			i = num2;
		}
		return string.Empty;
	}
}
