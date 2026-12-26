using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kott.Utilities.Tests
{
    public class ScriptAttributeUtilityTests
    {
        private class Target : ScriptableObject
        {
            [Tooltip("tip")]
            public int Field;
        }

        [Test]
        public void GetPropertyInfo_ReturnsFieldTypeAndAttributes()
        {
            Target target = ScriptableObject.CreateInstance<Target>();
            try
            {
                SerializedProperty property = new SerializedObject(target).FindProperty(nameof(Target.Field));
                HackedScriptAttributeUtility.PropertyInfo info = HackedScriptAttributeUtility.GetPropertyInfo(property);

                Assert.That(info.Field.Name, Is.EqualTo(nameof(Target.Field)));
                Assert.That(info.Type, Is.EqualTo(typeof(int)));
                Assert.That(info.PropertyAttributes, Has.Some.InstanceOf<TooltipAttribute>());
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }
    }
}
