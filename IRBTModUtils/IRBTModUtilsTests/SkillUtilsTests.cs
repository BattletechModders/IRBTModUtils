using BattleTech;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ModTek.Public;
using System.Collections.Generic;
using us.frostraptor.modUtils;

namespace IRBTModUtilsTests
{
    [TestClass]
    public class SkillUtilsTests
    {

        [TestMethod] 
        public void LegacyGetModifier_Base()
        {
            FactionValue factionValue = new()
            {
                Name = "1"
            };

            HumanDescriptionDef humanDescDef = new("-1", "Test", "FNAME", "LNAME", "CSIGN", Gender.Male, factionValue, 1, "foo", "")
            {
                factionValue = factionValue,
                factionID = "1"
            };

            // gun, pilot, guts, tactics
            PilotDef pilotDefHigh = new(humanDescDef, 10, 9, 8, 7, 0, 3, false, 0, "voice",
                [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotHigh = new(pilotDefHigh, "-1", false);

            Assert.AreEqual(5, SkillUtils.GetGunneryModifier(pilotHigh));
            Assert.AreEqual(4, SkillUtils.GetPilotingModifier(pilotHigh));
            Assert.AreEqual(4, SkillUtils.GetGutsModifier(pilotHigh));
            Assert.AreEqual(3, SkillUtils.GetTacticsModifier(pilotHigh));

            PilotDef pilotDefMed = new(humanDescDef, 7, 6, 5, 4, 0, 3, false, 0, "voice",
                [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotMed = new(pilotDefMed, "-1", false);

            Assert.AreEqual(3, SkillUtils.GetGunneryModifier(pilotMed));
            Assert.AreEqual(3, SkillUtils.GetPilotingModifier(pilotMed));
            Assert.AreEqual(2, SkillUtils.GetGutsModifier(pilotMed));
            Assert.AreEqual(2, SkillUtils.GetTacticsModifier(pilotMed));

            PilotDef pilotDefLog = new(humanDescDef, 4, 3, 2, 1, 0, 3, false, 0, "voice",
                [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotLow = new(pilotDefLog, "-1", false);

            Assert.AreEqual(2, SkillUtils.GetGunneryModifier(pilotLow));
            Assert.AreEqual(1, SkillUtils.GetPilotingModifier(pilotLow));
            Assert.AreEqual(1, SkillUtils.GetGutsModifier(pilotLow));
            Assert.AreEqual(0, SkillUtils.GetTacticsModifier(pilotLow));
        }

        [TestMethod]
        public void LegacyGetModifier_Abilities()
        {
            AbilityDef gutsDef8 = new()
            {
                Description = new BaseDescriptionDef("AbilityDefG8", "ABC", "DEF", "-1")
            };
            AbilityDef gutsDef5 = new()
            {
                Description = new BaseDescriptionDef("AbilityDefG5", "ABC", "DEF", "-1")
            };

            FactionValue factionValue = new()
            {
                Name = "1"
            };

            HumanDescriptionDef humanDescDef = new("-1", "Test", "FNAME", "LNAME", "CSIGN", Gender.Male, factionValue, 1, "foo", "")
            {
                factionValue = factionValue,
                factionID = "1"
            };

            // gun, pilot, guts, tactics
            PilotDef pilotDefHigh = new(humanDescDef, 10, 9, 8, 7, 0, 3, false, 0, "voice",
                [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotHigh = new(pilotDefHigh, "-1", false)
            {
                Abilities = [new Ability(gutsDef8), new Ability(gutsDef5)]
            };

            Assert.AreEqual(7, SkillUtils.GetGunneryModifier(pilotHigh));
            Assert.AreEqual(4, SkillUtils.GetPilotingModifier(pilotHigh));
            Assert.AreEqual(4, SkillUtils.GetGutsModifier(pilotHigh));
            Assert.AreEqual(3, SkillUtils.GetTacticsModifier(pilotHigh));

            PilotDef pilotDefMed = new(humanDescDef, 7, 6, 5, 4, 0, 3, false, 0, "voice",
                ["AbilityDefG5"], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotMed = new(pilotDefMed, "-1", false)
            {
                Abilities = []
            };

            pilotMed.Abilities.Add(new Ability(gutsDef5));

            Assert.AreEqual(4, SkillUtils.GetGunneryModifier(pilotMed));
            Assert.AreEqual(3, SkillUtils.GetPilotingModifier(pilotMed));
            Assert.AreEqual(2, SkillUtils.GetGutsModifier(pilotMed));
            Assert.AreEqual(2, SkillUtils.GetTacticsModifier(pilotMed));

            PilotDef pilotDefLog = new(humanDescDef, 4, 3, 2, 1, 0, 3, false, 0, "voice",
                [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotLow = new(pilotDefLog, "-1", false);

            Assert.AreEqual(2, SkillUtils.GetGunneryModifier(pilotLow));
            Assert.AreEqual(1, SkillUtils.GetPilotingModifier(pilotLow));
            Assert.AreEqual(1, SkillUtils.GetGutsModifier(pilotLow));
            Assert.AreEqual(0, SkillUtils.GetTacticsModifier(pilotLow));
        }

        [TestMethod]
        public void GetModifier_Abilities()
        {
            Dictionary<int, int> modifiersForSkill = new()
            {
                { 1, 5 }, { 2, 10 }, { 3, 15 }, { 4, 20 }, { 5, 25 }, { 6, 30 }, { 7, 35 }, { 8, 40 }, { 9, 45 }, { 10, 50 },
                { 11, 55 }, { 12, 60 }, { 13, 65 }, { 14, 70 }, { 15, 75 }, { 16, 80 }, { 17, 85 }, { 18, 90 }, { 19, 95 }, { 20, 100 },
            };
            float abilityMulti = 1.5f;

            AbilityDef gutsDef8 = new()
            {
                Description = new BaseDescriptionDef("AbilityDefG8", "ABC", "DEF", "-1")
            };
            AbilityDef gutsDef5 = new()
            {
                Description = new BaseDescriptionDef("AbilityDefG5", "ABC", "DEF", "-1")
            };

            FactionValue factionValue = new()
            {
                Name = "1"
            };

            HumanDescriptionDef humanDescDef = new("-1", "Test", "FNAME", "LNAME", "CSIGN", Gender.Male, factionValue, 1, "foo", "")
            {
                factionValue = factionValue,
                factionID = "1"
            };

            // gun, pilot, guts, tactics
            PilotDef pilotDefHigh = new(humanDescDef, 10, 9, 8, 7, 0, 3, false, 0, "voice", [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotHigh = new(pilotDefHigh, "-1", false)
            {
                Abilities = [new Ability(gutsDef8), new Ability(gutsDef5)]
            };

            Assert.AreEqual(53, 
                SkillUtils.GetModifier(pilotHigh, pilotHigh.Gunnery, modifiersForSkill, ["AbilityDefG5", "AbilityDefG8"], abilityMulti)
                );
            Assert.AreEqual(45,
                SkillUtils.GetModifier(pilotHigh, pilotHigh.Piloting, modifiersForSkill, ["AbilityDefP5", "AbilityDefP8"], abilityMulti)
                );
            Assert.AreEqual(40,
                SkillUtils.GetModifier(pilotHigh, pilotHigh.Guts, modifiersForSkill, ["AbilityDefGu5", "AbilityDefGu8"], abilityMulti)
                );
            Assert.AreEqual(35,
                SkillUtils.GetModifier(pilotHigh, pilotHigh.Tactics, modifiersForSkill, ["AbilityDefT5A", "AbilityDefT8A"], abilityMulti)
                );

            PilotDef pilotDefMed = new(humanDescDef, 7, 6, 5, 4, 0, 3, false, 0, "voice", ["AbilityDefG5"], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotMed = new(pilotDefMed, "-1", false)
            {
                Abilities = [new Ability(gutsDef5)]
            };

            Assert.AreEqual(37,
                SkillUtils.GetModifier(pilotMed, pilotMed.Gunnery, modifiersForSkill, ["AbilityDefG5", "AbilityDefG8"], abilityMulti)
                );
            Assert.AreEqual(30,
                SkillUtils.GetModifier(pilotMed, pilotMed.Piloting, modifiersForSkill, ["AbilityDefP5", "AbilityDefP8"], abilityMulti)
                );
            Assert.AreEqual(25,
                SkillUtils.GetModifier(pilotMed, pilotMed.Guts, modifiersForSkill, ["AbilityDefGu5", "AbilityDefGu8"], abilityMulti)
                );
            Assert.AreEqual(20,
                SkillUtils.GetModifier(pilotMed, pilotMed.Tactics, modifiersForSkill, ["AbilityDefT5A", "AbilityDefT8A"], abilityMulti)
                );

            PilotDef pilotDefLog = new(humanDescDef, 4, 3, 2, 1, 0, 3, false, 0, "voice", [], AIPersonality.Undefined, 0, 0, 0);
            Pilot pilotLow = new(pilotDefLog, "-1", false);

            Assert.AreEqual(20,
                SkillUtils.GetModifier(pilotLow, pilotLow.Gunnery, modifiersForSkill, ["AbilityDefG5", "AbilityDefG8"], abilityMulti)
                );
            Assert.AreEqual(15,
                SkillUtils.GetModifier(pilotLow, pilotLow.Piloting, modifiersForSkill, ["AbilityDefP5", "AbilityDefP8"], abilityMulti)
                );
            Assert.AreEqual(10,
                SkillUtils.GetModifier(pilotLow, pilotLow.Guts, modifiersForSkill, ["AbilityDefGu5", "AbilityDefGu8"], abilityMulti)
                );
            Assert.AreEqual(5,
                SkillUtils.GetModifier(pilotLow, pilotLow.Tactics, modifiersForSkill, ["AbilityDefT5A", "AbilityDefT8A"], abilityMulti)
                );
        }

    }

}

