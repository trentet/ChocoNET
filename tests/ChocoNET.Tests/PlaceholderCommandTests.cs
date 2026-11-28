// trace: TC-CN-08
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ChocoNET.Tests
{
    public static class PlaceholderCommandTests
    {
        // TC-CN-08: each other choco command has its own type in ChocoNET.Commands, and each is empty.
        public static List<string> OtherCommandsAreEmpty(Lib lib)
        {
            var p = new List<string>();
            var types = lib.Asm.GetTypes().Where(t => t.Namespace == "ChocoNET.Commands" && t.Name.EndsWith("Command")).ToList();
            if (types.Count == 0) p.Add("no command types in ChocoNET.Commands");
            var flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            foreach (var t in types)
            {
                var members = t.GetMembers(flags).Where(m => !(m is ConstructorInfo c && c.GetParameters().Length == 0)).ToList();
                if (members.Count > 0) p.Add(t.Name + " is not empty: " + string.Join(", ", members.Select(m => m.Name)));
            }
            return p;
        }
    }
}
