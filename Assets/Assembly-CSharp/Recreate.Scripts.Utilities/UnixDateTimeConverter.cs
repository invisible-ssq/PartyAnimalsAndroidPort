using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Recreate.Scripts.Utilities;

public class UnixDateTimeConverter : DateTimeConverterBase
{
	private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value is DateTime dateTime)
		{
			long num = (long)(dateTime.ToUniversalTime() - UnixEpoch).TotalSeconds;
			if (num < 0)
			{
				throw new JsonSerializationException("Cannot convert date value that is before Unix epoch of 00:00:00 UTC on 1 January 1970.");
			}
			writer.WriteValue(num);
			return;
		}
		throw new JsonSerializationException("Expected date object value.");
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		long result;
		if (reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.Float)
		{
			result = (long)double.Parse(reader.Value.ToString());
		}
		else
		{
			if (reader.TokenType != JsonToken.String)
			{
				throw new JsonException($"Unexpected token parsing date. Expected Integer or String, got {reader.TokenType}");
			}
			if (!long.TryParse((string)reader.Value, out result))
			{
				throw new JsonException($"Cannot convert invalid value {reader.Value} to {objectType}");
			}
		}
		if (result >= 0)
		{
			DateTime dateTime = UnixEpoch.AddSeconds(result);
			return dateTime;
		}
		throw new JsonException($"Cannot convert value that is before Unix epoch of 00:00:00 UTC on 1 January 1970 to {objectType}.");
	}
}
