// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using MoreChemicalExpansions.core;
using MoreChemicalExpansions.core.machine;
using UnityEngine;

namespace MoreChemicalExpansions.main.machines
{
    public sealed class SortingMachine : RecipeMachine
    {
        private const string BatchTag = "MCE_SORTING_MACHINE_BATCH_ENABLED";
        private readonly SpritePixelElement batchLight;
        private readonly MachineryButton batchButton;
        private SortingMachine() : base(6, 1,10)
        {
            batchLight = new SpritePixelElement("Window/machinery", "radio_off");
            batchButton = new MachineryButton(Resources.shilka_buttonOff, null, null, null, ToggleBatching);
            batchButton.SetSize(16, 16);
            batchButton.onClickAudio = ModHelper.GetSoundIdentifier(Utils.ModId, "button_hard");
            ApplyBatching(false);

            MachineryText batchText = new MachineryText(Utils.Text("mce.sorting_machine.batch.text"), 8);

            GridPixelElement row = new GridPixelElement(2, 2, true);
            row.SetSpacing(8, 8);
            row.AttachPos(batchLight,  0, 0);  // 左上
            row.AttachPos(batchButton, 0, 1);  // 左下
            row.AttachPos(batchText,   1, 0);  // 右上
            
            this.addModuleBay(
                Utils.Text("mce.sorting_machine.module"),
                new[]
                {
                    MachineHelper.DEFAULT_MODULE_BAY_CONFIG, 
                    MachineHelper.MODULE_BAY_1_CONFIG, 
                    MachineHelper.MODULE_BAY_2_CONFIG
                })
                .addItemSlot(1, "item_input",Utils.Text("mce.sorting_machine.item_input"), true, 6, 6)
                .addItemSlot(2, "item_output", Utils.Text("mce.sorting_machine.item_output"), false,6, 6)
                .addCustomPanel(3, MachineHelper.Panel(Utils.Text("mce.sorting_machine.batch"), row, "batch"))
                .SetEfficiencyModule(true)
                .SetPerformanceModule(false)
                .SetQualityModule(true)
                .setEfficiencyTooltip((basis, percent, current) => new[]
                {
                    Utils.Text("mce.sorting_machine.tooltip.efficiency", basis, percent, current)
                })
                .setQualityTooltip(
                    "mce.sorting_machine.tooltip.quality.label",
                    "%",
                    (basis, percent, current) => new[]
                    {
                        Utils.Text("mce.sorting_machine.tooltip.quality.text", basis, percent, current)
                    })
                /*
                .RegisterRecipes(new MachineRecipe("mce_sort_junk",0,3,
                    new[] {
                        ("item_input", MachineRecipe.MaterialKind.Item, "junk", 1, 1.1f)
                    }, 
                    new[] { 
                        ("item_output", MachineRecipe.MaterialKind.Item, "MCE_RubbishPlastic", 1, 0.5f), 
                        ("item_output", MachineRecipe.MaterialKind.Item, "MCE_CIRubbishPlastic", 1, 0.5f)
                }))*/;
        }
        internal static GameItem Create()
        {
            SortingMachine sorter = new SortingMachine();
            GameItem item = sorter.OnCreateItem("MCE_SortingMachine", Utils.Text("mce.sorting_machine.name"), 
                    Utils.Text("mce.sorting_machine.description"), "Items/items_tool2", "furnace")
                .SetSpriteAndShapeFromMod(Utils.ModId, "sorting_machine")
                .SetShape(new GridShapeBuilder().SetDataFill(3, 3).Build())
                .SetValue(200);
            return item;
        }
        protected override void Save()
        {
            machineItem.state.GetTag(BatchTag).SetEnabled(enableBatching);
        }
        protected override void Load(GameItem item)
        {
            ApplyBatching(item.state.IsTag(BatchTag));
        }
        private void ToggleBatching()
        {
            ApplyBatching(!enableBatching);
        }
        private void ApplyBatching(bool enabled)
        {
            EnableBatching(enabled);

            batchLight.SetSprite(enabled ? Resources.shilka_lightOn : Resources.shilka_lightOff);
            batchLight.Validate();

            Sprite face = enabled ? Resources.shilka_buttonOn : Resources.shilka_buttonOff;
            batchButton.SetFaceSprites(face, null, null, null);
        }
    }
}