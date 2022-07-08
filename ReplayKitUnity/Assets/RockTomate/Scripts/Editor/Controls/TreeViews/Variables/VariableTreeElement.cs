using System;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Extensions;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    [Serializable]
    public class VariableTreeElement : TreeElement
    {
        private BaseField _field;

        public BaseField Field
        {
            get { return _field; }
            set
            {
                _field = value;

                ReturnType = _field != null
                    ? _field.ReturnType.Name
                    : string.Empty;

                IsDynamic = _field != null && _field.IsDynamic();
            }
        }

        /// <summary>
        /// Name of the variable.
        /// </summary>
        public string FieldName
        {
            get
            {
                if (Field == null)
                    return "NULL";

                return Field.Name;
            }
            set
            {
                Field.Name = value;
                Name = value;
            }
        }

        /// <summary>
        /// Indicates whether this variable is root.
        /// </summary>
        public bool IsRoot { get; private set; }

        /// <summary>
        /// Whether this variable is dynamically resolved or not
        /// </summary>
        public bool IsDynamic { get; private set; }

        /// <summary>
        /// Gets the return type of this variable.
        /// </summary>
        public string ReturnType { get; private set; }

        /// <summary>
        /// Initializes a new instance of <see cref="VariableTreeElement"/>.
        /// </summary>
        /// <param name="id">Id of this Variable.</param>
        /// <param name="depth">Depth at which this field element will be indented in tree view list.</param>
        /// <param name="field">Field instance this <see cref="VariableTreeElement"/> will be based on.</param>
        /// <param name="isRoot">Indicates whether this field is root or not.</param>
        public VariableTreeElement(int id, int depth, BaseField field, bool isRoot)
            : base(field != null ? field.GetType().Name : "Root", depth, id)
        {
            Field = field;
            IsRoot = isRoot;
        }

        public static VariableTreeElement Root()
        {
            return new VariableTreeElement(0, -1, null, true);
        }
    }
}