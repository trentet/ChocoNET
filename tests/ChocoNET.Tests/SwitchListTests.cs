// trace: TC-CN-06, TC-CN-07
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace ChocoNET.Tests
{
    public static class SwitchListTests
    {
        static Type Options(Lib lib) => lib.T("ChocoNET.Commands.Upgrade.UpgradeCommand+SwitchOptions");

        // TC-CN-06: every switch list entry has a description, no two repeat, and every entry has exactly one switch type.
        public static List<string> OneTypePerEntry(Lib lib)
        {
            var p = new List<string>();
            var opts = Options(lib);
            var seen = new Dictionary<string, string>();
            foreach (var name in Enum.GetNames(opts))
            {
                var d = opts.GetField(name).GetCustomAttribute<DescriptionAttribute>()?.Description;
                if (string.IsNullOrEmpty(d)) { p.Add(name + " has no description"); continue; }
                if (seen.TryGetValue(d, out var other)) p.Add(name + " repeats the description of " + other);
                else seen[d] = name;
            }
            var byEntry = SwitchTests.AllSwitches(lib)
                .GroupBy(s => Lib.Get(s.value, "SwitchOption").ToString())
                .ToDictionary(g => g.Key, g => g.Select(s => s.type.Name).ToList());
            foreach (var name in Enum.GetNames(opts))
            {
                if (!byEntry.TryGetValue(name, out var types)) p.Add(name + " has no switch type");
                else if (types.Count > 1) p.Add(name + " has " + types.Count + " switch types: " + string.Join(", ", types));
            }
            return p;
        }

        // TC-CN-07: the description lookup returns an entry's description, and nothing for a value that is not a list entry.
        public static List<string> DescriptionLookup(Lib lib)
        {
            var p = new List<string>();
            var ext = lib.T("ChocoNET.Extensions.EnumExtensions");
            var m = ext.GetMethod("GetDescription", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            var opts = Options(lib);
            var debug = Enum.Parse(opts, "DEBUG");
            var got = m.MakeGenericMethod(opts).Invoke(null, new[] { debug }) as string;
            if (got != "debug") p.Add("DEBUG gives \"" + got + "\", expected \"debug\"");
            var number = m.MakeGenericMethod(typeof(int)).Invoke(null, new object[] { 5 });
            if (number != null) p.Add("an int gives \"" + number + "\", expected nothing");
            var day = m.MakeGenericMethod(typeof(DayOfWeek)).Invoke(null, new object[] { DayOfWeek.Monday });
            if (day != null) p.Add("an enum value with no description gives \"" + day + "\", expected nothing");
            return p;
        }
    }
}
