#define ENABLE_PROFILER
using System.Collections.Generic;
using Entitas;
using UnityEngine.Profiling;

public class Feature : Systems
{
	private List<string> _initializeSystemNames;

	private List<string> _executeSystemNames;

	private List<string> _cleanupSystemNames;

	private List<string> _tearDownSystemNames;

	public Feature(string name)
		: this()
	{
	}

	public Feature()
	{
		_initializeSystemNames = new List<string>();
		_executeSystemNames = new List<string>();
		_cleanupSystemNames = new List<string>();
		_tearDownSystemNames = new List<string>();
	}

	public override Systems Add(ISystem system)
	{
		string fullName = system.GetType().FullName;
		if (system is IInitializeSystem)
		{
			_initializeSystemNames.Add(fullName);
		}
		if (system is IExecuteSystem)
		{
			_executeSystemNames.Add(fullName);
		}
		if (system is ICleanupSystem)
		{
			_cleanupSystemNames.Add(fullName);
		}
		if (system is ITearDownSystem)
		{
			_tearDownSystemNames.Add(fullName);
		}
		return base.Add(system);
	}

	public override void Initialize()
	{
		for (int i = 0; i < _initializeSystems.Count; i++)
		{
			Profiler.BeginSample(_initializeSystemNames[i]);
			_initializeSystems[i].Initialize();
			Profiler.EndSample();
		}
	}

	public override void Execute()
	{
		for (int i = 0; i < _executeSystems.Count; i++)
		{
			Profiler.BeginSample(_executeSystemNames[i]);
			_executeSystems[i].Execute();
			Profiler.EndSample();
		}
	}

	public override void Cleanup()
	{
		for (int i = 0; i < _cleanupSystems.Count; i++)
		{
			Profiler.BeginSample(_cleanupSystemNames[i]);
			_cleanupSystems[i].Cleanup();
			Profiler.EndSample();
		}
	}

	public override void TearDown()
	{
		for (int i = 0; i < _tearDownSystems.Count; i++)
		{
			Profiler.BeginSample(_tearDownSystemNames[i]);
			_tearDownSystems[i].TearDown();
			Profiler.EndSample();
		}
	}
}
