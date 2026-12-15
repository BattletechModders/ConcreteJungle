
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConcreteJungle
{

    public class ModConfig
    {

        public AmbushOpts Ambush = new();
        public DevastationOpts Devastation = new();
        public ExplosionAmbushOpts ExplosionAmbush = new();
        public InfantryAmbushOpts InfantryAmbush = new();
        public MechAmbushOpts BattleArmorAmbush = new();
        public MechAmbushOpts MechAmbush = new();
        public VehicleAmbushOpts VehicleAmbush = new();

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");

            Mod.Log.Info?.Log(" -- General Ambush Options");
            Mod.Log.Info?.Log($"   MaxPerMap: {this.Ambush.MaxPerMap}  MinDistanceBetween: {this.Ambush.MinDistanceBetween}  " +
                $"BaseChance: {this.Ambush.BaseChance}  ChancePerActor: {this.Ambush.ChancePerActor}  " +
                $"SearchRadius: {this.Ambush.SearchRadius}");
            string ambushWeights = String.Join(", ", this.Ambush.AmbushWeights);
            Mod.Log.Info?.Log($" AmbushWeights: {ambushWeights}  EnableOnRound: {Ambush.EnableOnRound}");
            string blacklistedContracts = String.Join(", ", this.Ambush.BlacklistedContracts);
            Mod.Log.Info?.Log($" Blacklisted Contracts: {blacklistedContracts}");

            Mod.Log.Info?.Log(" -- Devastation Options");
            Mod.Log.Info?.Log($"   Enabled: {this.Devastation.Enabled}  " +
                $"DefaultMin: {this.Devastation.DefaultRange.MinDevastation}  DefaultMax: {this.Devastation.DefaultRange.MaxDevastation}"
                );

            Mod.Log.Info?.Log(" -- Explosive Ambush Options");
            Mod.Log.Info?.Log($"   Enabled: {this.ExplosionAmbush.Enabled}  ");
            foreach (ExplosionAmbushDef ambushDef in this.ExplosionAmbush.Ambushes)
            {
                Mod.Log.Info?.Log("   -- Explosion Ambush Def");
                Mod.Log.Info?.Log($"   Difficulty Min: {ambushDef.MinDifficulty} => Max: {ambushDef.MaxDifficulty}");
                Mod.Log.Info?.Log($"   Spawns Min: {ambushDef.MinSpawns} => Max: {ambushDef.MinSpawns}");
                Mod.Log.Info?.Log($"   AOEBlastDefs:");

                foreach (AOEBlastDef blastDef in ambushDef.SpawnPool)
                {
                    Mod.Log.Info?.Log($"   -- floatieLabel: '{blastDef.FloatieTextKey}' radius: {blastDef.Radius} damage: {blastDef.Damage} " +
                        $"heat: {blastDef.Heat} stability: {blastDef.Stability}"); ;
                    Mod.Log.Info?.Log($"      fireRadius: {blastDef.FireRadius} fireStrength: {blastDef.FireStrength} " +
                        $"fireChance: {blastDef.FireChance} fireDurationNoForest: {blastDef.FireDurationNoForest}"); ;
                }
            }

            Mod.Log.Info?.Log(" -- Infantry Ambush Options");
            Mod.Log.Info?.Log($"   Enabled: {this.InfantryAmbush.Enabled}  FreeAttackEnabled: {this.InfantryAmbush.FreeAttackEnabled}.");
            foreach (InfantryAmbushDef ambushDef in this.InfantryAmbush.Ambushes)
            {
                Mod.Log.Info?.Log("   -- Infantry Ambush Def");
                Mod.Log.Info?.Log($"   Difficulty Min: {ambushDef.MinDifficulty} => Max: {ambushDef.MaxDifficulty}");
                Mod.Log.Info?.Log($"   Spawns Min: {ambushDef.MinSpawns} => Max: {ambushDef.MinSpawns}");
                StringBuilder sb = new();
                foreach (TurretAndPilotDef loadDef in ambushDef.SpawnPool)
                {
                    sb.Append(loadDef.TurretDefId);
                    sb.Append("::");
                    sb.Append(loadDef.PilotDefId);
                    sb.Append(", ");
                }
                Mod.Log.Info?.Log($"   Turret and PilotDefs: [ {sb} ]");
            }

            Mod.Log.Info?.Log(" -- Battle Armor Ambush Options");
            Mod.Log.Info?.Log($"   Enabled: {this.BattleArmorAmbush.Enabled}  FreeAttackEnabled: {this.BattleArmorAmbush.FreeAttackEnabled}.");
            foreach (MechAmbushDef ambushDef in this.BattleArmorAmbush.Ambushes)
            {
                Mod.Log.Info?.Log("   -- Battle Armor Ambush Def");
                Mod.Log.Info?.Log($"   Difficulty Min: {ambushDef.MinDifficulty} => Max: {ambushDef.MaxDifficulty}");
                Mod.Log.Info?.Log($"   Spawns Min: {ambushDef.MinSpawns} => Max: {ambushDef.MinSpawns}");
                StringBuilder sb = new();
                foreach (MechAndPilotDef loadDef in ambushDef.SpawnPool)
                {
                    sb.Append(loadDef.MechDefId);
                    sb.Append("::");
                    sb.Append(loadDef.PilotDefId);
                    sb.Append(", ");
                }
                Mod.Log.Info?.Log($"   BA and PilotDefs: [ {sb} ]");
            }

            Mod.Log.Info?.Log(" -- Mech Ambush Options");
            Mod.Log.Info?.Log($"   Enabled: {this.MechAmbush.Enabled}  FreeAttackEnabled: {this.MechAmbush.FreeAttackEnabled}.");
            foreach (MechAmbushDef ambushDef in this.MechAmbush.Ambushes)
            {
                Mod.Log.Info?.Log("   -- Mech Ambush Def");
                Mod.Log.Info?.Log($"   Difficulty Min: {ambushDef.MinDifficulty} => Max: {ambushDef.MaxDifficulty}");
                Mod.Log.Info?.Log($"   Spawns Min: {ambushDef.MinSpawns} => Max: {ambushDef.MinSpawns}");
                StringBuilder sb = new();
                foreach (MechAndPilotDef loadDef in ambushDef.SpawnPool)
                {
                    sb.Append(loadDef.MechDefId);
                    sb.Append("::");
                    sb.Append(loadDef.PilotDefId);
                    sb.Append(", ");
                }
                Mod.Log.Info?.Log($"   Mech and PilotDefs: [ {sb} ]");
            }

            Mod.Log.Info?.Log(" -- Vehicle Ambush Options");
            Mod.Log.Info?.Log($"   Enabled: {this.VehicleAmbush.Enabled}  FreeAttackEnabled: {this.VehicleAmbush.FreeAttackEnabled}.");
            foreach (VehicleAmbushDef ambushDef in this.VehicleAmbush.Ambushes)
            {
                Mod.Log.Info?.Log("   -- Vehicle Ambush Def");
                Mod.Log.Info?.Log($"   Difficulty Min: {ambushDef.MinDifficulty} => Max: {ambushDef.MaxDifficulty}");
                Mod.Log.Info?.Log($"   Spawns Min: {ambushDef.MinSpawns} => Max: {ambushDef.MinSpawns}");
                StringBuilder sb = new();
                foreach (VehicleAndPilotDef loadDef in ambushDef.SpawnPool)
                {
                    sb.Append(loadDef.VehicleDefId);
                    sb.Append("::");
                    sb.Append(loadDef.PilotDefId);
                    sb.Append(", ");
                }
                Mod.Log.Info?.Log($"   Mech and PilotDefs: [ {sb} ]");
            }

            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }

        public void Init()
        {
            Mod.Log.Debug?.Log(" == Initializing Configuration");

            if (Mod.Config.ExplosionAmbush.Ambushes.Count == 0)
            {
                Mod.Config.ExplosionAmbush.Ambushes.Add(new ExplosionAmbushDef
                {
                    MinDifficulty = 1,
                    MaxDifficulty = 10,
                    MinSpawns = 1,
                    MaxSpawns = 6,
                    SpawnPool = [
                        new AOEBlastDef {
                            FloatieTextKey = "FT_IED_DEFAULT",
                            Radius = 120.0f,
                            Damage = 40.0f,
                            Heat = 30.0f,
                            Stability = 50.0f,
                            FireRadius = 40,
                            FireStrength = 2,
                            FireChance = 50.0f,
                            FireDurationNoForest = 2
                        }
                    ]
                });
            }

            if (Mod.Config.InfantryAmbush.Ambushes.Count == 0)
            {
                Mod.Config.InfantryAmbush.Ambushes.Add(new InfantryAmbushDef
                {
                    MinDifficulty = 1,
                    MaxDifficulty = 10,
                    MinSpawns = 2,
                    MaxSpawns = 6,
                    SpawnPool = [
                        new TurretAndPilotDef{ TurretDefId = "turretdef_Light_Shredder", PilotDefId = "pilot_d5_turret" },
                        new TurretAndPilotDef{ TurretDefId = "turretdef_Light_Laser", PilotDefId = "pilot_d5_turret" }
                    ]
                });
            }

            if (Mod.Config.BattleArmorAmbush.Ambushes.Count == 0)
            {
                Mod.Config.BattleArmorAmbush.Ambushes.Add(new MechAmbushDef
                {
                    MinDifficulty = 1,
                    MaxDifficulty = 10,
                    MinSpawns = 2,
                    MaxSpawns = 6,
                    SpawnPool = [
                        new MechAndPilotDef{ MechDefId = "mechdef_ba_is_standard", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_ba_infiltratormkii", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_ba_fashih", PilotDefId = "pilot_d3_gunner" }
                    ]
                });
            }

            if (Mod.Config.MechAmbush.Ambushes.Count == 0)
            {
                Mod.Config.MechAmbush.Ambushes.Add(new MechAmbushDef
                {
                    MinDifficulty = 1,
                    MaxDifficulty = 10,
                    MinSpawns = 2,
                    MaxSpawns = 6,
                    SpawnPool = [
                        new MechAndPilotDef{ MechDefId = "mechdef_urbanmech_UM-R60", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_urbanmech_UM-R60", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_urbanmech_UM-R60L", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_panther_PNT-9R", PilotDefId = "pilot_d3_gunner" },
                        new MechAndPilotDef{ MechDefId = "mechdef_hunchback_HBK-4G", PilotDefId = "pilot_d3_gunner" }
                    ]
                });
            }

            if (Mod.Config.VehicleAmbush.Ambushes.Count == 0)
            {
                Mod.Config.VehicleAmbush.Ambushes.Add(new VehicleAmbushDef
                {
                    MinDifficulty = 1,
                    MaxDifficulty = 10,
                    MinSpawns = 2,
                    MaxSpawns = 6,
                    SpawnPool = [
                        new VehicleAndPilotDef{ VehicleDefId = "vehicledef_BULLDOG", PilotDefId = "pilot_d3_gunner" },
                        new VehicleAndPilotDef{ VehicleDefId = "vehicledef_MANTICORE", PilotDefId = "pilot_d3_gunner" },
                        new VehicleAndPilotDef{ VehicleDefId = "vehicledef_CARRIER_SRM", PilotDefId = "pilot_d3_gunner" },
                        new VehicleAndPilotDef{ VehicleDefId = "vehicledef_CARRIER_SRM", PilotDefId = "pilot_d3_gunner" }
                    ]
                });
            }

            Mod.Log.Debug?.Log(" -- Initializing weights");
            this.BuildWeightTable();
            this.ValidateWeights();

            Mod.Log.Debug?.Log("  -- Validating factions");
            this.ValidateBlacklistedFactions();

            Mod.Log.Debug?.Log(" == Configuration Initialized");
        }

        // Translate the strings in the config to enum types
        private void BuildWeightTable()
        {
            foreach (string weightS in this.Ambush.AmbushWeights)
            {
                AmbushType enumVal = (AmbushType)Enum.Parse(typeof(AmbushType), weightS);
                this.Ambush.AmbushTypes.Add(enumVal);
            }
        }

        private void ValidateBlacklistedFactions()
        {
            List<FactionValue> allFactions = FactionEnumeration.FactionList.Where(fv => fv.DoesGainReputation).ToList();
            foreach (FactionValue faction in allFactions)
            {
                if (this.Ambush.BlacklistedFactionIds.Contains(faction.FactionDefID))
                {
                    Mod.Log.Info?.Log($"Excluding faction {faction.Name} with id: {faction.FactionDefID} from ambushes.");
                    this.Ambush.BlacklistedFactions.Add(faction);
                }

            }
        }

        // Ensure that someone hasn't configured a weight value that is currently disabled
        private void ValidateWeights()
        {
            foreach (AmbushType type in this.Ambush.AmbushTypes)
            {
                switch (type)
                {
                    case AmbushType.Explosion:
                        if (!Mod.Config.ExplosionAmbush.Enabled) throw new InvalidOperationException($"Ambush type: {type} in weight table but marked disabled!");
                        break;
                    case AmbushType.Infantry:
                        if (!Mod.Config.InfantryAmbush.Enabled) throw new InvalidOperationException($"Ambush type: {type} in weight table but marked disabled!");
                        break;
                    case AmbushType.BattleArmor:
                        if (!Mod.Config.BattleArmorAmbush.Enabled) throw new InvalidOperationException($"Ambush type: {type} in weight table but marked disabled!");
                        break;
                    case AmbushType.Mech:
                        if (!Mod.Config.MechAmbush.Enabled) throw new InvalidOperationException($"Ambush type: {type} in weight table but marked disabled!");
                        break;
                    case AmbushType.Vehicle:
                        if (!Mod.Config.VehicleAmbush.Enabled) throw new InvalidOperationException($"Ambush type: {type} in weight table but marked disabled!");
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown ambush type: {type}!");
                }
            }
        }
    }
}
