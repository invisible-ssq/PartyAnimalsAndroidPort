namespace Recreate.Scripts.Network.Account;

public class PlayerBasicData
{
	public enum OperateType
	{
		Set,
		Add
	}

	public long gameTime = 0L;

	public long battleTime = 0L;

	public int battleCount = 0;

	public int victoryCount = 0;

	public int killCount = 0;

	public int assistCount = 0;

	public int deathCount = 0;

	public int experience = 0;

	public int level = 0;

	public int levelRank = -1;

	public static PlayerBasicData AssignNew(PlayerBasicData target, PlayerBasicData source)
	{
		PlayerBasicData playerBasicData = new PlayerBasicData(target);
		if (source.gameTime != 0)
		{
			playerBasicData.gameTime = source.gameTime;
		}
		if (source.battleTime != 0)
		{
			playerBasicData.battleTime = source.battleTime;
		}
		if (source.battleCount != 0)
		{
			playerBasicData.battleCount = source.battleCount;
		}
		if (source.victoryCount != 0)
		{
			playerBasicData.victoryCount = source.victoryCount;
		}
		if (source.killCount != 0)
		{
			playerBasicData.killCount = source.killCount;
		}
		if (source.assistCount != 0)
		{
			playerBasicData.assistCount = source.assistCount;
		}
		if (source.deathCount != 0)
		{
			playerBasicData.deathCount = source.deathCount;
		}
		return playerBasicData;
	}

	public PlayerBasicData()
	{
	}

	public PlayerBasicData(PlayerBasicData data)
	{
		gameTime = data.gameTime;
		battleTime = data.battleTime;
		battleCount = data.battleCount;
		victoryCount = data.victoryCount;
		killCount = data.killCount;
		assistCount = data.assistCount;
		deathCount = data.deathCount;
		level = data.level;
		experience = data.experience;
		levelRank = data.levelRank;
	}

	public override string ToString()
	{
		return $"PlayerBasicData: gameTime:{gameTime}, battleTime:{battleTime}, battleCount:{battleCount}, victoryCount:{victoryCount}, killCount:{killCount}, assistCount:{assistCount}, deathCount:{deathCount}, level:{level}, experience:{experience}, levelRank:{levelRank}";
	}
}
