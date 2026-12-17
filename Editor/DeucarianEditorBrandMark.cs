using UnityEngine;
using UnityEngine.UIElements;

namespace Deucarian.Editor
{
    internal sealed class DeucarianEditorBrandMark : Image
    {
        internal DeucarianEditorBrandMark()
        {
            pickingMode = PickingMode.Ignore;
            scaleMode = ScaleMode.ScaleToFit;
            AddToClassList("dw-brand-mark");
            image = DeucarianEditorUIResources.LoadBrandMark();
            RegisterCallback<CustomStyleResolvedEvent>(_ => image = DeucarianEditorUIResources.LoadBrandMark());
        }
    }
}
