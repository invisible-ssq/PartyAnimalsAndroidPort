using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using BestHTTP.Extensions;
using BestHTTP.Logger;
using BestHTTP.PlatformSupport.FileSystem;
using BestHTTP.PlatformSupport.Threading;

namespace BestHTTP.Caching;

public static class HTTPCacheService
{
	private const int LibraryVersion = 2;

	private static bool isSupported;

	private static bool IsSupportCheckDone;

	private static Dictionary<Uri, HTTPCacheFileInfo> library;

	private static ReaderWriterLockSlim rwLock;

	private static Dictionary<ulong, HTTPCacheFileInfo> UsedIndexes;

	private static volatile bool InClearThread;

	private static volatile bool InMaintainenceThread;

	private static ulong NextNameIDX;

	public static bool IsSupported
	{
		get
		{
			if (IsSupportCheckDone)
			{
				return isSupported;
			}
			try
			{
				HTTPManager.IOService.DirectoryExists(HTTPManager.GetRootCacheFolder());
				isSupported = true;
			}
			catch
			{
				isSupported = false;
				HTTPManager.Logger.Warning("HTTPCacheService", "Cache Service Disabled!");
			}
			finally
			{
				IsSupportCheckDone = true;
			}
			return isSupported;
		}
	}

	internal static string CacheFolder { get; private set; }

	private static string LibraryPath { get; set; }

	public static bool IsDoingMaintainence => InClearThread || InMaintainenceThread;

	static HTTPCacheService()
	{
		rwLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
		UsedIndexes = new Dictionary<ulong, HTTPCacheFileInfo>();
		NextNameIDX = 1uL;
	}

	internal static void CheckSetup()
	{
		if (!IsSupported)
		{
			return;
		}
		try
		{
			SetupCacheFolder();
			LoadLibrary();
		}
		catch
		{
		}
	}

