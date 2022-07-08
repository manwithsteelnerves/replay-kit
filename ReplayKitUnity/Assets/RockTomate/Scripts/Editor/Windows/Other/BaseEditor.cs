using System;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    /// <summary>
    /// Used to create parts of the editor for Job Editor.
    /// </summary>
    public abstract class BaseEditor
    {
        private readonly Action _initializationCallback;

        /// <summary>
        /// Whether or not this Editor has been initialized.
        /// </summary>
        public bool IsInitialized;

        /// <summary>
        /// Initializes the required parts. Occurs once.
        /// </summary>
        /// <param name="rect">Rect of the GUI.</param>
        public void Init(Rect rect)
        {
            if (IsInitialized)
                return;

            OnInit(rect);
            if (_initializationCallback != null)
                _initializationCallback.Invoke();

            IsInitialized = true;
        }

        /// <summary>
        /// Renders the GUI.
        /// </summary>
        /// <param name="rect">Rect of the GUI.</param>
        public void Render(Rect rect)
        {
            Init(rect);
            OnGUI(rect);
        }

        /// <summary>
        /// Called when initialization occurs.
        /// </summary>
        /// <param name="rect">Rect of the GUI.</param>
        protected virtual void OnInit(Rect rect) { }

        /// <summary>
        /// Called every render call.
        /// </summary>
        /// <param name="rect">Rect of the GUI.</param>
        protected abstract void OnGUI(Rect rect);

        protected BaseEditor(Action initializationCallback = null)
        {
            _initializationCallback = initializationCallback;
        }
    }
}