using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Entitas;
using Entitas.CodeGeneration.Attributes;

public class Contexts : IContexts
{
	private static Contexts _sharedInstance;

	public static Contexts sharedInstance
	{
		get
		{
			if (_sharedInstance == null)
			{
				_sharedInstance = new Contexts();
			}
			return _sharedInstance;
		}
		set
		{
			_sharedInstance = value;
		}
	}

	public GameContext game { get; set; }

	public InputContext input { get; set; }

	public IContext[] allContexts => new IContext[2] { game, input };

	public Contexts()
	{
		game = new GameContext();
		input = new InputContext();
		IEnumerable<MethodInfo> enumerable = from method in GetType().GetMethods()
			where Attribute.IsDefined(method, typeof(PostConstructorAttribute))
			select method;
		foreach (MethodInfo item in enumerable)
		{
			item.Invoke(this, null);
		}
	}

	public void Reset()
	{
		IContext[] array = allContexts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Reset();
		}
	}
}
