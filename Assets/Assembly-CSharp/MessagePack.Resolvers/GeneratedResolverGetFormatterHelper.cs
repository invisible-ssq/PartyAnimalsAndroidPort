using System;
using System.Collections.Generic;
using ConfigData;
using MessagePack.Formatters;
using MessagePack.Formatters.ConfigData;

namespace MessagePack.Resolvers;

internal static class GeneratedResolverGetFormatterHelper
{
	private static readonly Dictionary<Type, int> lookup;

	static GeneratedResolverGetFormatterHelper()
	{
		lookup = new Dictionary<Type, int>(26)
		{
			{
				typeof(List<string>),
				0
			},
			{
				typeof(Dictionary<string, AccountPortrait>),
				1
			},
			{
				typeof(Dictionary<string, AdditiveScene>),
				2
			},
			{
				typeof(Dictionary<int, AiDeathMatchDispositionConfig>),
				3
			},
			{
				typeof(Dictionary<int, AiSceneAotLoadData>),
				4
			},
			{
				typeof(Dictionary<string, GameConfig>),
				5
			},
			{
				typeof(Dictionary<int, LevelExperience>),
				6
			},
			{
				typeof(Dictionary<string, RoomListForDebug>),
				7
			},
			{
				typeof(Dictionary<int, SelectableScene>),
				8
			},
			{
				typeof(Dictionary<string, Skin>),
				9
			},
			{
				typeof(Dictionary<string, SkinParameter>),
				10
			},
			{
				typeof(Dictionary<int, SoundConfig>),
				11
			},
			{
				typeof(Dictionary<string, ConfigData.Weapon>),
				12
			},
			{
				typeof(AiSceneAotLoadData),
				13
			},
			{
				typeof(AiDeathMatchDispositionConfig),
				14
			},
			{
				typeof(AccountPortrait),
				15
			},
			{
				typeof(AdditiveScene),
				16
			},
			{
				typeof(GameConfig),
				17
			},
			{
				typeof(LevelExperience),
				18
			},
			{
				typeof(RoomListForDebug),
				19
			},
			{
				typeof(SelectableScene),
				20
			},
			{
				typeof(Skin),
				21
			},
			{
				typeof(SkinParameter),
				22
			},
			{
				typeof(SoundConfig),
				23
			},
			{
				typeof(ConfigData.Weapon),
				24
			},
			{
				typeof(ConfigDataDict),
				25
			}
		};
	}

	internal static object GetFormatter(Type t)
	{
		if (!lookup.TryGetValue(t, out var value))
		{
			return null;
		}
		return value switch
		{
			0 => new ListFormatter<string>(), 
			1 => new DictionaryFormatter<string, AccountPortrait>(), 
			2 => new DictionaryFormatter<string, AdditiveScene>(), 
			3 => new DictionaryFormatter<int, AiDeathMatchDispositionConfig>(), 
			4 => new DictionaryFormatter<int, AiSceneAotLoadData>(), 
			5 => new DictionaryFormatter<string, GameConfig>(), 
			6 => new DictionaryFormatter<int, LevelExperience>(), 
			7 => new DictionaryFormatter<string, RoomListForDebug>(), 
			8 => new DictionaryFormatter<int, SelectableScene>(), 
			9 => new DictionaryFormatter<string, Skin>(), 
			10 => new DictionaryFormatter<string, SkinParameter>(), 
			11 => new DictionaryFormatter<int, SoundConfig>(), 
			12 => new DictionaryFormatter<string, ConfigData.Weapon>(), 
			13 => new AiSceneAotLoadDataFormatter(), 
			14 => new AiDeathMatchDispositionConfigFormatter(), 
			15 => new AccountPortraitFormatter(), 
			16 => new AdditiveSceneFormatter(), 
			17 => new GameConfigFormatter(), 
			18 => new LevelExperienceFormatter(), 
			19 => new RoomListForDebugFormatter(), 
			20 => new SelectableSceneFormatter(), 
			21 => new SkinFormatter(), 
			22 => new SkinParameterFormatter(), 
			23 => new SoundConfigFormatter(), 
			24 => new WeaponFormatter(), 
			25 => new ConfigDataDictFormatter(), 
			_ => null, 
		};
	}
}
