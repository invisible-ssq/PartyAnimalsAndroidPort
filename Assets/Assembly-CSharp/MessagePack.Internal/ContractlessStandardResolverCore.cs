using System.Linq;
using MessagePack.Formatters;
using MessagePack.Resolvers;

namespace MessagePack.Internal;

internal sealed class ContractlessStandardResolverCore : IFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IMessagePackFormatter<T> formatter;

		static FormatterCache()
		{
			IFormatterResolver[] resolvers = ContractlessStandardResolverCore.resolvers;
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

	public static readonly IFormatterResolver Instance = new ContractlessStandardResolverCore();

	private static readonly IFormatterResolver[] resolvers = StandardResolverHelper.DefaultResolvers.Concat(new IFormatterResolver[2]
	{
		DynamicObjectResolver.Instance,
		DynamicContractlessObjectResolver.Instance
	}).ToArray();

	private ContractlessStandardResolverCore()
	{
	}

	public IMessagePackFormatter<T> GetFormatter<T>()
	{
		return FormatterCache<T>.formatter;
	}
}
