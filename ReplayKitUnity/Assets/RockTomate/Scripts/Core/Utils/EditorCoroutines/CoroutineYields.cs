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

using System.Diagnostics;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Coroutines
{
    public interface ICoroutineYield
    {
        bool IsDone(float deltaTime);
    }

    [DebuggerStepThrough]
    internal struct YieldDefault : ICoroutineYield
    {
        public bool IsDone(float deltaTime)
        {
            return true;
        }
    }

    [DebuggerStepThrough]
    internal struct YieldWaitForSeconds : ICoroutineYield
    {
        public float TimeLeft;

        public bool IsDone(float deltaTime)
        {
            TimeLeft -= deltaTime;
            return TimeLeft < 0;
        }
    }

    [DebuggerStepThrough]
    internal struct YieldCustomYieldInstruction : ICoroutineYield
    {
        public CustomYieldInstruction CustomYield;

        public bool IsDone(float deltaTime)
        {
            return !CustomYield.keepWaiting;
        }
    }

    [DebuggerStepThrough]
    internal struct YieldAsync : ICoroutineYield
    {
        public AsyncOperation AsyncOperation;

        public bool IsDone(float deltaTime)
        {
            return AsyncOperation.isDone;
        }
    }

    [DebuggerStepThrough]
    internal struct YieldNestedCoroutine : ICoroutineYield
    {
        public ECoroutine Coroutine;

        public bool IsDone(float deltaTime)
        {
            return Coroutine.Finished;
        }
    }
}