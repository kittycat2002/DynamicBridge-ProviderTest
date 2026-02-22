using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using Dalamud.Plugin.Services;
using DynamicBridge_ProviderTest.Windows;
using JetBrains.Annotations;

namespace DynamicBridge_ProviderTest;

[UsedImplicitly]
public sealed class Plugin : IDalamudPlugin
{
	[PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
	[PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
	[PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
	[PluginService] internal static IClientState ClientState { get; private set; } = null!;
	[PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
	[PluginService] internal static IDataManager DataManager { get; private set; } = null!;
	[PluginService] internal static IPluginLog Log { get; private set; } = null!;

	public readonly WindowSystem windowSystem = new("DynamicBridge_ProviderTest");
	private readonly MainWindow mainWindow;
	
	internal ICallGateSubscriber<int, string, string, bool>? subscriberRegister;
	internal ICallGateSubscriber<string, List<(string name, string label)>, HashSet<string>, bool>? subscriberUpdate;
	internal readonly HashSet<string> activeConditions = [];
	
	public Plugin()
	{
		mainWindow = new MainWindow(this);
		windowSystem.AddWindow(mainWindow);
		
		PluginInterface.UiBuilder.Draw += windowSystem.Draw;
		PluginInterface.UiBuilder.OpenMainUi += OpenMainGui;
		PluginInterface.ActivePluginsChanged += PluginsChanged;
		
		if (PluginInterface.InstalledPlugins.Any(plugin => plugin is { InternalName: "DynamicBridge", IsLoaded: true }))
		{
			_ = OnDynamicBridgeLoaded();
		}
	}

	public void OpenMainGui() => mainWindow.Toggle();
	
	public void PluginsChanged(IActivePluginsChangedEventArgs args)
	{
		string[] affectedInternalNames = args.AffectedInternalNames as string[] ?? args.AffectedInternalNames.ToArray();
		Log.Debug(args.Kind.ToString());
		Log.Debug(string.Join(", ", affectedInternalNames));
		if (args.Kind != PluginListInvalidationKind.Loaded) return;
		if (affectedInternalNames.Contains("DynamicBridge"))
		{
			_ = OnDynamicBridgeLoaded();
		}
	}

	public async Task OnDynamicBridgeLoaded()
	{
		await Task.Delay(300); // Dynamic Bridge isn't actually ready when it's done loading, quick hack.
		subscriberRegister = PluginInterface.GetIpcSubscriber<int, string, string, bool>("ConditionsManager.RegisterCondition");
		subscriberUpdate = PluginInterface.GetIpcSubscriber<string, List<(string name, string label)>, HashSet<string>, bool>(
				"ConditionsManager.UpdateFilter");
		subscriberRegister.InvokeFunc(0, "AnyTest", "Any Test");
		subscriberUpdate.InvokeFunc("AnyTest", [("a", "Condition A"), ("b", "Condition B"), ("c", "Condition C")],
			activeConditions);
		subscriberRegister.InvokeFunc(1, "AllTest", "All Test");
		subscriberUpdate.InvokeFunc("AllTest", [("a", "Condition A"), ("b", "Condition B"), ("c", "Condition C")],
			activeConditions);
	}
	
	public void Dispose()
	{
		PluginInterface.UiBuilder.Draw -= windowSystem.Draw;
		PluginInterface.UiBuilder.OpenMainUi -= OpenMainGui;
		PluginInterface.ActivePluginsChanged -= PluginsChanged;
	}
}