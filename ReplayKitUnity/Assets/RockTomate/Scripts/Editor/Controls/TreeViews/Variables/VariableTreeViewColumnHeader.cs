using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Editor.Enums;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class VariableTreeViewColumnHeader : MultiColumnHeader
    {
        /// <inheritdoc />
        public VariableTreeViewColumnHeader(MultiColumnHeaderState state)
            : base(state)
        {
        }

        public void ToggleColumnVisibility(VariableTreeViewColumn hiddenColumn, bool resizeToFit = false)
        {
            ToggleColumnVisibility(new[] {hiddenColumn}, resizeToFit);
        }

        public void ToggleColumnVisibility(VariableTreeViewColumn[] hiddenColumns, bool resizeToFit = false)
        {
            foreach (var column in hiddenColumns)
            {
                ToggleVisibility((int)column);
            }

            if (resizeToFit)
                ResizeToFit();
        }
    }
}