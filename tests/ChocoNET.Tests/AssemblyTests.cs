// trace: TC-CN-09
using System.Collections.Generic;
using System.Reflection;

namespace ChocoNET.Tests
{
    public static class AssemblyTests
    {
        // TC-CN-09: the built library's assembly is named ChocoNET and its title is ChocoNET.
        public static List<string> LibraryIdentity(Lib lib)
        {
            var p = new List<string>();
            var name = lib.Asm.GetName().Name;
            if (name != "ChocoNET") p.Add("assembly name is \"" + name + "\"");
            var title = lib.Asm.GetCustomAttribute<AssemblyTitleAttribute>()?.Title;
            if (title != "ChocoNET") p.Add("assembly title is \"" + title + "\"");
            return p;
        }
    }
}
