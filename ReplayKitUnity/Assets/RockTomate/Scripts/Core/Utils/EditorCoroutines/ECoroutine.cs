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

using System.Collections;
using System.Diagnostics;

namespace HardCodeLab.RockTomate.Core.Coroutines
{
    [DebuggerStepThrough]
    public class ECoroutine
    {
        public ICoroutineYield CurrentYield = new YieldDefault();
        
        public readonly IEnumerator Routine;
        public readonly string RoutineUniqueHash;
        public readonly string OwnerUniqueHash;
        public readonly string MethodName = string.Empty;

        public int OwnerHash;
        public string OwnerType;

        public bool Finished;

        public ECoroutine(IEnumerator routine, int ownerHash, string ownerType)
        {
            Routine = routine;
            OwnerHash = ownerHash;
            OwnerType = ownerType;
            OwnerUniqueHash = string.Format("{0}_{1}", ownerHash, ownerType);

            if (routine != null)
            {
                var split = routine.ToString().Split('<', '>');
                if (split.Length == 3)
                {
                    MethodName = split[1];
                }
            }

            RoutineUniqueHash = string.Format("{0}_{1}_{2}", ownerHash, ownerType, MethodName);
        }

        public ECoroutine(string methodName, int ownerHash, string ownerType)
        {
            MethodName = methodName;
            OwnerHash = ownerHash;
            OwnerType = ownerType;
            OwnerUniqueHash = string.Format("{0}_{1}", ownerHash, ownerType);
            RoutineUniqueHash = string.Format("{0}_{1}_{2}", ownerHash, ownerType, MethodName);
        }
    }
}