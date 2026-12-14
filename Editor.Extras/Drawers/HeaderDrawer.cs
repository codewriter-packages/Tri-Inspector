using UnityEngine;
using UnityEngine.UIElements;

namespace TriInspector.Drawers
{
    [RegisterTriAttributeDrawer(TriDrawerOrder.Inspector)]
    public class HeaderDrawer : TriAttributeDrawer<HeaderAttribute>
    {
        public override VisualElement CreateVisualElement(TriProperty property, VisualElement next)
        {
            if (property.TryGetSerializedProperty(out _))
            {
                return next;
            }

            return new TriHeader(next, Attribute);
        }

        private class TriHeader : VisualElement
        {
            public TriHeader(VisualElement next, HeaderAttribute attribute)
            {
                var title = new Label(attribute.header)
                {
                    style =
                    {
                        marginTop = 13,
                        unityFontStyleAndWeight = FontStyle.Bold,
                    },
                };
                Add(title);
                Add(next);
            }
        }
    }
}