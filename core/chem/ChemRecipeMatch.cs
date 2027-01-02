// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace MoreChemicalExpansions.core.chem
{
    [HarmonyPatch]
    public static class ChemRecipeMatch
    {
        internal static bool Ready;

        private const string Owner = "mod.more_chemical_expansions";

        private static readonly MethodInfo Reaction = AccessTools.Method(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction));
        private static readonly MethodInfo Router = AccessTools.Method(typeof(ChemRecipeMatch), nameof(Transpiler));
        private static readonly MethodInfo Filter = AccessTools.Method(typeof(ChemRecipeMatch), nameof(CheckPatch));

        /** 自主调度 */
        private static bool TryRun(GameItem container)
        {
            if (!Ready) return false;

            foreach (BaseRecipe recipe in ChemRecipe.recipes)
            {
                recipe.Execute(container);
            }

            return true;
        }

        [HarmonyTranspiler]
        [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> code = new List<CodeInstruction>(instructions);
            MethodInfo first = AccessTools.Method(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleMicrobeHeat));
            MethodInfo last = AccessTools.Method(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleBoilingReaction));

            int start = code.FindIndex(c => c.Calls(first)) - 2;
            int end = code.FindIndex(c => c.Calls(last)) + 2;

            // 校验当前原版的 28 个反应调用
            if (start < 0 || end != start + 1 + 28 * 3 || end + 1 >= code.Count ||
                code[start].opcode != OpCodes.Ldc_I4_0 ||
                code[end].opcode != OpCodes.Ldc_I4_0 ||
                (code[end + 1].opcode != OpCodes.Ble_S &&
                 code[end + 1].opcode != OpCodes.Ble))
            {
                throw new InvalidOperationException(
                    "MCE: unexpected reaction chain.");
            }

            for (int i = start + 1; i < end; i += 3)
            {
                if (code[i].opcode != OpCodes.Ldarg_0 ||
                    code[i + 1].opcode != OpCodes.Call ||
                    !(code[i + 1].operand is MethodInfo fn) ||
                    fn.DeclaringType != typeof(ChemicalHelper) ||
                    code[i + 2].opcode != OpCodes.Add)
                {
                    throw new InvalidOperationException(
                        "MCE: modified reaction block.");
                }
            }

            Label vanilla = generator.DefineLabel();
            Label compare = generator.DefineLabel();

            CodeInstruction entry =
                new CodeInstruction(OpCodes.Ldarg_0);

            entry.labels.AddRange(code[start].labels);

            code[start].labels.Clear();
            code[start].labels.Add(vanilla);

            code[end].labels.Add(compare);

            code.InsertRange(start, new[]
            {
                entry,

                new CodeInstruction(
                    OpCodes.Call,
                    AccessTools.Method(
                        typeof(ChemRecipeMatch),
                        nameof(TryRun))),

                new CodeInstruction(OpCodes.Brfalse, vanilla),

                new CodeInstruction(OpCodes.Ldc_I4_1),

                new CodeInstruction(OpCodes.Br, compare)
            });

            return code;
        }

        // 在这里添加下一节的 CheckPatch
    }
}