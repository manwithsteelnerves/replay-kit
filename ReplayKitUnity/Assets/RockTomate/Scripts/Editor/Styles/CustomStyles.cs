using System.Diagnostics;
using HardCodeLab.RockTomate.Editor.Helpers;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Styles
{
    public static class CustomStyles
    {
        private static GUIStyle _breakpointToggleStyle;

        private static GUIStyle _formulaToggleStyle;
        private static GUIStyle _centeredMiniLabelStyle;
        private static GUIStyle _descriptionTextDisabledStyle;
        private static GUIStyle _descriptionTextNeutralStyle;

        private static GUIStyle _normalListItem;
        private static GUIStyle _selectedListItem;
        private static GUIStyle _largeCenteredLabel;

        private static Texture2D _listItemBackground;
        private static Texture2D _selectedListItemBackground;
        private static GUIStyle _wordWrapMiniLabelStyle;
        private static GUIStyle _formulaTextFieldStyle;

        private static GUIStyle _errorMessageLabel;

        private static readonly Color DisabledStepLabelColor = new Color(0, 0, 0, 0.5f);
        private static readonly Color DisabledStepLabelColor_d = new Color(0.5f, 0.5f, 0.5f);

        private static GUIStyle _normalBackgroundListItem;
        private static GUIStyle _selectedBackgroundListItem;

        public static GUIStyle DescriptionTextNeutralStyle
        {
            get
            {
                if (_descriptionTextNeutralStyle == null)
                {
                    _descriptionTextNeutralStyle = new GUIStyle(EditorStyles.label);
                    _descriptionTextNeutralStyle.fontStyle = FontStyle.Italic;
                }

                return _descriptionTextNeutralStyle;
            }
        }

        public static GUIStyle DescriptionTextDisabledStyle
        {
            get
            {
                if (_descriptionTextDisabledStyle == null)
                {
                    _descriptionTextDisabledStyle = new GUIStyle(EditorStyles.label);
                    _descriptionTextDisabledStyle.fontStyle = FontStyle.Italic;
                    _descriptionTextDisabledStyle.normal.textColor = EditorGUIUtility.isProSkin
                        ? DisabledStepLabelColor_d
                        : DisabledStepLabelColor;
                }

                return _descriptionTextDisabledStyle;
            }
        }

        public static GUIStyle ErrorMessageLabel
        {
            get
            {
                if (_errorMessageLabel == null)
                {
                    _errorMessageLabel = new GUIStyle(EditorStyles.miniLabel)
                    {
                        alignment = TextAnchor.MiddleRight,
                        normal =
                        {
                            textColor = new Color(0.7843137F, 0, 0)
                        }
                    };
                }

                return _errorMessageLabel;
            }
        }

        public static GUIStyle CenteredMiniLabelStyle
        {
            get
            {
                if (_centeredMiniLabelStyle == null)
                {
                    _centeredMiniLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        normal =
                        {
                            textColor = Color.black
                        }
                    };
                }

                return _centeredMiniLabelStyle;
            }
        }

        public static GUIStyle FormulaTextFieldStyle
        {
            get
            {
                if (_formulaTextFieldStyle == null)
                {
                    _formulaTextFieldStyle = new GUIStyle(EditorStyles.textField)
                    {
                        onNormal = GUI.skin.box.onNormal,
                        normal = GUI.skin.box.normal,
                    };

                    if (EditorGUIUtility.isProSkin)
                    {
                        var targetColor = _formulaTextFieldStyle.focused.textColor;
                        _formulaTextFieldStyle.onNormal.textColor = targetColor;
                        _formulaTextFieldStyle.normal.textColor = targetColor;
                    }
                }

                return _formulaTextFieldStyle;
            }
        }

        public static GUIStyle FormulaToggleStyle
        {
            get
            {
                if (_formulaToggleStyle == null)
                {
                    var icoFormulaEnabledIcon = EditorGUIUtility.isProSkin
                        ? CustomIcons.Get("ico_formula_enabled_d")
                        : CustomIcons.Get("ico_formula_enabled");

                    var icoFormulaDisabledIcon = EditorGUIUtility.isProSkin
                        ? CustomIcons.Get("ico_formula_disabled_d")
                        : CustomIcons.Get("ico_formula_disabled");

                    _formulaToggleStyle = new GUIStyle
                    {
                        onActive = {background = icoFormulaEnabledIcon},
                        onNormal = {background = icoFormulaEnabledIcon},
                        onFocused = {background = icoFormulaEnabledIcon},

                        normal = {background = icoFormulaDisabledIcon},
                        focused = {background = icoFormulaDisabledIcon},
                        active = {background = icoFormulaDisabledIcon},
                    };
                }

                return _formulaToggleStyle;
            }
        }

        public static GUIStyle BreakpointToggleStyle
        {
            get
            {
                if (_breakpointToggleStyle == null)
                {
                    _breakpointToggleStyle = new GUIStyle(EditorStyles.toggle)
                    {
                        onActive = {background = null},
                        onFocused = {background = null},
                        onNormal = {background = CustomIcons.Get("ico_breakpoint")},
                        normal = {background = null},
                        focused = {background = null},
                        active = {background = null},
                    };
                }

                return _breakpointToggleStyle;
            }
        }

        public static GUIStyle LargeCenteredLabel
        {
            get
            {
                if (_largeCenteredLabel == null)
                {
                    _largeCenteredLabel = new GUIStyle(EditorStyles.largeLabel)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        padding = new RectOffset(1, 1, 1, 1)
                    };
                }

                return _largeCenteredLabel;
            }
        }

        public static GUIStyle WordWrapMiniLabelStyle
        {
            get
            {
                if (_wordWrapMiniLabelStyle == null)
                {
                    _wordWrapMiniLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                    {
                        wordWrap = true
                    };
                }

                return _wordWrapMiniLabelStyle;
            }
        }

        /// <summary>
        /// Selected List Item
        /// </summary>
        /// <value>
        /// GUIStyle for this style
        /// </value>
        private static GUIStyle SelectedListItem
        {
            get
            {
                if (_selectedListItem == null)
                {
                    _selectedListItem = new GUIStyle
                    {
                        alignment = TextAnchor.MiddleLeft,
                        margin = new RectOffset(0, 0, 0, 0),
                        padding = new RectOffset(5, 0, 0, 0),
                        normal =
                        {
                            background = SelectedListItemBackground,
                            textColor = Color.white
                        }
                    };
                }

                if (_selectedListItem.normal.background == null)
                    _selectedListItem.normal.background = SelectedListItemBackground;

                return _selectedListItem;
            }
        }

        private static GUIStyle NormalListItem
        {
            get
            {
                if (_normalListItem == null)
                {
                    _normalListItem = new GUIStyle
                    {
                        alignment = TextAnchor.MiddleLeft,
                        margin = new RectOffset(0, 0, 0, 0),
                        padding = new RectOffset(5, 0, 0, 0),
                        normal =
                        {
                            background = ListItemBackground,
                            textColor = EditorGUIUtility.isProSkin
                                ? new Color(0.85f, 0.85f, 0.85f)
                                : Color.black
                        }
                    };
                }

                if (_normalListItem.normal.background == null)
                    _normalListItem.normal.background = ListItemBackground;

                return _normalListItem;
            }
        }

        private static GUIStyle NormalBackgroundListItem
        {
            get
            {
                if (_normalBackgroundListItem == null)
                {
                    _normalBackgroundListItem = new GUIStyle
                    {
                        alignment = TextAnchor.MiddleLeft,
                        margin = new RectOffset(0, 0, 0, 0),
                        padding = new RectOffset(0, 0, 0, 0),
                        normal =
                        {
                            background = ListItemBackground,
                            textColor = EditorGUIUtility.isProSkin
                                ? new Color(0.85f, 0.85f, 0.85f)
                                : Color.black
                        }
                    };
                }

                if (_normalBackgroundListItem.normal.background == null)
                    _normalBackgroundListItem.normal.background = ListItemBackground;

                return _normalBackgroundListItem;
            }
        }

        private static GUIStyle SelectedBackgroundListItem
        {
            get
            {
                if (_selectedBackgroundListItem == null)
                {
                    _selectedBackgroundListItem = new GUIStyle(GUI.skin.button)
                    {
                        alignment = TextAnchor.MiddleLeft,
                        margin = new RectOffset(0, 0, 0, 0),
                        padding = new RectOffset(0, 0, 0, 0),
                        normal =
                        {
                            background = SelectedListItemBackground,
                            textColor = Color.white
                        }
                    };
                }

                if (_selectedBackgroundListItem.normal.background == null)
                    _selectedBackgroundListItem.normal.background = SelectedListItemBackground;

                return _selectedBackgroundListItem;
            }
        }

        /// <summary>
        /// Gets the list ItemPrefab style.
        /// </summary>
        /// <param name="useSelectedStyle">If true, selected list ItemPrefab will be used.</param>
        /// <returns>Evaluated GUIStyle</returns>
        public static GUIStyle GetButtonListItemStyle(bool useSelectedStyle)
        {
            return useSelectedStyle
                ? SelectedListItem
                : NormalListItem;
        }

        public static GUIStyle GetBackgroundListItemStyle(bool useSelectedStyle)
        {
            return useSelectedStyle
                ? SelectedBackgroundListItem
                : NormalBackgroundListItem;
        }

        public static Texture2D ListItemBackground
        {
            get
            {
                if (_listItemBackground == null)
                {
                    _listItemBackground = new Texture2D(1, 1);
                    _listItemBackground.SetPixel(0, 0, Color.clear);
                    _listItemBackground.Apply();
                }

                return _listItemBackground;
            }
        }

        public static Texture2D SelectedListItemBackground
        {
            get
            {
                if (_selectedListItemBackground == null)
                    _selectedListItemBackground = EditorUtils.CreateColor(new Color(0.2431373F, 0.4901961F, 0.9058824F));

                return _selectedListItemBackground;
            }
        }
    }
}