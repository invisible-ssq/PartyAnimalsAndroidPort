using System.Text;

namespace Ui;

public class RequestMessage
{
	public enum State
	{
		Default,
		Accepted,
		Outdated
	}

	public State state = State.Default;

	public string accountId;

	public string accountName;

	public string displayName;

	public string specialId;

	public string avatar;

	public SerializableDateTime requestDate;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[accountId:{0}", accountId);
		stringBuilder.AppendFormat(", accountName:{0}", accountName);
		stringBuilder.AppendFormat(", displayName:{0}", displayName);
		stringBuilder.AppendFormat(", state:{0}", state);
		stringBuilder.AppendFormat(", specialId:{0}", specialId);
		stringBuilder.AppendFormat(", avatar:{0}", avatar);
		stringBuilder.AppendFormat(", requestDate:{0}.]", requestDate);
		return stringBuilder.ToString();
	}
}
