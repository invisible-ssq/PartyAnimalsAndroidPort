namespace BestHTTP.Examples;

internal sealed class DateTimeData
{
	public int eventid;

	public string datetime;

	public override string ToString()
	{
		return $"[DateTimeData EventId: {eventid}, DateTime: {datetime}]";
	}
}
