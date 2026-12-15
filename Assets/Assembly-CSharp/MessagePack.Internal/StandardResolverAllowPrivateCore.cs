using System.Linq;
using MessagePack.Formatters;
using MessagePack.Resolvers;

namespace MessagePack.Internal;

internal sealed class StandardResolverAllowPrivateCore : IFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IMessagePackFormatter<T> formatter;

		static FormatterCache()
		{
			IFormatterResolver[] resolvers = StandardResolverAllowPrivateCore.resolvers;
			foreach (IFormatterResolver formatterResolver in resolvers)
			{
				IMessagePackFormatter<T> messagePackFormatter = formatterResolver.GetFormatter<T>();
				if (messagePackFormatter != null)
				{
					formatter = messagePackFormatter;
					break;
				}
			}
		}
	}

	public static readonly IFormatterResolver Instance = new StandardResolverAllowPrivateCore();

	private static readonly IFormatterResolver[] resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[1] { DynamicObjectResolverAllowPrivate.Instance }).ToArray();

	private StandardResolverAllowPrivateCore()
	{
	}

	public IMessagePackFormatter<T> GetFormatter<T>()
	{
		return FormatterCache<T>.formatter;
	}
}
