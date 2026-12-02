using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LocalMedievalNewColonyPreset
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        static Bootstrap()
        {
            new Harmony("local.medieval.newcolony.preset").PatchAll();
            Log.Message("[中世纪新殖民地预设] 五人战场兄弟剧本已加载。");
        }
    }

    internal static class TestMode
    {
        public static readonly bool Enabled = Environment.GetCommandLineArgs()
            .Any(arg => string.Equals(arg, "-battlebrotherstest", StringComparison.OrdinalIgnoreCase));
    }

    [HarmonyPatch(typeof(Root_Play), nameof(Root_Play.SetupForQuickTestPlay))]
    public static class BattleBrotherQuickTestScenarioPatch
    {
        public static void Prefix()
        {
            if (!TestMode.Enabled)
            {
                return;
            }

            ScenarioDef testScenario = DefDatabase<ScenarioDef>.GetNamed("Local_FiveBattleBrothersConquest");
            ScenarioDefOf.Crashlanded.scenario = testScenario.scenario;
            Log.Message("[战场兄弟测试] 已将 quicktest 开局切换为五人征服剧本。");
        }
    }

    [HarmonyPatch(typeof(Game), nameof(Game.InitNewGame))]
    public static class BattleBrotherQuickTestValidationPatch
    {
        public static void Postfix()
        {
            if (!TestMode.Enabled || Find.CurrentMap == null)
            {
                return;
            }

            List<Pawn> brothers = Find.CurrentMap.mapPawns.FreeColonists
                .Where(pawn => pawn.kindDef.defName.StartsWith("Local_BattleBrother_", StringComparison.Ordinal))
                .ToList();
            List<Pawn> wargs = Find.CurrentMap.mapPawns.AllPawnsSpawned
                .Where(pawn => pawn.kindDef.defName == "Warg" && pawn.Faction == Faction.OfPlayer)
                .ToList();
            List<Pawn> donkeys = Find.CurrentMap.mapPawns.AllPawnsSpawned
                .Where(pawn => pawn.kindDef.defName == "Donkey" && pawn.Faction == Faction.OfPlayer)
                .ToList();
            ThingDef bedrollDef = ThingDef.Named("Bedroll");
            int bedrolls = Find.CurrentMap.listerThings.ThingsOfDef(bedrollDef).Count
                + Find.CurrentMap.listerThings.AllThings.OfType<MinifiedThing>()
                    .Count(minified => minified.InnerThing?.def == bedrollDef);

            bool pawnsValid = brothers.Count == 5;
            foreach (Pawn pawn in brothers)
            {
                int major = pawn.skills.skills.Count(skill => skill.passion == Passion.Major);
                int minor = pawn.skills.skills.Count(skill => skill.passion == Passion.Minor);
                int traits = pawn.story.traits.allTraits.Count;
                int healthConditions = pawn.health.hediffSet.hediffs.Count;
                int humanRelations = pawn.relations.DirectRelations.Count(relation => relation.otherPawn?.RaceProps.Humanlike == true);
                bool valid = major == 2 && minor == 2 && traits == 3 && healthConditions == 0 && humanRelations == 0;
                pawnsValid &= valid;
                string apparel = string.Join(",", pawn.apparel.WornApparel.Select(item => item.def.defName));
                string requiredApparel = string.Join(",", pawn.kindDef.apparelRequired.Select(item => item.defName));
                Log.Message($"[战场兄弟测试] {pawn.kindDef.defName}: major={major}, minor={minor}, traits={traits}, hediffs={healthConditions}, humanRelations={humanRelations}, weapon={pawn.equipment.Primary?.def.defName ?? "none"}, apparel=[{apparel}], required=[{requiredApparel}], valid={valid}");
            }

            bool scenarioValid = pawnsValid && wargs.Count == 5 && donkeys.Count == 2 && bedrolls == 5;
            Log.Message($"[战场兄弟测试] brothers={brothers.Count}, wargs={wargs.Count}, donkeys={donkeys.Count}, bedrolls={bedrolls}, valid={scenarioValid}");
        }
    }

    [HarmonyPatch(typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn), new Type[] { typeof(PawnGenerationRequest) })]
    public static class BattleBrotherGenerationPatch
    {
        private sealed class Role
        {
            public readonly string[] MajorPassions;
            public readonly string[] MinorPassions;
            public readonly (string defName, int degree)[] Traits;
            public readonly Dictionary<string, int> Skills;

            public Role(string[] major, string[] minor, (string, int)[] traits, Dictionary<string, int> skills)
            {
                MajorPassions = major;
                MinorPassions = minor;
                Traits = traits;
                Skills = skills;
            }
        }

        private static readonly Dictionary<string, Role> Roles = new Dictionary<string, Role>
        {
            ["Local_BattleBrother_Commander"] = new Role(
                new[] { "Melee", "Social" }, new[] { "Shooting", "Animals" },
                new[] { ("Nerves", 2), ("FastLearner", 0), ("Kind", 0) },
                new Dictionary<string, int> { ["Melee"] = 15, ["Social"] = 12, ["Shooting"] = 9, ["Animals"] = 9, ["Intellectual"] = 8 }),
            ["Local_BattleBrother_Vanguard"] = new Role(
                new[] { "Melee", "Construction" }, new[] { "Mining", "Shooting" },
                new[] { ("Tough", 0), ("Nimble", 0), ("Brawler", 0) },
                new Dictionary<string, int> { ["Melee"] = 16, ["Construction"] = 11, ["Mining"] = 10, ["Shooting"] = 7, ["Plants"] = 7 }),
            ["Local_BattleBrother_Ranger"] = new Role(
                new[] { "Shooting", "Animals" }, new[] { "Plants", "Medicine" },
                new[] { ("SpeedOffset", 2), ("ShootingAccuracy", 1), ("NightOwl", 0) },
                new Dictionary<string, int> { ["Shooting"] = 16, ["Animals"] = 12, ["Plants"] = 10, ["Medicine"] = 8, ["Melee"] = 7 }),
            ["Local_BattleBrother_Smith"] = new Role(
                new[] { "Crafting", "Construction" }, new[] { "Mining", "Melee" },
                new[] { ("Industriousness", 2), ("FastLearner", 0), ("Undergrounder", 0) },
                new Dictionary<string, int> { ["Crafting"] = 15, ["Construction"] = 13, ["Mining"] = 10, ["Melee"] = 10, ["Intellectual"] = 8 }),
            ["Local_BattleBrother_Medic"] = new Role(
                new[] { "Medicine", "Intellectual" }, new[] { "Shooting", "Social" },
                new[] { ("NaturalMood", 2), ("Nerves", 2), ("Kind", 0) },
                new Dictionary<string, int> { ["Medicine"] = 15, ["Intellectual"] = 12, ["Shooting"] = 10, ["Social"] = 9, ["Plants"] = 8 })
        };

        private static readonly Dictionary<string, NameTriple> RoleNames = new Dictionary<string, NameTriple>
        {
            ["Local_BattleBrother_Commander"] = new NameTriple("艾尔文", "艾尔文·团长", "史密斯"),
            ["Local_BattleBrother_Vanguard"] = new NameTriple("格斯", "格斯·前锋", "百夫长"),
            ["Local_BattleBrother_Ranger"] = new NameTriple("艾希", "艾希·游骑", "弗雷尔卓德"),
            ["Local_BattleBrother_Smith"] = new NameTriple("安德烈", "安德烈·军械匠", "阿斯托拉"),
            ["Local_BattleBrother_Medic"] = new NameTriple("乔巴", "乔巴·军医", "托尼托尼")
        };

        public static void Prefix(ref PawnGenerationRequest request)
        {
            if (request.KindDef == null || !Roles.ContainsKey(request.KindDef.defName))
            {
                return;
            }

            request.ForceGenerateNewPawn = true;
            request.CanGeneratePawnRelations = false;
            request.ColonistRelationChanceFactor = 0f;
            request.AllowPregnant = false;
            request.AllowAddictions = false;
            request.ForceNoBackstory = true;
            request.MinimumAgeTraits = 3;
            request.MaximumAgeTraits = 3;
        }

        public static void Postfix(PawnGenerationRequest request, Pawn __result)
        {
            if (__result == null || request.KindDef == null || !Roles.TryGetValue(request.KindDef.defName, out Role role))
            {
                return;
            }

            ApplyTraits(__result, role);
            ApplySkillsAndPassions(__result, role);
            RemoveGeneratedHealthConditions(__result);
            __result.Name = RoleNames[request.KindDef.defName];
        }

        private static void ApplyTraits(Pawn pawn, Role role)
        {
            if (pawn.story?.traits == null)
            {
                return;
            }

            for (int i = pawn.story.traits.allTraits.Count - 1; i >= 0; i--)
            {
                pawn.story.traits.RemoveTrait(pawn.story.traits.allTraits[i], true);
            }

            foreach ((string defName, int degree) in role.Traits)
            {
                TraitDef traitDef = DefDatabase<TraitDef>.GetNamed(defName);
                pawn.story.traits.GainTrait(new Trait(traitDef, degree, true));
            }
        }

        private static void ApplySkillsAndPassions(Pawn pawn, Role role)
        {
            if (pawn.skills == null)
            {
                return;
            }

            foreach (SkillDef skillDef in DefDatabase<SkillDef>.AllDefsListForReading)
            {
                SkillRecord record = pawn.skills.GetSkill(skillDef);
                record.Level = 6;
                record.passion = Passion.None;
            }

            foreach (KeyValuePair<string, int> pair in role.Skills)
            {
                pawn.skills.GetSkill(DefDatabase<SkillDef>.GetNamed(pair.Key)).Level = pair.Value;
            }

            foreach (string skillName in role.MinorPassions)
            {
                pawn.skills.GetSkill(DefDatabase<SkillDef>.GetNamed(skillName)).passion = Passion.Minor;
            }

            foreach (string skillName in role.MajorPassions)
            {
                pawn.skills.GetSkill(DefDatabase<SkillDef>.GetNamed(skillName)).passion = Passion.Major;
            }
        }

        private static void RemoveGeneratedHealthConditions(Pawn pawn)
        {
            if (pawn.health?.hediffSet?.hediffs == null)
            {
                return;
            }

            for (int i = pawn.health.hediffSet.hediffs.Count - 1; i >= 0; i--)
            {
                pawn.health.RemoveHediff(pawn.health.hediffSet.hediffs[i]);
            }
        }
    }
}
