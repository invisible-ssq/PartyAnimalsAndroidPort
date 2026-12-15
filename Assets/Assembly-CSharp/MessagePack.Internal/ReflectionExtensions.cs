using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal;

internal static class ReflectionExtensions
{
	public static bool IsNullable(this TypeInfo type)
	{
		return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
	}

	public static bool IsPublic(this TypeInfo type)
	{
		return type.IsPublic;
	}

	public static bool IsAnonymous(this TypeInfo type)
	{
		return type.GetCustomAttribute<CompilerGeneratedAttribute>() != null && type.IsGenericType && type.Name.Contains("AnonymousType") && (type.Name.StartsWith("<>") || type.Name.StartsWith("VB$")) && (type.Attributes & TypeAttributes.NotPublic) == 0;
	}

	public static bool IsIndexer(this PropertyInfo propertyInfo)
	{
		return propertyInfo.GetIndexParameters().Length != 0;
	}
}
