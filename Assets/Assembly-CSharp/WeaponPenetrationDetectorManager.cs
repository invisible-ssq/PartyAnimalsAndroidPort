public static class WeaponPenetrationDetectorManager
{
	public static WeaponPenetrationDetectorUpdater Updater;

	public static void RemoveWeaponPenetrationDetectorUpdater()
	{
		Updater = null;
	}
}
