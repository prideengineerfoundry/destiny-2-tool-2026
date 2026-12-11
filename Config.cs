using System;
using System.Collections.Generic;
using System.Linq;

namespace destiny2tool2026;

public static class BuildInfo
{
    public const string Version = "wmac-5761bd";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// d5m8-0158
