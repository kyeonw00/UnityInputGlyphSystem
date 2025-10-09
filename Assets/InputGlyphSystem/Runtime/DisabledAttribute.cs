using System;
using UnityEngine;

namespace InputGlyphSystem
{
    [AttributeUsage(AttributeTargets.Field)]
    public class DisabledAttribute : PropertyAttribute
    {
        public DisabledAttribute() { }
    }
}