namespace Recreate.Collections.LowLevel.Unsafe;

public static class NativeListUnsafeUtility
{
	public unsafe static void* GetUnsafePtr<T>(this NativeList<T> list) where T : struct
	{
		return list.m_ListData->Ptr;
	}

	public unsafe static void* GetUnsafeReadOnlyPtr<T>(this NativeList<T> list) where T : struct
	{
		return list.m_ListData->Ptr;
	}

	public unsafe static void* GetInternalListDataPtrUnchecked<T>(ref NativeList<T> list) where T : struct
	{
		return list.m_ListData;
	}
}
