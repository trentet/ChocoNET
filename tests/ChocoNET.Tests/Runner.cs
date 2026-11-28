// trace: TC-CN-10
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ChocoNET.Tests
{
    // One test case: its id and a check that returns the list of what failed (empty when it passes).
    public sealed class TestCase
    {
        public string Id;
        public Func<Lib, List<string>> Check;
        public TestCase(string id, Func<Lib, List<string>> check) { Id = id; Check = check; }
    }

    // The library under test, loaded by path, and the vendor switch list.
    public sealed class Lib
    {
        public Assembly Asm;
        public string[] VendorLines;
        public Type T(string fullName) => Asm.GetType(fullName, false);
        public static object New(Type t, params object[] args) =>
            Activator.CreateInstance(t, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, args, null);
        public static object Get(object o, string name)
        {
            for (var t = o.GetType(); t != null; t = t.BaseType)
            {
                var p = t.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                if (p != null) return p.GetValue(o);
            }
            throw new MissingMemberException(o.GetType().FullName, name);
        }
    }

    public static class Runner
    {
        public static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-check") return SelfCheck();
            if (args.Length < 1)
            {
                Console.WriteLine("usage: ChocoNET.Tests <path to ChocoNET.dll> | --self-check");
                return 2;
            }
            var dll = Path.GetFullPath(args[0]);
            var lib = new Lib
            {
                Asm = Assembly.LoadFrom(dll),
                VendorLines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "choco-upgrade-switches.txt"))
                    .Where(l => l.Length > 0 && !l.StartsWith("#")).ToArray(),
            };
            Console.WriteLine(Versions(dll));
            return RunAll(All(), lib, Console.Out);
        }

        public static List<TestCase> All() => new List<TestCase>
        {
            new TestCase("TC-CN-01", ProgramModelTests.ChocoProgram),
            new TestCase("TC-CN-02", UpgradeCommandTests.PackagesAndSwitch),
            new TestCase("TC-CN-03", UpgradeCommandTests.AllPackages),
            new TestCase("TC-CN-04", SwitchTests.EverySwitchIsDocumented),
            new TestCase("TC-CN-05", SwitchTests.ValueAfterEquals),
            new TestCase("TC-CN-06", SwitchListTests.OneTypePerEntry),
            new TestCase("TC-CN-07", SwitchListTests.DescriptionLookup),
            new TestCase("TC-CN-08", PlaceholderCommandTests.OtherCommandsAreEmpty),
            new TestCase("TC-CN-09", AssemblyTests.LibraryIdentity),
        };

        // Runs every case, prints PASS or FAIL with each failure, returns 1 when any case fails.
        public static int RunAll(List<TestCase> cases, Lib lib, TextWriter output)
        {
            int failed = 0;
            foreach (var tc in cases)
            {
                List<string> problems;
                try { problems = tc.Check(lib); }
                catch (Exception e) { problems = new List<string> { "threw " + (e.InnerException ?? e).GetType().Name + ": " + (e.InnerException ?? e).Message }; }
                if (problems.Count == 0) { output.WriteLine("PASS " + tc.Id); continue; }
                failed++;
                output.WriteLine("FAIL " + tc.Id + " (" + problems.Count + ")");
                foreach (var p in problems) output.WriteLine("  " + p);
            }
            output.WriteLine((failed == 0 ? "TESTS PASS" : "TESTS FAIL") + " cases=" + cases.Count + " failed=" + failed);
            return failed == 0 ? 0 : 1;
        }

        // The versions under test: ChocoNET.dll and CLITools.dll by SHA-256, and the runtime.
        public static string Versions(string dll)
        {
            string Hash(string path) => File.Exists(path)
                ? BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant()
                : "missing";
            var cli = Path.Combine(Path.GetDirectoryName(dll), "CLITools.dll");
            return "VERSIONS ChocoNET.dll=" + Hash(dll) + " CLITools.dll=" + Hash(cli) + " runtime=" + RuntimeInformation.FrameworkDescription
                + " os=" + RuntimeInformation.OSDescription;
        }

        // TC-CN-10: a passing and a failing case give PASS, FAIL and exit 1; the versions line names both files.
        static int SelfCheck()
        {
            var w = new StringWriter();
            int rc = RunAll(new List<TestCase>
            {
                new TestCase("PROBE-PASS", _ => new List<string>()),
                new TestCase("PROBE-FAIL", _ => new List<string> { "expected failure" }),
                new TestCase("PROBE-THROW", _ => throw new InvalidOperationException("boom")),
            }, new Lib(), w);
            var text = w.ToString();
            var v = Versions(Path.Combine(AppContext.BaseDirectory, "ChocoNET.Tests.dll"));
            var problems = new List<string>();
            if (rc != 1) problems.Add("exit code " + rc + ", expected 1");
            if (!text.Contains("PASS PROBE-PASS")) problems.Add("no PASS line");
            if (!text.Contains("FAIL PROBE-FAIL (1)") || !text.Contains("  expected failure")) problems.Add("no FAIL line with its failure");
            if (!text.Contains("FAIL PROBE-THROW (1)") || !text.Contains("InvalidOperationException: boom")) problems.Add("a throwing case is not a failure");
            if (!text.Contains("TESTS FAIL cases=3 failed=2")) problems.Add("no summary line");
            if (!v.StartsWith("VERSIONS ChocoNET.dll=") || !v.Contains(" CLITools.dll=") || !v.Contains(" runtime=")) problems.Add("versions line incomplete: " + v);
            Console.WriteLine(problems.Count == 0 ? "PASS TC-CN-10" : "FAIL TC-CN-10 (" + problems.Count + ")");
            foreach (var p in problems) Console.WriteLine("  " + p);
            return problems.Count == 0 ? 0 : 1;
        }
    }
}
