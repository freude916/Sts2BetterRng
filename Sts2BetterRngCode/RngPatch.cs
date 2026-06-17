using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using HarmonyLib;
using MegaCrit.Sts2.Core.Random;

namespace Sts2BetterRng.Sts2BetterRngCode;

/// <summary>
/// Patches Rng constructor to improve seed mixing for sub-random queues.
/// Fixes correlation issues between different RNG streams.
/// </summary>
[HarmonyPatch(typeof(Rng), MethodType.Constructor, typeof(uint), typeof(string))]
public static class RngConstructorPatch
{
    /// <summary>
    /// Names that should bypass the improved mixing algorithm.
    /// </summary>
    private static readonly HashSet<string> BypassNames = [];

    /// <summary>
    /// Prefix that adjusts seed so the original constructor's (seed + hash) produces our mixed result.
    /// </summary>
    static bool Prefix(ref uint seed, string name)
    {
        if (BypassNames.Contains(name))
            return true;
        
        seed = MixSeed(seed, name);
        return true;
    }

    private static uint MixSeed(uint seed, string name)
    {
        var seedBytes = BitConverter.GetBytes(seed);
        var nameBytes = Encoding.UTF8.GetBytes(name);

        var sha = SHA256.Create();
        sha.TransformBlock(seedBytes, 0, seedBytes.Length, null, 0);
        sha.TransformFinalBlock(nameBytes, 0, nameBytes.Length);

        return BitConverter.ToUInt32(sha.Hash!, 0);
    }
}
