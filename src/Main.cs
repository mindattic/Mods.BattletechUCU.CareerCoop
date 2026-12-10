using Mods.BattletechUCU.MechCommander.Coop;

namespace Mods.BattletechUCU.MechCommander.CareerCoop
{
    /// <summary>
    /// ModTek entry point (mod.json DLLEntryPoint). Switches on Career co-op. The co-op itself is MechCommander Shared's
    /// core (src\Coop in Shared, compiled into this DLL): with CampaignCoop installed too, whichever loads first runs the
    /// core for both modes and the other only adds its mode, so nothing is patched twice.
    /// </summary>
    public static class Main
    {
        public static void Init(string modDirectory, string settingsJson) =>
            CoopCore.Start("Mods.BattletechUCU.MechCommander.CareerCoop", modDirectory, settingsJson, CoopMode.Career);
    }
}
