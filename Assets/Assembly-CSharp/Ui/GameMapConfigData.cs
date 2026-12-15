using System.Text;

namespace Ui;

public class GameMapConfigData
{
	public GlobalVariables.GameModeType gameModeType = GlobalVariables.GameModeType.Unknown;

	public string mapIndexListStr = string.Empty;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("gameModeType:{0}", gameModeType);
		stringBuilder.AppendFormat(", mapIndexListStr:{0}", mapIndexListStr);
		return stringBuilder.ToString();
	}
}
