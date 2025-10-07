using System;
using UnityEngine;

namespace InputGlyphSystem
{
    [System.AttributeUsage(AttributeTargets.Field)]
    public class DisabledAttribute : PropertyAttribute
    {
        public DisabledAttribute() { }
    }
}