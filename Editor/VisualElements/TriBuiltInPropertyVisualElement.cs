using UnityEditor;
using UnityEditor.UIElements;

namespace TriInspector.VisualElements
{
    public class TriBuiltInPropertyVisualElement : PropertyField
    {
        public TriBuiltInPropertyVisualElement(TriProperty property, SerializedProperty serializedProperty)
            : base(serializedProperty)
        {
            Property = property;

            this.AutoSyncLabelFromProperty(property);
            this.BindProperty(serializedProperty);
        }

        public TriProperty Property { get; }
    }
}