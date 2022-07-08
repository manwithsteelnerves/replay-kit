// MIT License

// Copyright (c) 2019 Elmar Talibzade
// Copyright (c) 2018 Marijn Zwemmer

// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:

// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.

// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    [Serializable]
    public class AutocompleteSearchField
    {
        private static class Styles
        {
            public const float ResultHeight = 20f;
            public const float ResultsBorderWidth = 2f;
            public const float ResultsMargin = 15f;
            public const float ResultsLabelOffset = 2f;

            public static readonly GUIStyle EntryEven;
            public static readonly GUIStyle EntryOdd;
            public static readonly GUIStyle LabelStyle;
            public static readonly GUIStyle ResultsBorderStyle;

            static Styles()
            {
                EntryOdd = new GUIStyle("CN EntryBackOdd");
                EntryEven = new GUIStyle("CN EntryBackEven");
                ResultsBorderStyle = new GUIStyle("hostview");

                LabelStyle = new GUIStyle(EditorStyles.label)
                {
                    alignment = TextAnchor.MiddleLeft,
                    richText = true
                };
            }
        }

        public Action<string> OnInputChanged;
        public Action<string> OnConfirm;
        public string SearchString;
        public int MaxResults = 15;

        [SerializeField]
        private List<string> _results = new List<string>();

        [SerializeField]
        private int _selectedIndex = -1;

        private SearchField _searchField;

        private Vector2 _previousMousePosition;
        private bool _selectedIndexByMouse;

        private bool _showResults;

        public void AddResult(string result)
        {
            _results.Add(result);
        }

        public void ClearResults()
        {
            _results.Clear();
        }

        public void OnToolbarGUI()
        {
            Draw(asToolbar: true);
        }

        public void OnGUI()
        {
            Draw(asToolbar: false);
        }

        private void Draw(bool asToolbar)
        {
            var rect = GUILayoutUtility.GetRect(1, 1, 18, 18, GUILayout.ExpandWidth(true));
            GUILayout.BeginHorizontal();
            DoSearchField(rect, asToolbar);
            GUILayout.EndHorizontal();
            rect.y += 18;
            DoResults(rect);
        }

        private void DoSearchField(Rect rect, bool asToolbar)
        {
            if (_searchField == null)
            {
                _searchField = new SearchField();
                _searchField.downOrUpArrowKeyPressed += OnDownOrUpArrowKeyPressed;
            }

            var result = asToolbar
                ? _searchField.OnToolbarGUI(rect, SearchString)
                : _searchField.OnGUI(rect, SearchString);

            if (result != SearchString && OnInputChanged != null)
            {
                OnInputChanged(result);
                _selectedIndex = -1;
                _showResults = true;
            }

            SearchString = result;

            if (HasSearchBarFocused())
            {
                RepaintFocusedWindow();
            }
        }

        private void OnDownOrUpArrowKeyPressed()
        {
            var current = Event.current;

            if (current.keyCode == KeyCode.UpArrow)
            {
                current.Use();
                _selectedIndex--;
                _selectedIndexByMouse = false;
            }
            else
            {
                current.Use();
                _selectedIndex++;
                _selectedIndexByMouse = false;
            }

            if (_selectedIndex >= _results.Count)
            {
                _selectedIndex = _results.Count - 1;
            }
            else if (_selectedIndex < 0)
            {
                _selectedIndex = -1;
            }
        }

        private void DoResults(Rect rect)
        {
            if (_results.Count <= 0 || !_showResults) return;

            var current = Event.current;
            rect.height = Styles.ResultHeight * Mathf.Min(MaxResults, _results.Count);
            rect.x = Styles.ResultsMargin;
            rect.width -= Styles.ResultsMargin * 2;

            var elementRect = rect;

            rect.height += Styles.ResultsBorderWidth;
            GUI.Label(rect, "", Styles.ResultsBorderStyle);

            var mouseIsInResultsRect = rect.Contains(current.mousePosition);

            if (mouseIsInResultsRect)
            {
                RepaintFocusedWindow();
            }

            var movedMouseInRect = _previousMousePosition != current.mousePosition;

            elementRect.x += Styles.ResultsBorderWidth;
            elementRect.width -= Styles.ResultsBorderWidth * 2;
            elementRect.height = Styles.ResultHeight;

            var didJustSelectIndex = false;

            for (var i = 0; i < _results.Count && i < MaxResults; i++)
            {
                if (current.type == EventType.Repaint)
                {
                    var style = i % 2 == 0 ? Styles.EntryOdd : Styles.EntryEven;

                    style.Draw(elementRect, false, false, i == _selectedIndex, false);

                    var labelRect = elementRect;
                    labelRect.x += Styles.ResultsLabelOffset;
                    GUI.Label(labelRect, _results[i], Styles.LabelStyle);
                }

                if (elementRect.Contains(current.mousePosition))
                {
                    if (movedMouseInRect)
                    {
                        _selectedIndex = i;
                        _selectedIndexByMouse = true;
                        didJustSelectIndex = true;
                    }

                    if (current.type == EventType.MouseDown)
                    {
                        OnConfirmed(_results[i]);
                    }
                }

                elementRect.y += Styles.ResultHeight;
            }

            if (current.type == EventType.Repaint && !didJustSelectIndex && !mouseIsInResultsRect && _selectedIndexByMouse)
            {
                _selectedIndex = -1;
            }

            if ((GUIUtility.hotControl != _searchField.searchFieldControlID && GUIUtility.hotControl > 0)
                || (current.rawType == EventType.MouseDown && !mouseIsInResultsRect))
            {
                _showResults = false;
            }

            if (current.type == EventType.KeyUp && current.keyCode == KeyCode.Return && _selectedIndex >= 0)
            {
                OnConfirmed(_results[_selectedIndex]);
            }

            if (current.type == EventType.Repaint)
            {
                _previousMousePosition = current.mousePosition;
            }
        }

        private void OnConfirmed(string result)
        {
            SearchString = result;
            if (OnConfirm != null)
                OnConfirm.Invoke(result);

            if (OnInputChanged != null)
                OnInputChanged.Invoke(result);

            RepaintFocusedWindow();

            // To avoid Unity sometimes not updating the search field text
            GUIUtility.keyboardControl = 0;
        }

        private bool HasSearchBarFocused()
        {
            return GUIUtility.keyboardControl == _searchField.searchFieldControlID;
        }

        private static void RepaintFocusedWindow()
        {
            if (EditorWindow.focusedWindow != null)
            {
                EditorWindow.focusedWindow.Repaint();
            }
        }
    }
}