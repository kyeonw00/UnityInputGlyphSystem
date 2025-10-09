using System;
using UnityEngine;

namespace InputGlyphSystem
{
    /// <summary>
    /// Make a field to be disabled from Inspector.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class DisabledAttribute : PropertyAttribute
    {
        public DisabledAttribute() { }
    }
}