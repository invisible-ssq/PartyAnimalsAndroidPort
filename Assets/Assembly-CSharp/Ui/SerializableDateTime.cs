using System;

namespace Ui;

[Serializable]
public class SerializableDateTime
{
	public int millisecond;

	public int second;

	public int minute;

	public int hour;

	public int day;

	public int month;

	public int year;

	public SerializableDateTime(DateTime dateTime)
	{
		millisecond = dateTime.Millisecond;
		second = dateTime.Second;
		minute = dateTime.Minute;
		hour = dateTime.Hour;
		day = dateTime.Day;
		month = dateTime.Month;
		year = dateTime.Year;
	}

	public override string ToString()
	{
		return $"{year}/{month}/{day} {hour}:{minute}:{second}.{millisecond}";
	}

	public int CompareTo(SerializableDateTime requestDate)
	{
		int num = year.CompareTo(requestDate.year);
		if (num != 0)
		{
			return num;
		}
		num = month.CompareTo(requestDate.month);
		if (num != 0)
		{
			return num;
		}
		num = day.CompareTo(requestDate.day);
		if (num != 0)
		{
			return num;
		}
		num = hour.CompareTo(requestDate.hour);
		if (num != 0)
		{
			return num;
		}
		num = minute.CompareTo(requestDate.minute);
		if (num != 0)
		{
			return num;
		}
		num = second.CompareTo(requestDate.second);
		if (num != 0)
		{
			return num;
		}
		num = millisecond.CompareTo(requestDate.millisecond);
		if (num != 0)
		{
			return num;
		}
		return 0;
	}
}
