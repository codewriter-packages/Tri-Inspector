using TriInspector.VisualElements;
using TriInspectorUnityInternalBridge;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace TriInspector.Drawers
{
    [RegisterTriValueDrawer(TriDrawerOrder.Inspector, ApplyOnArrayElement = false)]
    public class UnityDecoratorsDrawer : TriValueDrawer<object>
    {
        private const string ContainerClassName = "unity-decorator-drawers-container";

        public override VisualElement CreateVisualElement(TriValue<object> propertyValue, VisualElement next)
        {
            var property = propertyValue.Property;

            if (property.IsRootProperty || !property.TryGetSerializedProperty(out var serializedProperty))
            {
                return next;
            }

            var decorators = ScriptAttributeUtilityProxy.GetHandler(serializedProperty).decoratorDrawers;

            if (decorators == null || decorators.Count == 0 || IsDrawnByUnity(next, property))
            {
                return next;
            }

            var container = new VisualElement();
            container.AddToClassList(ContainerClassName);

            foreach (var decorator in decorators)
            {
                container.Add(decorator.CreatePropertyGUI() ?? CreateImguiElement(decorator));
            }

            var root = new VisualElement();
            root.Add(container);
            root.Add(next);

            return root;
        }

        private static bool IsDrawnByUnity(VisualElement element, TriProperty property)
        {
            if (element is TriBuiltInPropertyVisualElement builtIn && builtIn.Property == property)
            {
                return true;
            }

            return element.Query<TriBuiltInPropertyVisualElement>()
                .Where(it => it.Property == property)
                .First() != null;
        }

        private static VisualElement CreateImguiElement(DecoratorDrawer decorator)
        {
            var element = new IMGUIContainer();

            element.onGUIHandler = () =>
            {
                var height = decorator.GetHeight();
                var width = element.contentRect.width;

                if (float.IsNaN(width))
                {
                    width = 0f;
                }

                decorator.OnGUI(new Rect(0f, 0f, width, height));
                element.style.height = height;
            };
            element.style.height = decorator.GetHeight();

            return element;
        }
    }
}
