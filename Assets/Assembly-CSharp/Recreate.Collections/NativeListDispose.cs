using Recreate.Collections.LowLevel.Unsafe;
using Unity.Collections.LowLevel.Unsafe;

namespace Recreate.Collections;

[NativeContainer]
internal struct NativeListDispose
{
	[NativeDisableUnsafePtrRestriction]
	public unsafe UnsafeList* m_ListData;

	public unsafe void Dispose()
	{
		UnsafeList.Destroy(m_ListData);
	}
}