	internal static void SetupCacheFolder()
	{
		if (!IsSupported)
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(CacheFolder) || string.IsNullOrEmpty(LibraryPath))
			{
				CacheFolder = Path.Combine(HTTPManager.GetRootCacheFolder(), "HTTPCache");
				if (!HTTPManager.IOService.DirectoryExists(CacheFolder))
				{
					HTTPManager.IOService.DirectoryCreate(CacheFolder);
				}
				LibraryPath = Path.Combine(HTTPManager.GetRootCacheFolder(), "Library");
			}
		}
		catch
		{
			isSupported = false;
			HTTPManager.Logger.Warning("HTTPCacheService", "Cache Service Disabled!");
		}
	}

	internal static ulong GetNameIdx()
	{
		ulong nextNameIDX = NextNameIDX;
		do
		{
			NextNameIDX = ++NextNameIDX % ulong.MaxValue;
		}
		while (UsedIndexes.ContainsKey(NextNameIDX));
		return nextNameIDX;
	}

	internal static bool HasEntity(Uri uri)
	{
		if (!IsSupported)
		{
			return false;
		}
		CheckSetup();
		rwLock.EnterReadLock();
		try
		{
			return library.ContainsKey(uri);
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	public static bool DeleteEntity(Uri uri, bool removeFromLibrary = true)
	{
		if (!IsSupported)
		{
			return false;
		}
		CheckSetup();
		rwLock.EnterUpgradeableReadLock();
		try
		{
			DeleteEntityImpl(uri, removeFromLibrary, useLocking: true);
			return true;
		}
		finally
		{
			rwLock.ExitUpgradeableReadLock();
		}
	}

	private static void DeleteEntityImpl(Uri uri, bool removeFromLibrary = true, bool useLocking = false)
	{
		HTTPCacheFileInfo value;
		bool flag = library.TryGetValue(uri, out value);
		if (flag)
		{
			value.Delete();
		}
		if (flag && removeFromLibrary)
		{
			rwLock.EnterWriteLock();
			library.Remove(uri);
			UsedIndexes.Remove(value.MappedNameIDX);
			rwLock.ExitWriteLock();
		}
	}

	internal static bool IsCachedEntityExpiresInTheFuture(HTTPRequest request)
	{
		if (!IsSupported)
		{
			return false;
		}
		CheckSetup();
		HTTPCacheFileInfo value = null;
		rwLock.EnterReadLock();
		try
		{
			if (!library.TryGetValue(request.CurrentUri, out value))
			{
				return false;
			}
		}
		finally
		{
			rwLock.ExitReadLock();
		}
		return value.WillExpireInTheFuture();
	}

	internal static void SetHeaders(HTTPRequest request)
	{
		if (!IsSupported)
		{
			return;
		}
		CheckSetup();
		request.RemoveHeader("If-None-Match");
		request.RemoveHeader("If-Modified-Since");
		HTTPCacheFileInfo value = null;
		rwLock.EnterReadLock();
		try
		{
			if (!library.TryGetValue(request.CurrentUri, out value))
			{
				return;
			}
		}
		finally
		{
			rwLock.ExitReadLock();
		}
		value.SetUpRevalidationHeaders(request);
	}

	internal static HTTPCacheFileInfo GetEntity(Uri uri)
	{
		if (!IsSupported)
		{
			return null;
		}
		CheckSetup();
		HTTPCacheFileInfo value = null;
		rwLock.EnterReadLock();
		try
		{
			library.TryGetValue(uri, out value);
		}
		finally
		{
			rwLock.ExitReadLock();
		}
		return value;
	}

	internal static HTTPResponse GetFullResponse(HTTPRequest request)
	{
		if (!IsSupported)
		{
			return null;
		}
		CheckSetup();
		HTTPCacheFileInfo value = null;
		rwLock.EnterReadLock();
		try
		{
			if (!library.TryGetValue(request.CurrentUri, out value))
			{
				return null;
			}
			return value.ReadResponseTo(request);
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	internal static bool IsCacheble(Uri uri, HTTPMethods method, HTTPResponse response)
	{
		if (!IsSupported)
		{
			return false;
		}
		if (method != 0)
		{
			return false;
		}
		if (response == null)
		{
			return false;
		}
		if (response.StatusCode < 200 || response.StatusCode >= 400)
		{
			return false;
		}
		List<string> headerValues = response.GetHeaderValues("cache-control");
		if (headerValues != null && headerValues.Exists(delegate(string headerValue)
		{
			string text2 = headerValue.ToLower();
			if (text2.StartsWith("max-age"))
			{
				string[] array = headerValue.FindOption("max-age");
				if (array != null && double.TryParse(array[1], out var result) && result <= 0.0)
				{
					return false;
				}
			}
			return text2.Contains("no-store") || text2.Contains("no-cache");
		}))
		{
			return false;
		}
		List<string> headerValues2 = response.GetHeaderValues("pragma");
		if (headerValues2 != null && headerValues2.Exists(delegate(string headerValue)
		{
			string text = headerValue.ToLower();
			return text.Contains("no-store") || text.Contains("no-cache");
		}))
		{
			return false;
		}
		List<string> headerValues3 = response.GetHeaderValues("content-range");
		if (headerValues3 != null)
		{
			return false;
		}
		string firstHeaderValue = response.GetFirstHeaderValue("ETag");
		if (!string.IsNullOrEmpty(firstHeaderValue))
		{
			return true;
		}
		DateTime dateTime = response.GetFirstHeaderValue("Expires").ToDateTime(DateTime.FromBinary(0L));
		if (dateTime >= DateTime.UtcNow)
		{
			return true;
		}
		if (response.GetFirstHeaderValue("Last-Modified") != null)
		{
			return true;
		}
		return false;
	}

	internal static HTTPCacheFileInfo Store(Uri uri, HTTPMethods method, HTTPResponse response)
	{
		if (response == null || response.Data == null || response.Data.Length == 0)
		{
			return null;
		}
		if (!IsSupported)
		{
			return null;
		}
		CheckSetup();
		HTTPCacheFileInfo value = null;
		rwLock.EnterWriteLock();
		try
		{
			if (!library.TryGetValue(uri, out value))
			{
				library.Add(uri, value = new HTTPCacheFileInfo(uri));
				UsedIndexes.Add(value.MappedNameIDX, value);
			}
			try
			{
				value.Store(response);
				if (HTTPManager.Logger.Level == Loglevels.All)
				{
					HTTPManager.Logger.Verbose("HTTPCacheService", $"{uri.ToString()} - Saved to cache");
				}
			}
			catch
			{
				DeleteEntityImpl(uri);
				throw;
			}
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
		return value;
	}

	internal static Stream PrepareStreamed(Uri uri, HTTPResponse response)
	{
		if (!IsSupported)
		{
			return null;
		}
		CheckSetup();
		rwLock.EnterWriteLock();
		HTTPCacheFileInfo value;
		try
		{
			if (!library.TryGetValue(uri, out value))
			{
				library.Add(uri, value = new HTTPCacheFileInfo(uri));
				UsedIndexes.Add(value.MappedNameIDX, value);
			}
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
		try
		{
			return value.GetSaveStream(response);
		}
		catch
		{
			DeleteEntityImpl(uri, removeFromLibrary: true, useLocking: true);
			throw;
		}
	}

	public static void BeginClear()
	{
		if (IsSupported && !InClearThread)
		{
			InClearThread = true;
			SetupCacheFolder();
			ThreadedRunner.RunShortLiving(ClearImpl);
		}
	}

	private static void ClearImpl()
	{
		if (!IsSupported)
		{
			return;
		}
		CheckSetup();
		rwLock.EnterWriteLock();
		try
		{
			string[] files = HTTPManager.IOService.GetFiles(CacheFolder);
			for (int i = 0; i < files.Length; i++)
			{
				try
				{
					HTTPManager.IOService.FileDelete(files[i]);
				}
				catch
				{
				}
			}
		}
		finally
		{
			UsedIndexes.Clear();
			library.Clear();
			NextNameIDX = 1uL;
			InClearThread = false;
			rwLock.ExitWriteLock();
			SaveLibrary();
		}
	}

	public static void BeginMaintainence(HTTPCacheMaintananceParams maintananceParam)
	{
		if (maintananceParam == null)
		{
			throw new ArgumentNullException("maintananceParams == null");
		}
		if (IsSupported && !InMaintainenceThread)
		{
			InMaintainenceThread = true;
			SetupCacheFolder();
			ThreadedRunner.RunShortLiving(MaintananceImpl, maintananceParam);
		}
	}

	private static void MaintananceImpl(HTTPCacheMaintananceParams maintananceParam)
	{
		CheckSetup();
		rwLock.EnterWriteLock();
		try
		{
			DateTime dateTime = DateTime.UtcNow - maintananceParam.DeleteOlder;
			List<HTTPCacheFileInfo> list = new List<HTTPCacheFileInfo>();
			foreach (KeyValuePair<Uri, HTTPCacheFileInfo> item in library)
			{
				if (item.Value.LastAccess < dateTime)
				{
					DeleteEntityImpl(item.Key, removeFromLibrary: false);
					list.Add(item.Value);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				library.Remove(list[i].Uri);
				UsedIndexes.Remove(list[i].MappedNameIDX);
			}
			list.Clear();
			ulong num = GetCacheSize();
			if (num <= maintananceParam.MaxCacheSize)
			{
				return;
			}
			List<HTTPCacheFileInfo> list2 = new List<HTTPCacheFileInfo>(library.Count);
			foreach (KeyValuePair<Uri, HTTPCacheFileInfo> item2 in library)
			{
				list2.Add(item2.Value);
			}
			list2.Sort();
			int num2 = 0;
			while (num >= maintananceParam.MaxCacheSize && num2 < list2.Count)
			{
				try
				{
					HTTPCacheFileInfo hTTPCacheFileInfo = list2[num2];
					ulong num3 = (ulong)hTTPCacheFileInfo.BodyLength;
					DeleteEntityImpl(hTTPCacheFileInfo.Uri);
					num -= num3;
				}
				catch
				{
				}
				finally
				{
					num2++;
				}
			}
		}
		finally
		{
			InMaintainenceThread = false;
			rwLock.ExitWriteLock();
			SaveLibrary();
		}
	}

	public static int GetCacheEntityCount()
	{
		if (!IsSupported)
		{
			return 0;
		}
		CheckSetup();
		rwLock.EnterReadLock();
		try
		{
			return library.Count;
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	public static ulong GetCacheSize()
	{
		ulong num = 0uL;
		if (!IsSupported)
		{
			return num;
		}
		CheckSetup();
		rwLock.EnterReadLock();
		try
		{
			foreach (KeyValuePair<Uri, HTTPCacheFileInfo> item in library)
			{
				if (item.Value.BodyLength > 0)
				{
					num += (ulong)item.Value.BodyLength;
				}
			}
			return num;
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	private static void LoadLibrary()
	{
		if (library != null || !IsSupported)
		{
			return;
		}
		int num = 1;
		rwLock.EnterWriteLock();
		library = new Dictionary<Uri, HTTPCacheFileInfo>(new UriComparer());
		try
		{
			using Stream input = HTTPManager.IOService.CreateFileStream(LibraryPath, FileStreamModes.Open);
			using BinaryReader binaryReader = new BinaryReader(input);
			num = binaryReader.ReadInt32();
			if (num > 1)
			{
				NextNameIDX = binaryReader.ReadUInt64();
			}
			int num2 = binaryReader.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				Uri uri = new Uri(binaryReader.ReadString());
				HTTPCacheFileInfo hTTPCacheFileInfo = new HTTPCacheFileInfo(uri, binaryReader, num);
				if (hTTPCacheFileInfo.IsExists())
				{
					library.Add(uri, hTTPCacheFileInfo);
					if (num > 1)
					{
						UsedIndexes.Add(hTTPCacheFileInfo.MappedNameIDX, hTTPCacheFileInfo);
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
		if (num == 1)
		{
			BeginClear();
		}
		else
		{
			DeleteUnusedFiles();
		}
	}

	internal static void SaveLibrary()
	{
		if (library == null || !IsSupported)
		{
			return;
		}
		rwLock.EnterReadLock();
		try
		{
			using Stream output = HTTPManager.IOService.CreateFileStream(LibraryPath, FileStreamModes.Create);
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			binaryWriter.Write(2);
			binaryWriter.Write(NextNameIDX);
			binaryWriter.Write(library.Count);
			foreach (KeyValuePair<Uri, HTTPCacheFileInfo> item in library)
			{
				binaryWriter.Write(item.Key.ToString());
				item.Value.SaveTo(binaryWriter);
			}
		}
		catch
		{
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}

	internal static void SetBodyLength(Uri uri, int bodyLength)
	{
		if (!IsSupported)
		{
			return;
		}
		CheckSetup();
		rwLock.EnterUpgradeableReadLock();
		try
		{
			if (library.TryGetValue(uri, out var value))
			{
				value.BodyLength = bodyLength;
				return;
			}
			rwLock.EnterWriteLock();
			try
			{
				library.Add(uri, value = new HTTPCacheFileInfo(uri, DateTime.UtcNow, bodyLength));
				UsedIndexes.Add(value.MappedNameIDX, value);
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
		}
		finally
		{
			rwLock.ExitUpgradeableReadLock();
		}
	}

	private static void DeleteUnusedFiles()
	{
		if (!IsSupported)
		{
			return;
		}
		CheckSetup();
		string[] files = HTTPManager.IOService.GetFiles(CacheFolder);
		for (int i = 0; i < files.Length; i++)
		{
			try
			{
				string fileName = Path.GetFileName(files[i]);
				ulong result = 0uL;
				bool flag = false;
				if (ulong.TryParse(fileName, NumberStyles.AllowHexSpecifier, null, out result))
				{
					rwLock.EnterReadLock();
					try
					{
						flag = !UsedIndexes.ContainsKey(result);
					}
					finally
					{
						rwLock.ExitReadLock();
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					HTTPManager.IOService.FileDelete(files[i]);
				}
			}
			catch
			{
			}
		}
	}
}
