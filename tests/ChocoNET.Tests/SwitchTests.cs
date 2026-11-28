// trace: TC-CN-04, TC-CN-05
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ChocoNET.Tests
{
    public static class SwitchTests
    {
        // Every concrete upgrade switch type, built through its first public constructor with sample values.
        public static IEnumerable<(Type type, object value)> AllSwitches(Lib lib)
        {
            var baseType = lib.T("ChocoNET.Commands.Upgrade.UpgradeSwitch");
            foreach (var t in lib.Asm.GetTypes().Where(t => !t.IsAbstract && t != baseType && baseType.IsAssignableFrom(t)).OrderBy(t => t.Name))
            {
                var ctor = t.GetConstructors(BindingFlags.Public | BindingFlags.Instance).OrderBy(c => c.GetParameters().Length).First();
                var args = ctor.GetParameters().Select(Sample).ToArray();
                yield return (t, ctor.Invoke(args));
            }
        }

        static object Sample(ParameterInfo p)
        {
            var t = p.ParameterType;
            if (t == typeof(string)) return "x";
            if (t == typeof(int)) return 1;
            if (t == typeof(string[])) return new[] { "x" };
            if (t == typeof(List<string>)) return new List<string> { "x" };
            if (t.IsEnum) return Enum.GetValues(t).GetValue(0);
            throw new NotSupportedException(p.Member.DeclaringType.Name + " parameter " + p.Name + " of type " + t.Name);
        }

        // The switch names the vendor page lists ("--proxy=VALUE" gives "--proxy").
        public static HashSet<string> VendorNames(Lib lib) => new HashSet<string>(lib.VendorLines
            .SelectMany(l => l.Split(new[] { ", " }, StringSplitOptions.None))
            .Select(s => s.Trim())
            .Select(s => s.EndsWith("=VALUE") ? s.Substring(0, s.Length - "=VALUE".Length) : s));

        // TC-CN-04: every switch type's output names a switch listed on the vendor page.
        public static List<string> EverySwitchIsDocumented(Lib lib)
        {
            var names = VendorNames(lib);
            var p = new List<string>();
            foreach (var (type, value) in AllSwitches(lib))
            {
                var text = value.ToString();
                var name = text.Split('=')[0];
                if (!names.Contains(name)) p.Add(type.Name + " outputs \"" + text + "\"; \"" + name + "\" is not a switch on the vendor page");
            }
            return p;
        }

        // TC-CN-05: Proxy("http://proxy:8080") outputs "--proxy=http://proxy:8080".
        public static List<string> ValueAfterEquals(Lib lib)
        {
            var proxy = Lib.New(lib.T("ChocoNET.Commands.Upgrade.Switches.Proxy"), "http://proxy:8080");
            var text = proxy.ToString();
            return text == "--proxy=http://proxy:8080" ? new List<string>()
                : new List<string> { "Proxy outputs \"" + text + "\", expected \"--proxy=http://proxy:8080\" (vendor: --proxy=VALUE)" };
        }
    }
}
