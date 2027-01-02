// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;
using System.Collections.Generic;
using System.Linq;

namespace MoreChemicalExpansions.core.chem
{
    public static class ChemRecipe
    {
        public static readonly List<BaseRecipe> recipes = new List<BaseRecipe>();
        private static bool registered;

        /** 注册普通配方 */
        public static void Register(BaseRecipe recipe)
        {
            if (recipe == null || recipes.Contains(recipe))
                return;
            int index = recipes.FindIndex(existing => existing.priority > recipe.priority);
            recipes.Insert(index < 0 ? recipes.Count : index, recipe);
        }
        /** 注册原版反应 */
        public static void RegisterVanilla(int priority, Func<GameItem, int> handler)
        {
            Register(new BaseRecipe(priority, Array.Empty<string>(), item => { handler(item); }));
        }

        public static void RegisterVanillaRecipes()
        {
            // 
            Register(microbeHeat);
            Register(microbeAlcohol);
            Register(organicWasteHeat);
            Register(dreamCapMushReaction);
            Register(nightmareCapMushReaction);
            Register(coffeeSolventExtraction);
            Register(coffeeWaterExtraction);
            Register(nomoreReaction);
            Register(dreamCapExtractDegradation);
            Register(dreamCapMushDegradation);
            Register(nightmareCapExtractDegradation);
            Register(nightmareCapMushDegradation);
            Register(organicWasteMineralization);
            Register(acidBaseMicrobeKill);
            Register(stabilizingAgentSedimentation);
            Register(proteinPrecipitation);
            Register(lipobondAgentSedimentation);
            Register(acidBaseNeutralization);
            Register(fantaHeat);
            Register(methylolHeatReaction);
            Register(chlorineReaction);
            Register(boilingReaction);
            
            // 
            Register(catalyticCultureHeat);
            Register(plantMatterCharring);
            Register(starchCharring);
            Register(sugarCharring);
            Register(charAshing);
            Register(saltpeterReaction);
            Register(blackPowderReaction);
            Register(sugarPrecipitation);
        }

        private static readonly BaseRecipe microbeHeat = new BaseRecipe(100,
            new[] { "microbe" },
            new[] { "microbe" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                int microbes = container.modifiedState.dict[Liquid.GetCurrentPartFromId("microbe")].GetInt();
                if (temp >= 100) microbes = 0;
                else if (temp >= 70) microbes = (int)(microbes * 0.8);
                container.ModifyTag(Liquid.GetCurrentPartFromId("microbe"), state => state.Enable().SetInt(microbes), true);
            });

        private static readonly BaseRecipe microbeAlcohol = new BaseRecipe(200,
            new[] { "microbe", "alcohol" },
            new[] { "microbe" },
            container =>
            {
                int alcohol = container.modifiedState.dict[Liquid.GetCurrentPartFromId("alcohol")].GetInt();
                int totalVolume = 0;
                foreach (Liquid liquid in Liquid.Liquids)
                    totalVolume += container.modifiedState.GetTag(liquid.currentPart).GetInt();
                if (alcohol < totalVolume * 0.4) return;
                int microbes = container.modifiedState.dict[Liquid.GetCurrentPartFromId("microbe")].GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("microbe"), state => state.Enable().SetInt(microbes - Math.Min(microbes, alcohol)), true);
            });
        
