using UnityEngine;

public class LobbyModelController : MonoBehaviour
{
	public bool isDisabled { get; set; }

	private void Start()
	{
		if (!isDisabled)
		{
			string assetName = "Floor1";
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.GetSelfCharacterNum() % 2 == 0)
			{
				assetName = "Floor2";
			}
			SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("lobby", assetName, "Floor", base.transform);
		}
	}
}
