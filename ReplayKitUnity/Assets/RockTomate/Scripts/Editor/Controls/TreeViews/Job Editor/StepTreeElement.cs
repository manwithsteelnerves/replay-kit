//#define ROCKTOMATE_DEBUG

using System;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    /// <summary>
    /// A Tree Element which is responsible for storing and modifying Step data.
    /// </summary>
    [Serializable]
    public class StepTreeElement : TreeElement
    {
        private static readonly Color NeutralStatusColor = new Color(0.26f, 0.53f, 0.98f);
        private static readonly Color RunningStatusColor = new Color(1.0f, 0.45f, 0.0f);
        private static readonly Color SuccessStatusColor = new Color(0.0f, 0.55f, 0.0f);
        private static readonly Color ErrorStatusColor = Color.red;
        private static readonly Color SkippedStatusColor = new Color(0.65f, 0.65f, 0.65f);
        private static readonly Color CancelledStatusColor = new Color(197 / 255f, 78 / 255f, 252 / 255f);

        private readonly Step _step;

        /// <summary>
        /// Step which data will be rendered and modified
        /// </summary>
        public Step Step
        {
            get { return _step; }
        }

        public new StepTreeElement Parent
        {
            get { return base.Parent as StepTreeElement; }
            set { base.Parent = value; }
        }

        /// <summary>
        /// Checks whether parents and grand-parents of this step are enabled.
        /// </summary>
        public bool AllParentsEnabled
        {
            get
            {
                var currentParent = Parent;
                var result = true;

                while (currentParent != null)
                {
                    result &= currentParent.Enabled;
                    currentParent = currentParent.Parent;
                }

                return result;
            }
        }

        /// <summary>
        /// Specifies whether this Step will run during the Job Session.
        /// </summary>
        public bool Enabled
        {
            get { return Step == null || Step.Enabled; }
            set { Step.Enabled = value; }
        }

        /// <summary>
        ///  Whether this Step is neutral.
        /// </summary>
        public bool IsNeutral
        {
            get { return Step is NeutralStep; }
        }

        /// <summary>
        /// If true, Step won't force the whole Job to terminate if it fails.
        /// </summary>
        public bool IsSuppressed
        {
            get { return Step.IsSuppressed; }
            set { Step.IsSuppressed = value; }
        }

        /// <summary>
        /// Specifies whether or not this Step will force the Job to pause.
        /// </summary>
        public bool HasBreakpoint
        {
            get { return Step.BreakHere; }
            set { Step.BreakHere = value; }
        }

        /// <summary>
        /// Gets the description of the Step.
        /// </summary>
        #if ROCKTOMATE_DEBUG
        public string Description
        {
            get
            {
                return string.Format(" {0} {1} ({2})", Id, Step, Step.Id);
            }
        }
        #else
        public string Description
        {
            get
            {
                if (Step is NeutralStep)
                    return Step.ToString();
                    
                return string.Format("[{0}] {1}", Step.StepMetadata.Name, Step); 
            }
        }
        #endif

        /// <summary>
        /// If true, this means this Step allows sub-steps to be added to it.
        /// </summary>
        public bool AllowChildren
        {
            get { return Step.AllowChildren || Depth == -1; }
        }

        /// <summary>
        /// Gets the current status of the Step.
        /// </summary>
        public string Status
        {
            get
            {
                var status = Step.Status;
                
                switch (status)
                {
                    case StepStatus.Running:
                        return Step.InProgressText;

                    case StepStatus.None:
                    case StepStatus.Failed:
                    case StepStatus.Skipped:
                    case StepStatus.Success:
                    case StepStatus.Cancelled:
                    case StepStatus.Preparing:
                        return status.ToString();

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public Color StatusColor
        {
            get
            {
                switch (Step.Status)
                {
                    case StepStatus.Preparing:
                    case StepStatus.Running:
                        return RunningStatusColor;

                    case StepStatus.Success:
                        return SuccessStatusColor;

                    case StepStatus.Failed:
                        return ErrorStatusColor;

                    case StepStatus.Skipped:
                        return SkippedStatusColor;

                    case StepStatus.Cancelled:
                        return CancelledStatusColor;

                    case StepStatus.None:
                        return NeutralStatusColor;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of <see cref="StepTreeElement"/>.
        /// </summary>
        /// <param name="id">Id of this Step.</param>
        /// <param name="depth">Depth at which this step element will be indented in tree view list.</param>
        /// <param name="step">Step instance this <see cref="StepTreeElement"/> will be based on.</param>
        public StepTreeElement(int id, int depth, Step step)
            : base(step != null ? step.GetType().Name : "Root", depth, id)
        {
            _step = step;
        }

        public static StepTreeElement Root()
        {
            return new StepTreeElement(0, -1, null);
        }
    }
}