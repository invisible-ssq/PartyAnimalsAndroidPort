// Placeholder for Harmony patches if needed later
// This file keeps the project compilable without external dependencies
using UnityEngine;

public class GlobalPatches
{
    // Можно добавить patches через Harmony later, если понадобятся доп. изменения
    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        Debug.Log("[GlobalPatches] Init called - ready for patches");
    }
}
