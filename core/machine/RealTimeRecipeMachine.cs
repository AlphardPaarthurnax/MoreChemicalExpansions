// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
namespace MoreChemicalExpansions.core.machine
{
    public class RealTimeRecipeMachine : RecipeMachine
    {
        public bool onRun = false;
        protected RealTimeRecipeMachine(int baseQuality) : base(0, 1, baseQuality) { }
        protected override GameItem OnCreateItem(string id, string name, string description, string atlas, string sprite)
        {
            GameItem item = base.OnCreateItem(id, name, description, atlas, sprite);
            // 移除周期加工
            item.onCycleEndSlotItemFunc = null;
            // 注册实时加工
            item.onOneSecondItemFunc += OnTick;
            return item;
        }
        private void OnTick(GameItem item, GameInventory inventory, SlotMarker slot)
        {
            if (ChemicalHelper.IsNightSimulationRunning)
                return;

            preCheck();
            
            if (onRun)
                ProcessRecipes();
        }
        protected virtual void preCheck() { }
        protected void ProcessRecipes()
        {
            getInventory();

            foreach (MachineRecipe recipe in machineRecipe)
            {
                if (!recipe.matchRecipe(itemInventory))
                    continue;

                if (recipe.Process(this))
                    getInventory();
            }
        }
    }
}