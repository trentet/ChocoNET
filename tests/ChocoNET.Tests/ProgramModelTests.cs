// trace: TC-CN-01
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ChocoNET.Tests
{
    public static class ProgramModelTests
    {
        // TC-CN-01: the choco type is public with a public parameterless constructor; its object is named
        // "choco" and its commands hold one upgrade command named "upgrade".
        public static List<string> ChocoProgram(Lib lib)
        {
            var p = new List<string>();
            var choco = lib.T("ChocoNET.Choco");
            if (choco == null) { p.Add("no type ChocoNET.Choco"); return p; }
            if (!choco.IsPublic) p.Add("ChocoNET.Choco is not public, so a program using the library cannot use it");
            if (choco.GetConstructor(BindingFlags.Public | BindingFlags.Instance, null, new System.Type[0], null) == null)
                p.Add("ChocoNET.Choco has no public parameterless constructor");
            var o = Lib.New(choco);
            var name = Lib.Get(o, "FriendlyName") as string;
            if (name != "choco") p.Add("FriendlyName is \"" + name + "\", expected \"choco\"");
            var commands = (Lib.Get(o, "Commands") as IEnumerable)?.Cast<object>().ToList() ?? new List<object>();
            if (commands.Count != 1) p.Add("Commands holds " + commands.Count + " commands, expected 1");
            var upgrade = commands.FirstOrDefault(c => c.GetType().FullName == "ChocoNET.Commands.Upgrade.UpgradeCommand");
            if (upgrade == null) p.Add("Commands holds no ChocoNET.Commands.Upgrade.UpgradeCommand");
            else if (Lib.Get(upgrade, "Name") as string != "upgrade") p.Add("the upgrade command is named \"" + Lib.Get(upgrade, "Name") + "\"");
            return p;
        }
    }
}
