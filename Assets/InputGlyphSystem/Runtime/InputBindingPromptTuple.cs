using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputGlyphSystem
{
    [Serializable]
    public class InputBindingPromptTuple
    {
        public string displayName; // Prompt name for displaying
        
        public string bindingPath; // Key binding path
        
        public Sprite promptSprite; // Prompt sprite of binding
        
        public InputBindingPromptTuple() { }

        public InputBindingPromptTuple(InputBinding binding)
        {
            this.bindingPath = binding.isComposite ? binding.name : binding.path;
            this.displayName = binding.isComposite ? binding.action : binding.ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
        }

        public InputBindingPromptTuple(string bindingPath, string displayName)
        {
            this.bindingPath = bindingPath;
            this.displayName = displayName;
        }

        public class BindingPathComparer : IEqualityComparer<InputBindingPromptTuple>
        {
            public bool Equals(InputBindingPromptTuple a, InputBindingPromptTuple b)
            {
                if (a == null || b == null)
                    return a == b;

                return a.bindingPath == b.bindingPath;
            }

            public int GetHashCode(InputBindingPromptTuple obj)
            {
                return obj.bindingPath.GetHashCode();
            }
        }
    }
    
    [CustomPropertyDrawer(typeof(InputBindingPromptTuple))]
    public class InputBindingPromptTupleDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            
            var labelRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.LabelField(labelRect, label, EditorStyles.boldLabel);
            
            var displayNameProp = property.FindPropertyRelative("displayName");
            var displayNameRect = new Rect(position.x, labelRect.yMax + 4, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(displayNameRect, displayNameProp, new GUIContent(displayNameProp.displayName));
            
            var bindingPathProp = property.FindPropertyRelative("bindingPath");
            var bindingPathRect = new Rect(position.x, displayNameRect.yMax + 4, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(bindingPathRect, bindingPathProp, new GUIContent(bindingPathProp.displayName));
            
            var promptSpriteProp = property.FindPropertyRelative("promptSprite");
            var promptSpriteRect = new Rect(position.x, bindingPathRect.yMax + 4, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(promptSpriteRect, promptSpriteProp, new GUIContent(promptSpriteProp.displayName));
            
            EditorGUI.EndProperty();
        }
    
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return (EditorGUIUtility.singleLineHeight + 4) * 4;
        }
    }
}