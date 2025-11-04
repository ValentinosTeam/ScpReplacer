using System;
using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace ScpReplacer;

// ReSharper disable once ClassNeverInstantiated.Global
public class ScpReplacer : Plugin<PluginConfig>
{
	private EventListener EventListener { get; } = new EventListener();
	public ReplaceHandler ReplaceHandler { get; private set; }
	public static ScpReplacer Instance { get; private set; }

	public override void Enable()
	{
		Instance = this;
		ReplaceHandler = new ReplaceHandler();
		CustomHandlersManager.RegisterEventsHandler(EventListener);
	}

	public override void Disable()
	{
		CustomHandlersManager.UnregisterEventsHandler(EventListener);
		ReplaceHandler = null;
		Instance = null;
	}

	public override void LoadConfigs()
	{
		if (this.TryLoadConfig<PluginConfig>("config.yml", out var config))
		{
			Config = config;
			return;
		}
		Logger.Error("Failed to load config. Using default.");
		Config = new PluginConfig();
	}

	public override string Name { get; } = "SCP Replacer";
	public override string Description { get; } = "A plugin that allows SCP players to be replaced by someone else if a replacement is available.";
	public override string Author { get; } = "Alex_Joo";
	public override Version Version { get; } = new Version(0, 0, 0);
	public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);
}
