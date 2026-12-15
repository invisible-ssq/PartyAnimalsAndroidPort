using MessagePack.Formatters;

namespace MessagePack.Resolvers;

public class GeneratedResolver : IFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IMessagePackFormatter<T> formatter;

		static FormatterCache()
		{
			object obj = GeneratedResolverGetFormatterHelper.GetFormatter(typeof(T));
			if (obj != null)
			{
				formatter = (IMessagePackFormatter<T>)obj;
			}
		}
	}

	public static readonly IFormatterResolver Instance = new GeneratedResolver();

	private GeneratedResolver()
	{
	}

	public IMessagePackFormatter<T> GetFormatter<T>()
	{
		return FormatterCache<T>.formatter;
	}
}
