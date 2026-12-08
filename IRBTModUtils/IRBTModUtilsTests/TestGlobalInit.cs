using HBS.Logging;
using IRBTModUtilsTests.TestShadows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using ModTek.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static BattleTech.Save.Core.ThreadedSaveManagerRequest;

namespace IRBTModUtilsTests
{
    [TestClass]
    public static class TestGlobalInit
    {
        [AssemblyInitialize]
        public static void TestInitialize(TestContext testContext)
        {
            IRBTModUtils.Mod.Config = new IRBTModUtils.ModConfig();
            IRBTModUtils.Mod.Config.Init();
        }

        [AssemblyCleanup]
        public static void TearDown()
        {

        }
    }
}
