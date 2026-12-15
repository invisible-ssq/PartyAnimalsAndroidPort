public class BoneTransUpdaterContainer
{
	public enum SyncMode
	{
		LocalGame,
		Server,
		Client
	}

	public static SyncMode syncMode = SyncMode.LocalGame;

	internal static BoneTransUpdater updater;
}
