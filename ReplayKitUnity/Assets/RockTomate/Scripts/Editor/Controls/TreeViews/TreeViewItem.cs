using UnityEditor.IMGUI.Controls;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    internal class TreeViewItem<T> : TreeViewItem 
        where T : TreeElement
    {
        public T Data;

        public TreeViewItem(int id, int depth, string displayName, T data)
            : base(id, depth, displayName)
        {
            Data = data;
        }
    }
}