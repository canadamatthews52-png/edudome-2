using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DecompileTools
{
    public static class ModdingHelper
    {
        public static bool IsCurrentMode(string modeName)
        {
            return PlayerPrefs.GetString("modeType") == modeName;
        }
        public static bool IsNotCurrentMode(string modeName)
        {
            return PlayerPrefs.GetString("modeType") != modeName;
        }
    }
}