// MIT License

// Copyright (c) 2019 Elmar Talibzade
// Copyright (c) 2017 Marijn Zwemmer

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
using System.Reflection;
using System.Collections;
using System.Diagnostics;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace HardCodeLab.RockTomate.Core.Coroutines
{
    [DebuggerStepThrough]
    public class EditorCoroutines
    {
        private static EditorCoroutines _instance;

        private static EditorCoroutines Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new EditorCoroutines();
                    _instance.Initialize();
                }

                return _instance;
            }
        }

        private DateTime _previousTimeSinceStartup;
        private readonly List<List<ECoroutine>> _tempCoroutineList = new List<List<ECoroutine>>();
        private readonly Dictionary<string, List<ECoroutine>> _coroutineDict = new Dictionary<string, List<ECoroutine>>();
        private readonly Dictionary<string, Dictionary<string, ECoroutine>> _coroutineOwnerDict = new Dictionary<string, Dictionary<string, ECoroutine>>();

        public static ECoroutine StartCoroutine(object thisReference, Func<IEnumerator> action)
        {
            return Instance.GoStartCoroutine(action.Invoke(), thisReference);
        }

        /// <summary>Starts a coroutine.</summary>
        /// <param name="routine">The coroutine to start.</param>
        /// <param name="thisReference">Reference to the instance of the class containing the method.</param>
        public static ECoroutine StartCoroutine(IEnumerator routine, object thisReference)
        {
            return Instance.GoStartCoroutine(routine, thisReference);
        }

        /// <summary>Stops all coroutines being the routine running on the passed instance.</summary>
        /// <param name="routine"> The coroutine to stop.</param>
        /// <param name="thisReference">Reference to the instance of the class containing the method.</param>
        public static void StopCoroutine(IEnumerator routine, object thisReference)
        {
            Instance.GoStopCoroutine(routine, thisReference);
        }

        /// <summary>
        /// Stops all coroutines running on the passed instance.</summary>
        /// <param name="thisReference">Reference to the instance of the class containing the method.</param>
        public static void StopAllCoroutines(object thisReference)
        {
            Instance.GoStopAllCoroutines(thisReference);
        }

        private void Initialize()
        {
            _previousTimeSinceStartup = DateTime.Now;
            EditorApplication.update += OnUpdate;
        }

        private void GoStopCoroutine(IEnumerator routine, object thisReference)
        {
            GoStopActualRoutine(CreateCoroutine(routine, thisReference));
        }

        private void GoStopActualRoutine(ECoroutine routine)
        {
            if (_coroutineDict.ContainsKey(routine.RoutineUniqueHash))
            {
                _coroutineOwnerDict[routine.OwnerUniqueHash].Remove(routine.RoutineUniqueHash);
                _coroutineDict.Remove(routine.RoutineUniqueHash);
            }
        }

        private void GoStopAllCoroutines(object thisReference)
        {
            var coroutine = CreateCoroutine(null, thisReference);

            Dictionary<string, ECoroutine> coroutineOwner;
            if (_coroutineOwnerDict.TryGetValue(coroutine.OwnerUniqueHash, out coroutineOwner))
            {
                foreach (var couple in coroutineOwner)
                {
                    _coroutineDict.Remove(couple.Value.RoutineUniqueHash);
                }

                _coroutineOwnerDict.Remove(coroutine.OwnerUniqueHash);
            }
        }

        private ECoroutine GoStartCoroutine(IEnumerator routine, object thisReference)
        {
            if (routine == null)
                Debug.LogException(new Exception("IEnumerator is null!"), null);

            var coroutine = CreateCoroutine(routine, thisReference);
            GoStartCoroutine(coroutine);
            return coroutine;
        }

        private void GoStartCoroutine(ECoroutine coroutine)
        {
            if (!_coroutineDict.ContainsKey(coroutine.RoutineUniqueHash))
            {
                var newCoroutineList = new List<ECoroutine>();
                _coroutineDict.Add(coroutine.RoutineUniqueHash, newCoroutineList);
            }

            _coroutineDict[coroutine.RoutineUniqueHash].Add(coroutine);

            if (!_coroutineOwnerDict.ContainsKey(coroutine.OwnerUniqueHash))
            {
                var newCoroutineDict = new Dictionary<string, ECoroutine>();
                _coroutineOwnerDict.Add(coroutine.OwnerUniqueHash, newCoroutineDict);
            }

            // If the method from the same owner has been stored before, it doesn't have to be stored anymore,
            // One reference is enough in order for "StopAllCoroutines" to work
            if (!_coroutineOwnerDict[coroutine.OwnerUniqueHash].ContainsKey(coroutine.RoutineUniqueHash))
            {
                _coroutineOwnerDict[coroutine.OwnerUniqueHash].Add(coroutine.RoutineUniqueHash, coroutine);
            }

            MoveNext(coroutine);
        }

        private static ECoroutine CreateCoroutine(IEnumerator routine, object thisReference)
        {
            return new ECoroutine(routine, thisReference.GetHashCode(), thisReference.GetType().ToString());
        }

        private void OnUpdate()
        {
            var deltaTime = (float) (DateTime.Now.Subtract(_previousTimeSinceStartup).TotalMilliseconds / 1000.0f);
            _previousTimeSinceStartup = DateTime.Now;

            if (_coroutineDict.Count == 0)
                return;

            _tempCoroutineList.Clear();
            foreach (var pair in _coroutineDict)
                _tempCoroutineList.Add(pair.Value);

            for (var i = _tempCoroutineList.Count - 1; i >= 0; i--)
            {
                var coroutines = _tempCoroutineList[i];

                for (var j = coroutines.Count - 1; j >= 0; j--)
                {
                    var coroutine = coroutines[j];

                    if (!coroutine.CurrentYield.IsDone(deltaTime))
                        continue;

                    if (!MoveNext(coroutine))
                    {
                        coroutines.RemoveAt(j);
                        coroutine.CurrentYield = null;
                        coroutine.Finished = true;
                    }

                    if (coroutines.Count == 0)
                    {
                        _coroutineDict.Remove(coroutine.OwnerUniqueHash);
                    }
                }
            }
        }

        private static bool MoveNext(ECoroutine coroutine)
        {
            return coroutine.Routine.MoveNext() && Process(coroutine);
        }

        // returns false if no next, returns true if OK
        private static bool Process(ECoroutine coroutine)
        {
            var current = coroutine.Routine.Current;
            if (current == null)
            {
                coroutine.CurrentYield = new YieldDefault();
            }
            else if (current is WaitForSeconds)
            {
                var seconds = float.Parse(GetInstanceField(typeof(WaitForSeconds), current, "m_Seconds").ToString());
                coroutine.CurrentYield = new YieldWaitForSeconds() {TimeLeft = seconds};
            }
            else if (current is CustomYieldInstruction)
            {
                coroutine.CurrentYield = new YieldCustomYieldInstruction()
                {
                    CustomYield = current as CustomYieldInstruction
                };
            }
            else if (current is WaitForFixedUpdate || current is WaitForEndOfFrame)
            {
                coroutine.CurrentYield = new YieldDefault();
            }
            else if (current is AsyncOperation)
            {
                coroutine.CurrentYield = new YieldAsync {AsyncOperation = (AsyncOperation) current};
            }
            else if (current is ECoroutine)
            {
                coroutine.CurrentYield = new YieldNestedCoroutine {Coroutine = (ECoroutine) current};
            }
            else
            {
                coroutine.CurrentYield = new YieldDefault();
            }

            return true;
        }

        private static object GetInstanceField(Type type, object instance, string fieldName)
        {
            var bindFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            var field = type.GetField(fieldName, bindFlags);
            return field.GetValue(instance);
        }
    }
}