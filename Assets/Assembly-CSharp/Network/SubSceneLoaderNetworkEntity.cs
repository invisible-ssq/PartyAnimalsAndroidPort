namespace Network;

public class SubSceneLoaderNetworkEntity : BaseNetworkEntityWithoutState
{
	private SubSceneLoader m_SubSceneLoader;

	private void Start()
	{
		m_SubSceneLoader = base.gameObject.GetComponent<SubSceneLoader>();
		if (BoltNetwork.isServer)
		{
			m_SubSceneLoader.loadArtLightScene = false;
			m_SubSceneLoader.loadArtScene = false;
			m_SubSceneLoader.loadAudioScene = false;
			m_SubSceneLoader.isSendEvent = false;
		}
	}
}
