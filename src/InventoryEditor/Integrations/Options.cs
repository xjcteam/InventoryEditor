#if RISK_OF_OPTIONS
using RiskOfOptions;
using RiskOfOptions.Options;
using RiskOfOptions.OptionConfigs;
using System.Runtime.CompilerServices;

namespace InventoryEditor
{
    public sealed partial class Editor
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        void RegisterOptions()
        {
            ModSettingsManager.AddOption(new CheckBoxOption(pause));
            ModSettingsManager.AddOption(new CheckBoxOption(wheel));
            ModSettingsManager.AddOption(new KeyBindOption(shortcut));
            ModSettingsManager.AddOption(new IntSliderOption(opacity,new IntSliderConfig{min=25,max=100}));
            ModSettingsManager.AddOption(new IntSliderOption(size,new IntSliderConfig{min=70,max=180}));
        }
    }
}
#endif
