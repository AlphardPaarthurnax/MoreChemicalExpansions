using HarmonyLib;

namespace MoreChemicalExpansions.core.machine
{
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.RunNightlyChemicalSimulation))]
    public static class hMachineSkipNight
    {
        public static bool IsActive { get; private set; }

        [HarmonyPrefix]
        private static void Prefix(out bool __state)
        {
            __state = IsActive;
            IsActive = true;
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            IsActive = __state;
        }
    }
}