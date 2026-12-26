using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace UnityEditor
{
    public class HackedScriptAttributeUtility
    {
        public class PropertyInfo
        {
            public Type Type;
            public FieldInfo Field;
            public PropertyAttribute[] PropertyAttributes;
        }

        // internal Unity API: FieldInfo GetFieldInfoFromProperty(SerializedProperty property, out Type type)
        private static readonly MethodInfo _getFieldInfo = typeof(EditorGUI).Assembly
            .GetType("UnityEditor.ScriptAttributeUtility", true)
            .GetMethod("GetFieldInfoFromProperty", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

        private static Dictionary<(int, string), PropertyInfo> _cachedPropertyData = new();

        public static PropertyInfo GetPropertyInfo(SerializedProperty property)
        {
            (int, string) key = GetPropertyKey(property);
            if (!_cachedPropertyData.TryGetValue(key, out PropertyInfo info))
            {
                info = new PropertyInfo();
                object[] args = { property, null };
                info.Field = (FieldInfo)_getFieldInfo.Invoke(null, args);
                info.Type = (Type)args[1];
                info.PropertyAttributes = GetFieldAttributes(info.Field);
                _cachedPropertyData.Add(key, info);
            }

            return info;
        }

        private static PropertyAttribute[] GetFieldAttributes(FieldInfo field)
        {
            if (field == null)
                return null;

            PropertyAttribute[] array = field.GetCustomAttributes<PropertyAttribute>(inherit: true).ToArray();
            Comparer<PropertyAttribute> comparer = Comparer<PropertyAttribute>
                .Create((PropertyAttribute p1, PropertyAttribute p2) => p1.order.CompareTo(p2.order));
            Array.Sort(array, comparer);

            return array;
        }

        private static (int, string) GetPropertyKey(SerializedProperty property)
        {
            UnityEngine.Object target = property.serializedObject.targetObject;
            return (target != null ? target.GetHashCode() : 0, property.propertyPath);
        }
    }
}