        private static readonly BaseRecipe catalyticCultureHeat = new BaseRecipe(250,
            new[] { "catalytic_culture" },
            new[] { "catalytic_culture" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 70) return;
                
                string part = Liquid.GetCurrentPartFromId("catalytic_culture");
                int culture = container.modifiedState.dict[part].GetInt();
                int remaining = temp >= 100 ? 0 : (int)(culture * 0.8);
                container.ModifyTag(part, state => state.Enable().SetInt(remaining), true);
            });

        private static readonly BaseRecipe organicWasteHeat = new BaseRecipe(300,
            new[] { "organic_waste" },
            new[] { "organic_waste", "physical_contaminant" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 80) return;
                int waste = container.modifiedState.dict[Liquid.GetCurrentPartFromId("organic_waste")].GetInt();
                int processed = temp >= 100 ? waste : (int)Math.Ceiling(waste * 0.15);
                container.ModifyTag(Liquid.GetCurrentPartFromId("organic_waste"), state => state.Enable().SetInt(waste - processed), true);
                int currentPhysicalContaminant = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("physical_contaminant")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("physical_contaminant"), state => state.Enable().SetInt(currentPhysicalContaminant + ((int)Math.Round(processed * 0.33))), true);
            });

        private static readonly BaseRecipe dreamCapMushReaction = new BaseRecipe(400,
            new[] { "dream_cap_mush", "alcohol" },
            new[] { "dream_cap_mush", "dream_cap_extract", "plant_matter" },
            container =>
            {
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() < 40) return;
                int mush = container.modifiedState.dict[Liquid.GetCurrentPartFromId("dream_cap_mush")].GetInt();
                int processed = Math.Min(mush, Math.Max(2000, (int)Math.Round(mush * 0.1)));
                double ratio = (double)container.modifiedState.dict[Liquid.GetCurrentPartFromId("alcohol")].GetInt() / mush;
                int extract = (int)Math.Round(processed * (0.5 * Math.Min(1, ratio / 5.0)));

                container.ModifyTag(Liquid.GetCurrentPartFromId("dream_cap_mush"), state => state.Enable().SetInt(mush - processed), true);
                int currentDreamCapExtract = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("dream_cap_extract")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("dream_cap_extract"), state => state.Enable().SetInt(currentDreamCapExtract + (extract)), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + (processed - extract)), true);
            });

        private static readonly BaseRecipe nightmareCapMushReaction = new BaseRecipe(500,
            new[] { "nightmare_cap_mush", "alcohol" },
            new[] { "nightmare_cap_mush", "nightmare_extract", "plant_matter" },
            container =>
            {
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() < 40) return;
                int mush = container.modifiedState.dict[Liquid.GetCurrentPartFromId("nightmare_cap_mush")].GetInt();
                int processed = Math.Min(mush, Math.Max(2000, (int)Math.Round(mush * 0.1)));
                double ratio = (double)container.modifiedState.dict[Liquid.GetCurrentPartFromId("alcohol")].GetInt() / mush;
                int extract = (int)Math.Round(processed * (0.5 * Math.Min(1, ratio / 5.0)));

                container.ModifyTag(Liquid.GetCurrentPartFromId("nightmare_cap_mush"), state => state.Enable().SetInt(mush - processed), true);
                int currentNightmareExtract = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("nightmare_extract")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("nightmare_extract"), state => state.Enable().SetInt(currentNightmareExtract + (extract)), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + (processed - extract)), true);
            });

        private static readonly BaseRecipe coffeeSolventExtraction = new BaseRecipe(600,
            new[] { "coffee_mush", "alcohol" },
            new[] { "coffee_mush", "caffeine", "plant_matter" },
            container =>
            {
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() < 50) return;
                int mush = container.modifiedState.dict[Liquid.GetCurrentPartFromId("coffee_mush")].GetInt();
                int alcohol = container.modifiedState.dict[Liquid.GetCurrentPartFromId("alcohol")].GetInt();
                int processed = Math.Max(1, (int)Math.Round(mush * 0.2));
                int solventBasis = Math.Max(1, (int)Math.Round(mush * 0.15));
                double productivity = Math.Min(1.0, (double)alcohol / solventBasis / 5.0) * 0.75;
                int caffeine = (int)Math.Round(processed * productivity);
                int plantMatter = processed - caffeine;
                container.ModifyTag(Liquid.GetCurrentPartFromId("coffee_mush"), state => state.Enable().SetInt(mush - processed), true);
                int currentCaffeine = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("caffeine")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("caffeine"), state => state.Enable().SetInt(currentCaffeine + caffeine), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + plantMatter), true);
            });

        private static readonly BaseRecipe coffeeWaterExtraction = new BaseRecipe(700,
            new[] { "coffee_mush", "water" },
            new[] { "coffee_mush", "caffeine", "plant_matter" },
            container =>
            {
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() < 80) return;
                int mush = container.modifiedState.dict[Liquid.GetCurrentPartFromId("coffee_mush")].GetInt();
                int water = container.modifiedState.dict[Liquid.GetCurrentPartFromId("water")].GetInt();
                int processed = Math.Max(1, (int)Math.Round(mush * 0.2));
                int waterBasis = Math.Max(1, (int)Math.Round(mush * 0.05));
                double productivity = Math.Min(1.0, (double)water / waterBasis / 5.0) * 0.125;
                int caffeine = (int)Math.Round(processed * productivity);
                int plantMatter = processed - caffeine;
                container.ModifyTag(Liquid.GetCurrentPartFromId("coffee_mush"), state => state.Enable().SetInt(mush - processed), true);
                int currentCaffeine = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("caffeine")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("caffeine"), state => state.Enable().SetInt(currentCaffeine + caffeine), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + plantMatter), true);
            });

        private static readonly BaseRecipe nomoreReaction = new BaseRecipe(800,
            new[] { "dream_cap_extract", "reducing_agent", "lipobond_agent" },
            new[] { "dream_cap_extract", "reducing_agent", "nomore", "debris" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 45 || temp > 55) return;
                int totalVolume = 0;
                foreach (Liquid liquid in Liquid.Liquids)
                    totalVolume += container.modifiedState.GetTag(liquid.currentPart).GetInt();
                if ((long)container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("alcohol")).GetInt() * 10 > totalVolume) return;
                int extract = container.modifiedState.dict[Liquid.GetCurrentPartFromId("dream_cap_extract")].GetInt();
                int reducingAgent = container.modifiedState.dict[Liquid.GetCurrentPartFromId("reducing_agent")].GetInt();
                int available = Math.Min(extract, reducingAgent);
                double catalystFactor = Math.Min(1, container.modifiedState.dict[Liquid.GetCurrentPartFromId("lipobond_agent")].GetInt() * 4.0 / extract);
                int processed = (int)Math.Round(available * (temp >= 50 ? 0.1 : 0.05) * catalystFactor);
                processed = Math.Min(available, Math.Max(processed, Math.Min(available, 100)));
                int nomore = (int)Math.Round(processed * 0.6);
                container.ModifyTag(Liquid.GetCurrentPartFromId("dream_cap_extract"), state => state.Enable().SetInt(extract - processed), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("reducing_agent"), state => state.Enable().SetInt(reducingAgent - processed), true);
                int currentNomore = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("nomore")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("nomore"), state => state.Enable().SetInt(currentNomore + (nomore)), true);
                int currentDebris = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("debris")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("debris"), state => state.Enable().SetInt(currentDebris + (processed - nomore)), true);
            });

        private static readonly BaseRecipe dreamCapExtractDegradation = new BaseRecipe(900,
            new[] { "dream_cap_extract" },
            new[] { "dream_cap_extract" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 60) return;

                double rate;
                if (temp < 70) rate = 0.1 * ((temp - 60) / 10);
                else if (temp < 100) rate = 0.1 + 0.8 * ((temp - 70) / 30);
                else rate = 0.9 + 0.1 * Math.Min((temp - 100) / 20, 1);

                int amount = container.modifiedState.dict[Liquid.GetCurrentPartFromId("dream_cap_extract")].GetInt();
                int degraded = (int)(amount * rate);
                if (degraded <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("dream_cap_extract"), state => state.Enable().SetInt(amount - degraded), true);
            });

        private static readonly BaseRecipe dreamCapMushDegradation = new BaseRecipe(1000,
            new[] { "dream_cap_mush" },
            new[] { "dream_cap_mush", "plant_matter" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 50) return;

                double rate;
                if (temp < 70) rate = 0.1 * ((temp - 50) / 10);
                else if (temp < 100) rate = 0.1 + 0.8 * ((temp - 70) / 30);
                else rate = 0.9 + 0.1 * Math.Min((temp - 100) / 20, 1);

                int amount = container.modifiedState.dict[Liquid.GetCurrentPartFromId("dream_cap_mush")].GetInt();
                int degraded = (int)(amount * rate);
                if (degraded <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("dream_cap_mush"), state => state.Enable().SetInt(amount - degraded), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + (degraded)), true);
            });

        private static readonly BaseRecipe nightmareCapExtractDegradation = new BaseRecipe(1100,
            new[] { "nightmare_extract" },
            new[] { "nightmare_extract" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 50) return;

                double rate;
                if (temp < 70) rate = 0.1 * ((temp - 50) / 2);
                else if (temp < 100) rate = 0.1 + 0.8 * ((temp - 70) / 30);
                else rate = 0.9 + 0.1 * Math.Min((temp - 100) / 20, 1);

                int amount = container.modifiedState.dict[Liquid.GetCurrentPartFromId("nightmare_extract")].GetInt();
                int degraded = (int)(amount * rate);
                if (degraded <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("nightmare_extract"), state => state.Enable().SetInt(amount - degraded), true);
            });

        private static readonly BaseRecipe nightmareCapMushDegradation = new BaseRecipe(1200,
            new[] { "nightmare_cap_mush" },
            new[] { "nightmare_cap_mush", "plant_matter" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 50) return;

                double rate;
                if (temp < 70) rate = 0.1 * ((temp - 50) / 10);
                else if (temp < 100) rate = 0.1 + 0.8 * ((temp - 70) / 30);
                else rate = 0.9 + 0.1 * Math.Min((temp - 100) / 20, 1);

                int amount = container.modifiedState.dict[Liquid.GetCurrentPartFromId("nightmare_cap_mush")].GetInt();
                int degraded = (int)(amount * rate);
                if (degraded <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("nightmare_cap_mush"), state => state.Enable().SetInt(amount - degraded), true);
                int currentPlantMatter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("plant_matter")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(currentPlantMatter + (degraded)), true);
            });
        
        private static readonly BaseRecipe plantMatterCharring = new BaseRecipe(1210,
            new[] { "plant_matter" },
            VCECompat.IsActive ? new[] { "plant_matter", "char", VCECompat.AceticAcidId } : new[] { "plant_matter", "char" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 130 || Utils.IsWet(container)) return;

                int plantMatter = container.modifiedState.dict[Liquid.GetCurrentPartFromId("plant_matter")].GetInt();
                int processed = Math.Min(plantMatter, Math.Max(100, (int)Math.Round(plantMatter * 0.2)));
                int produced = (int)Math.Round(processed * 0.5);

                if (VCECompat.IsActive)
                {
                    produced += (int)Math.Round(processed * 0.1);

                    int acetic = (int)Math.Round(processed * 0.3);
                    int current = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId(VCECompat.AceticAcidId)).GetInt();
                    container.ModifyTag(Liquid.GetCurrentPartFromId(VCECompat.AceticAcidId), state => state.Enable().SetInt(current + acetic), true);
                }
                
                container.ModifyTag(Liquid.GetCurrentPartFromId("plant_matter"), state => state.Enable().SetInt(plantMatter - processed), true);
                int charcoal = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("char")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("char"), state => state.Enable().SetInt(charcoal + produced), true);
            });

        private static readonly BaseRecipe starchCharring = new BaseRecipe(1211,
            new[] { "starch" },
            new[] { "starch", "char" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 130 || Utils.IsWet(container)) return;

                int starch = container.modifiedState.dict[Liquid.GetCurrentPartFromId("starch")].GetInt();
                int processed = Math.Min(starch, Math.Max(100, (int)Math.Round(starch * 0.2)));
                int produced = (int)Math.Round(processed * 0.5);
                container.ModifyTag(Liquid.GetCurrentPartFromId("starch"), state => state.Enable().SetInt(starch - processed), true);
                int charcoal = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("char")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("char"), state => state.Enable().SetInt(charcoal + produced), true);
            });

        private static readonly BaseRecipe sugarCharring = new BaseRecipe(1212,
            new[] { "sugar" },
            new[] { "sugar", "char" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 130 || Utils.IsWet(container)) return;

                int sugar = container.modifiedState.dict[Liquid.GetCurrentPartFromId("sugar")].GetInt();
                int processed = Math.Min(sugar, Math.Max(100, (int)Math.Round(sugar * 0.2)));
                int produced = (int)Math.Round(processed * 0.5);
                container.ModifyTag(Liquid.GetCurrentPartFromId("sugar"), state => state.Enable().SetInt(sugar - processed), true);
                int charcoal = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("char")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("char"), state => state.Enable().SetInt(charcoal + produced), true);
            });
        
        private static readonly BaseRecipe charAshing = new BaseRecipe(1220,
            new[] { "char" },
            new[] { "char", "mineral" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp <= 150 || Utils.IsWet(container)) return;
                string charPart = Liquid.GetCurrentPartFromId("char");
                string mineralPart = Liquid.GetCurrentPartFromId("mineral");
                int charcoal = container.modifiedState.dict[charPart].GetInt();
                double factor = Math.Min(1.0, (temp - 150) / 10.0);
                int burned = (int)Math.Round(charcoal * 0.005 * factor);
                if (burned <= 0) return;
                int ash = (int)Math.Round(burned * 0.25);
                int mineral = container.modifiedState.GetTag(mineralPart).GetInt();
                container.ModifyTag(charPart, state => state.Enable().SetInt(charcoal - burned), true);
                container.ModifyTag(mineralPart, state => state.Enable().SetInt(mineral + ash), true);
            });
        
        private static readonly BaseRecipe saltpeterReaction = new BaseRecipe(1230,
            new[] { "organic_waste", "mineral", "catalytic_culture" },
            new[] { "organic_waste", "mineral", "saltpeter", "debris" },
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 20 || temp > 40) return;
                string wastePart = Liquid.GetCurrentPartFromId("organic_waste");
                string mineralPart = Liquid.GetCurrentPartFromId("mineral");
                int waste = container.modifiedState.dict[wastePart].GetInt();
                int mineral = container.modifiedState.dict[mineralPart].GetInt();
                int culture = container.modifiedState.dict[Liquid.GetCurrentPartFromId("catalytic_culture")].GetInt();
                double factor = Math.Min(1.0, culture * 20.0 / waste);
                int processed = Math.Max((int)Math.Round(waste * 0.2 * factor), (int)(10 * factor));
                processed = (int)Math.Min(processed, Math.Min(waste, mineral * 40L));
                if (processed <= 0) return;
                int produced = (int)Math.Round(processed * 0.25);
                int used = Math.Min(mineral, (int)Math.Round(produced / 10.0, MidpointRounding.AwayFromZero));
                string saltPart = Liquid.GetCurrentPartFromId("saltpeter");
                string debrisPart = Liquid.GetCurrentPartFromId("debris");
                int salt = container.modifiedState.GetTag(saltPart).GetInt();
                int debris = container.modifiedState.GetTag(debrisPart).GetInt();
                container.ModifyTag(wastePart, state => state.Enable().SetInt(waste - processed), true);
                container.ModifyTag(mineralPart, state => state.Enable().SetInt(mineral - used), true);
                container.ModifyTag(saltPart, state => state.Enable().SetInt(salt + produced), true);
                container.ModifyTag(debrisPart, state => state.Enable().SetInt(debris + (processed - produced)), true);
            });

        private static readonly BaseRecipe blackPowderReaction = new BaseRecipe(1240,
            new[] {"sulfur", "saltpeter", "char" },
            new[] { "sulfur", "saltpeter", "char", "black_powder" },
            container =>
            {
                int sulfur = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("sulfur")).GetInt();
                int saltpeter = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("saltpeter")).GetInt();
                int char_ = container.modifiedState.dict[Liquid.GetCurrentPartFromId("char")].GetInt();
                int black_powder = container.modifiedState.dict[Liquid.GetCurrentPartFromId("black_powder")].GetInt();
                
                int available = Math.Min(saltpeter / 15, Math.Min(char_ / 3, sulfur / 2));
                if (available <= 0) return;
                
                int processed = Math.Min(available, Math.Max(50, (int)Math.Round(available * 0.2)));
                
                int saltpeterUsed = processed * 15;
                int charUsed = processed * 3;
                int sulfurUsed = processed * 2;
                int produced = saltpeterUsed + charUsed + sulfurUsed;
                
                container.ModifyTag(Liquid.GetCurrentPartFromId("sulfur"), state => state.Enable().SetInt(sulfur - sulfurUsed), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("saltpeter"), state => state.Enable().SetInt(saltpeter - saltpeterUsed), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("char"), state => state.Enable().SetInt(char_ - charUsed), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("black_powder"), state => state.Enable().SetInt(black_powder + produced), true);
            });
        
        private static readonly BaseRecipe organicWasteMineralization = new BaseRecipe(1300,
            new[] { "organic_waste" },
            new[] { "organic_waste", "mineral", "acid", "base" },
            container =>
            {
                int acid = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int alkali = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("base")).GetInt();
                int waste = container.modifiedState.dict[Liquid.GetCurrentPartFromId("organic_waste")].GetInt();
                int processed = (int)Math.Min(waste, (long)(acid + alkali) * 40);
                if (processed <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("organic_waste"), state => state.Enable().SetInt(waste - processed), true);
                int currentMineral = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("mineral")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("mineral"), state => state.Enable().SetInt(currentMineral + (processed / 10)), true);
                int consumed = (processed + 39) / 40;
                int acidConsumed = Math.Min(acid, consumed);
                int baseConsumed = Math.Min(alkali, consumed - acidConsumed);
                if (acidConsumed > 0) container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), state => state.Enable().SetInt(acid - acidConsumed), true);
                if (baseConsumed > 0) container.ModifyTag(Liquid.GetCurrentPartFromId("base"), state => state.Enable().SetInt(alkali - baseConsumed), true);
            });

        private static readonly BaseRecipe acidBaseMicrobeKill = new BaseRecipe(1400,
            new[] { "microbe" },
            new[] { "microbe", "acid", "base" },
            container =>
            {
                int acid = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int alkali = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("base")).GetInt();
                int microbes = container.modifiedState.dict[Liquid.GetCurrentPartFromId("microbe")].GetInt();
                int killed = (int)Math.Min(microbes, (long)(acid + alkali) * 20);
                if (killed <= 0) return;
                container.ModifyTag(Liquid.GetCurrentPartFromId("microbe"), state => state.Enable().SetInt(microbes - killed), true);
                int consumed = (killed + 99) / 100;
                int acidConsumed = Math.Min(acid, consumed);
                int baseConsumed = Math.Min(alkali, consumed - acidConsumed);
                if (acidConsumed > 0)
                    container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), state => state.Enable().SetInt(acid - acidConsumed), true);
                if (baseConsumed > 0)
                    container.ModifyTag(Liquid.GetCurrentPartFromId("base"), state => state.Enable().SetInt(alkali - baseConsumed), true);
            });

        private static readonly BaseRecipe stabilizingAgentSedimentation = new BaseRecipe(1500,
            new[] { "stabilizing_agent" },
            new[] { "stabilizing_agent", "debris", "acid", "base" },
            container =>
            {
                int acid = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int alkali = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("base")).GetInt();
                if (acid <= 0 && alkali <= 0) return;
                int agent = container.modifiedState.dict[Liquid.GetCurrentPartFromId("stabilizing_agent")].GetInt();
                int available = Math.Min(acid + alkali, agent);
                int processed = Math.Min(available, Math.Max(1000, (int)(available * 0.2)));
                container.ModifyTag(Liquid.GetCurrentPartFromId("stabilizing_agent"), state => state.Enable().SetInt(agent - processed), true);
                int currentDebris = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("debris")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("debris"), state => state.Enable().SetInt(currentDebris + (processed)), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), state => state.Enable().SetInt(Math.Max(0, acid - Math.Max(100, (int)(acid * 0.05)))), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("base"), state => state.Enable().SetInt(Math.Max(0, alkali - Math.Max(100, (int)(alkali * 0.05)))), true);
            });

        private static readonly BaseRecipe proteinPrecipitation = new BaseRecipe(1600,
            new[] { "protein" },
            new[] { "protein", "debris", "acid", "base" },
            container =>
            {
                int acid = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("acid")).GetInt();
                int alkali = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("base")).GetInt();
                int acidExcess = Math.Max(0, acid - alkali);
                int baseExcess = Math.Max(0, alkali - acid);
                int protein = container.modifiedState.dict[Liquid.GetCurrentPartFromId("protein")].GetInt();
                int available = Math.Min(protein, acidExcess + baseExcess);
                if (available <= 0) return;
                int denatured = Math.Max(1, (int)(available * 0.2));
                container.ModifyTag(Liquid.GetCurrentPartFromId("protein"), state => state.Enable().SetInt(protein - denatured), true);
                int currentDebris = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("debris")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("debris"), state => state.Enable().SetInt(currentDebris + (denatured)), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), state => state.Enable().SetInt(Math.Max(0, acid - Math.Min(acidExcess, denatured))), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("base"), state => state.Enable().SetInt(Math.Max(0, alkali - Math.Min(baseExcess, denatured))), true);
            });

        private static readonly BaseRecipe sugarPrecipitation = new BaseRecipe(1650,
            new[] { "sugar" },
            new[] { "sugar", "acid", "base", "debris" },
            container =>
            {
                string acidPart = Liquid.GetCurrentPartFromId("acid");
                string basePart = Liquid.GetCurrentPartFromId("base");
                int acid = container.modifiedState.GetTag(acidPart).GetInt();
                int alkali = container.modifiedState.GetTag(basePart).GetInt();
                if (acid == alkali) return;

                string sugarPart = Liquid.GetCurrentPartFromId("sugar");
                string debrisPart = Liquid.GetCurrentPartFromId("debris");
                int sugar = container.modifiedState.dict[sugarPart].GetInt();
                int available = Math.Min(sugar, Math.Abs(acid - alkali));
                int processed = Math.Max(1, (int)(available * 0.2));
                int debris = container.modifiedState.GetTag(debrisPart).GetInt();
                container.ModifyTag(sugarPart, state => state.Enable().SetInt(sugar - processed), true);
                container.ModifyTag(debrisPart, state => state.Enable().SetInt(debris + processed), true);
                if (acid > alkali) container.ModifyTag(acidPart, state => state.Enable().SetInt(acid - processed), true);
                else container.ModifyTag(basePart, state => state.Enable().SetInt(alkali - processed), true);
            });
        
        private static readonly BaseRecipe lipobondAgentSedimentation = new BaseRecipe(1700,
            new[] { "lipobond_agent", "fat" },
            new[] { "fat", "lipobond_agent", "debris" },
            container =>
            {
                int agent = container.modifiedState.dict[Liquid.GetCurrentPartFromId("lipobond_agent")].GetInt();
                int fat = container.modifiedState.dict[Liquid.GetCurrentPartFromId("fat")].GetInt();
                int available = (int)Math.Min(fat, (long)agent * 8);
                int sediment = Math.Min(available, Math.Max(1000, (int)(available * 0.2)));
                int consumed = sediment / 8;
                container.ModifyTag(Liquid.GetCurrentPartFromId("fat"), state => state.Enable().SetInt(fat - sediment), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("lipobond_agent"), state => state.Enable().SetInt(agent - consumed), true);
                int currentDebris = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("debris")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("debris"), state => state.Enable().SetInt(currentDebris + (sediment + consumed)), true);
            });

        private static readonly BaseRecipe acidBaseNeutralization = new BaseRecipe(1800,
            new[] { "acid", "base" },
            new[] { "acid", "base" },
            container =>
            {
                int acid = container.modifiedState.dict[Liquid.GetCurrentPartFromId("acid")].GetInt();
                int alkali = container.modifiedState.dict[Liquid.GetCurrentPartFromId("base")].GetInt();
                int available = Math.Min(acid, alkali);
                int neutralized = Math.Min(available, Math.Max(1000, (int)(available * 0.1)));
                container.ModifyTag(Liquid.GetCurrentPartFromId("acid"), state => state.Enable().SetInt(acid - neutralized), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("base"), state => state.Enable().SetInt(alkali - neutralized), true);
            });

        private static readonly BaseRecipe fantaHeat = new BaseRecipe(1900,
            new[] { "fanta" },
            new[] { "fanta" },
            container =>
            {
                int fanta = container.modifiedState.dict[Liquid.GetCurrentPartFromId("fanta")].GetInt();
                if (container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble() >= 130) fanta = (int)(fanta * 0.98);
                container.ModifyTag(Liquid.GetCurrentPartFromId("fanta"), state => state.Enable().SetInt(fanta), true);
            });

        private static readonly BaseRecipe methylolHeatReaction = new BaseRecipe(2000,
            new[] { "methylol" },
            new[] { "methylol", "reducing_agent", "fanta" },
            container =>
            {
                int methylol = container.modifiedState.dict[Liquid.GetCurrentPartFromId("methylol")].GetInt();
                int freeMethylol = methylol - container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("stabilizing_agent")).GetInt();
                if (freeMethylol <= 0) return;
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                if (temp < 110 || temp >= 130) return;
                int agent = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("reducing_agent")).GetInt();
                int available = Math.Min(freeMethylol, agent);
                int reacted = Math.Min(available, Math.Max(1000, (int)(available * (temp < 120 ? 0.025 : 0.15))));
                container.ModifyTag(Liquid.GetCurrentPartFromId("methylol"), state => state.Enable().SetInt(methylol - reacted), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("reducing_agent"), state => state.Enable().SetInt(Math.Max(0, agent - (int)Math.Round(reacted * 0.75))), true);
                int currentFanta = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("fanta")).GetInt();
                container.ModifyTag(Liquid.GetCurrentPartFromId("fanta"), state => state.Enable().SetInt(currentFanta + ((int)Math.Round(reacted * 0.1))), true);
            });

        private static readonly BaseRecipe chlorineReaction = new BaseRecipe(2100,
            new[] { "chlorine", "water" },
            new[] { "chlorine", "microbe", "chemical_contaminant", "catalytic_culture" },
            container =>
            {
                int chlorine = container.modifiedState.dict[Liquid.GetCurrentPartFromId("chlorine")].GetInt();
                int microbes = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("microbe")).GetInt();
                int contaminant = container.modifiedState.GetTag(Liquid.GetCurrentPartFromId("chemical_contaminant")).GetInt();
                int consumed = Math.Min(chlorine, 15000);
                long capacity = (long)(consumed * 5.1);
                int totalVolume = 0;
                foreach (Liquid liquid in Liquid.Liquids)
                    totalVolume += container.modifiedState.GetTag(liquid.currentPart).GetInt();
                
                int floor = (int)(totalVolume * 0.007f);
                int removed = (int)Math.Min(Math.Max(0, contaminant - floor), capacity);
                capacity -= removed;
                int killed = (int)Math.Min(microbes, capacity);
                capacity -= killed;
                string culturePart = Liquid.GetCurrentPartFromId("catalytic_culture");
                int culture = container.modifiedState.GetTag(culturePart).GetInt();
                int destroyed = (int)Math.Min(culture, capacity);
                int remaining = chlorine - consumed;
                int degraded = Math.Min(remaining, Math.Max(1000, (int)(remaining * 0.2)));

                container.ModifyTag(Liquid.GetCurrentPartFromId("chlorine"), state => state.Enable().SetInt(remaining - degraded), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("microbe"), state => state.Enable().SetInt(microbes - killed), true);
                container.ModifyTag(Liquid.GetCurrentPartFromId("chemical_contaminant"), state => state.Enable().SetInt(contaminant - removed), true);
                if (destroyed > 0) container.ModifyTag(culturePart, state => state.Enable().SetInt(culture - destroyed), true);
            });

        private static readonly BaseRecipe boilingReaction = new BaseRecipe(2200,
            Array.Empty<string>(),
            Liquid.Liquids.Where(liquid => liquid.isEvaporative).Select(liquid => liquid.identifier).ToArray(),
            container =>
            {
                double temp = container.modifiedState.GetTag("CONTAINER_TEMP_TAG").GetDouble();
                GameItem still = VCECompat.IsActive ? VCECompat.StillOf(container) : null;
                Dictionary<string, int> boiled = new Dictionary<string, int>();
                foreach (Liquid liquid in Liquid.Liquids)
                {
                    if (!liquid.isEvaporative || !(temp > liquid.boilingPoint)) continue;
                    int amount = container.modifiedState.GetTag(liquid.currentPart).GetInt();
                    if (amount <= 0) continue;
                    int evaporated = Math.Min(amount, Math.Max(100, (int)(amount * 0.02)));
                    container.ModifyTag(liquid.currentPart, state => state.Enable().SetInt(amount - evaporated), true);
                    if (still != null) boiled[liquid.identifier] = evaporated;
                }
                if (boiled.Count > 0) VCECompat.AddVapour(still, boiled);
            });
    }
}
