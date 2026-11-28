// trace: TC-CN-02, TC-CN-03
using System;
using System.Collections.Generic;

namespace ChocoNET.Tests
{
    public static class UpgradeCommandTests
    {
        // Builds an upgrade command for the packages with the switches, through the library's own types.
        static object Upgrade(Lib lib, string[] packages, params object[] switches)
        {
            var choco = Lib.New(lib.T("ChocoNET.Choco"));
            var switchType = lib.T("ChocoNET.Commands.Upgrade.UpgradeSwitch");
            var arr = Array.CreateInstance(switchType, switches.Length);
            for (int i = 0; i < switches.Length; i++) arr.SetValue(switches[i], i);
            var cmd = Lib.New(lib.T("ChocoNET.Commands.Upgrade.UpgradeCommand"), choco, arr);
            cmd.GetType().GetProperty("PackageNames").SetValue(cmd, new List<string>(packages));
            return cmd;
        }

        static List<string> Expect(object cmd, string expected)
        {
            var actual = cmd.ToString();
            return actual == expected ? new List<string>()
                : new List<string> { "output \"" + actual + "\", expected \"" + expected + "\" (vendor usage: choco upgrade <pkg|all> [<pkg2> <pkgN>] [<options/switches>])" };
        }

        // TC-CN-02: packages git and 7zip with the confirm switch output "choco upgrade git 7zip --confirm".
        public static List<string> PackagesAndSwitch(Lib lib)
        {
            var confirm = Lib.New(lib.T("ChocoNET.Commands.Upgrade.Switches.Confirm"));
            return Expect(Upgrade(lib, new[] { "git", "7zip" }, confirm), "choco upgrade git 7zip --confirm");
        }

        // TC-CN-03: all packages output "choco upgrade all".
        public static List<string> AllPackages(Lib lib) => Expect(Upgrade(lib, new[] { "all" }), "choco upgrade all");
    }
}
