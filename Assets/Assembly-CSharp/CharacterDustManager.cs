using System.Collections.Generic;
using UnityEngine;

public class CharacterDustManager : MonoBehaviour
{
	public List<CharacterDustBase> characterDusts;

	public bool runDustManager = true;

	private void Update()
	{
		if (runDustManager)
		{
			bool autoSyncTransforms = Physics.autoSyncTransforms;
			Physics.autoSyncTransforms = false;
			for (int i = 0; i < characterDusts.Count; i++)
			{
				characterDusts[i].CustomUpdate(Time.deltaTime);
			}
			Physics.autoSyncTransforms = autoSyncTransforms;
		}
	}
}
