using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Lumina.Excel.Sheets;

namespace DynamicBridge_ProviderTest.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;

    public MainWindow(Plugin plugin)
        : base("Provider Test##DynamicBridgeProviderTestMainWindow", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;
    }

    public void Dispose() { }

    public override void Draw()
    {
	    bool condition = plugin.activeConditions.Contains("a");
        if (ImGui.Checkbox("Condition A", ref condition))
        {
	        if (condition)
	        {
		        plugin.activeConditions.Add("a");
	        }
	        else
	        {
		        plugin.activeConditions.Remove("a");
	        }
        }
        condition = plugin.activeConditions.Contains("b");
        if (ImGui.Checkbox("Condition B", ref condition))
        {
	        if (condition)
	        {
		        plugin.activeConditions.Add("b");
	        }
	        else
	        {
		        plugin.activeConditions.Remove("b");
	        }
        }
        condition = plugin.activeConditions.Contains("c");
        if (ImGui.Checkbox("Condition C", ref condition))
        {
	        if (condition)
	        {
		        plugin.activeConditions.Add("c");
	        }
	        else
	        {
		        plugin.activeConditions.Remove("c");
	        }
        }
    }
}