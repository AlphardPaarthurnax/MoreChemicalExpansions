using System;
using System.Collections.Generic;

namespace MoreChemicalExpansions
{
    public static class ChemRegistry
    {
        private sealed class Reaction
        {
            internal string Id;
            internal string Owner; // null for vanilla
            internal int Priority;
            internal Func<GameItem, bool> AppliesTo;
            internal Func<GameItem, int> Apply;
            internal bool ReportedFailure;
        }

        // Game order from ChemicalHelper.HandleTemperatureReaction in 0.46D.
        private static readonly Func<GameItem, int>[] Vanilla =
        {
            ChemicalHelper.HandleMicrobeHeat,
            ChemicalHelper.HandleMicrobeAlcohol,
            ChemicalHelper.HandleOrganicWasteHeat,
            ChemicalHelper.HandleDreamCapMushReaction,
            ChemicalHelper.HandleNightmareCapMushReaction,
            ChemicalHelper.HandleCoffeeBeanExtractionSolvent,
            ChemicalHelper.HandleCoffeeBeanExtractionWater,
            ChemicalHelper.HandleNomoreReaction,
            ChemicalHelper.HandleDreamCapExtractDegradation,
            ChemicalHelper.HandleDreamCapMushDegradation,
            ChemicalHelper.HandleNightmareCapExtractDegradation,
            ChemicalHelper.HandleNightmareCapMushDegradation,
            ChemicalHelper.HandleOrganicWasteMineralization,
            ChemicalHelper.HandleAcidBaseMicrobeKill,
            ChemicalHelper.HandleStabilizingAgentSedimentation,
            ChemicalHelper.HandleProteinPrecipitation,
            ChemicalHelper.HandleLipobondAgentSedimentation,
            ChemicalHelper.HandleAcidBaseNeutralization,
            ChemicalHelper.HandleFantaHeat,
            ChemicalHelper.HandleMethylolHeatReaction,
            ChemicalHelper.HandleChlorine,
            ChemicalHelper.HandleBoilingReaction
        };

        private static readonly List<Reaction> Reactions = new List<Reaction>();
        private static Reaction[] snapshot;

        static ChemRegistry()
        {
            for (int i = 0; i < Vanilla.Length; i++)
            {
                var handler = Vanilla[i];
                Reactions.Add(new Reaction { Id = handler.Method.Name, Priority = (i + 1) * 100, Apply = handler });
            }
            snapshot = Reactions.ToArray();
        }

        internal static bool HasCustomReactions => snapshot.Length > Vanilla.Length;

        public static bool RegisterSimple(string id, int priority, string ownerModId,
            Func<GameItem, bool> appliesTo, Func<GameItem, int> apply)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(ownerModId) || apply == null ||
                Reactions.Exists(r => r.Id == id))
                return false;

            int index = Reactions.FindIndex(r => r.Priority > priority);
            Reactions.Insert(index < 0 ? Reactions.Count : index, new Reaction
            {
                Id = id, Priority = priority, Owner = ownerModId, AppliesTo = appliesTo, Apply = apply
            });
            snapshot = Reactions.ToArray();
            return true;
        }

        public static bool RegisterLiquid(Liquid liquid, string ownerModId) =>
            ChemLiquid.RegisterLiquid(liquid, ownerModId);

        public static void UnregisterOwner(string ownerModId)
        {
            if (!string.IsNullOrWhiteSpace(ownerModId)) RemoveCustom(ownerModId);
        }

        internal static void Reset() => RemoveCustom(null);

        private static void RemoveCustom(string owner)
        {
            if (Reactions.RemoveAll(r => r.Owner != null && (owner == null || r.Owner == owner)) > 0)
                snapshot = Reactions.ToArray();

            if (owner == null)
                ChemLiquid.Reset();
            else
                ChemLiquid.UnregisterOwner(owner);
        }

        internal static int Dispatch(GameItem container, bool customOnly)
        {
            int sum = 0;
            // Registration inside a callback takes effect on the next dispatch.
            foreach (Reaction reaction in snapshot)
            {
                if (reaction.Owner == null)
                {
                    if (!customOnly) sum += reaction.Apply(container);
                    continue;
                }
                try
                {
                    if (reaction.AppliesTo == null || reaction.AppliesTo(container))
                        sum += reaction.Apply(container);
                }
                catch (Exception ex)
                {
                    if (reaction.ReportedFailure) continue;
                    reaction.ReportedFailure = true;
                    UnityEngine.Debug.LogError("[MoreChemicalExpansions] " + reaction.Owner + "/" + reaction.Id + " — " + ex);
                }
            }
            return sum;
        }
    }
}
