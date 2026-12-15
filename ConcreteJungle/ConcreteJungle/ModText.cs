
using MonoMod.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConcreteJungle
{
    public class ModText
    {
        public const string FT_IED_Default = "FT_IED_DEFAULT";
        public const string FT_Turret_Death = "TURRET_DEATH";
        public Dictionary<string, string> Labels = [];

        public class QuipsConfig
        {
            public List<string> ExplosiveAmbush = [];

            public List<string> InfantryAmbush = [];

            public List<string> SpawnAmbush = [];

        }
        public QuipsConfig Quips = new();

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD LOCALIZATION BEGIN ===");

            Mod.Log.Info?.Log("  ---- LocalizedText");
            foreach (KeyValuePair<string, string> kvp in this.Labels)
            {
                Mod.Log.Info?.Log($" '{kvp.Key}' => '{kvp.Value}'");
            }

            Mod.Log.Info?.Log(" -- Quips");
            Mod.Log.Info?.Log(" ---- Explosive Quips");
            foreach (string quip in this.Quips.ExplosiveAmbush)
            {
                Mod.Log.Info?.Log($"   '{quip}'");
            }

            Mod.Log.Info?.Log(" ---- Infantry Quips");
            foreach (string quip in this.Quips.InfantryAmbush)
            {
                Mod.Log.Info?.Log($"   '{quip}'");
            }

            Mod.Log.Info?.Log(" ---- Spawn Quips");
            foreach (string quip in this.Quips.SpawnAmbush)
            {
                Mod.Log.Info?.Log($"   '{quip}'");
            }

            Mod.Log.Info?.Log("=== MOD LOCALIZATION END ===");
        }

        public void InitUnset()
        {
            Mod.Log.Debug?.Log("Initializing unset ModText values.");
            if (this.Labels.Count == 0)
            {
                Labels.AddRange(new Dictionary<string, string>()
                {
                    { FT_IED_Default, "Explosive IED" },
                    { FT_Turret_Death, "{0} DESTROYED" },
                });
            }

            if (this.Quips.ExplosiveAmbush.Count == 0)
            {
                Quips.ExplosiveAmbush.AddRange(
                [
                    "Watch your step",
                    "Pushing the plunger",
                    "Boom goes the dynamite",
                    "Not this time invaders",
                    "Blast them!"
                ]);
            }

            if (this.Quips.InfantryAmbush.Count == 0)
            {
                Quips.InfantryAmbush.AddRange(
                [
                    "Wrong neighborhood, mechwarriors!",
                    "Concentrate on the lead!",
                    "Open fire!",
                    "Fire, fire, fire!",
                    "Focus on the critical points!",
                    "Welcome to the jungle!"
                ]);
            }

            if (this.Quips.SpawnAmbush.Count == 0)
            {
                Quips.SpawnAmbush.AddRange(
                [
                    "Charge!",
                    "Get'em boys!"
                ]);
            }

        }
    }
}
