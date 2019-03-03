using Plazma.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// Instead of adding a CoroutineComponent to an entity, CoroutineHolder can hold multiple Coroutines.
    /// </summary>
    public class CoroutineHolder : Component
    {
        #region Fields

        private List<CoroutineData> coroutineList;
        private HashSet<CoroutineData> toRemove;
        private int nextID;
        private bool isRunning;

        #endregion

        public CoroutineHolder()
            : base(true, false)
        {
            coroutineList = new List<CoroutineData>();
            toRemove = new HashSet<CoroutineData>();
        }

        #region Behaviour

        public override void Update()
        {
            isRunning = true;
            for (int i = 0; i < coroutineList.Count; i++)
            {
                var now = coroutineList[i].Data.Peek();

                if (now.MoveNext())
                {
                    if (now.Current is IEnumerator)
                        coroutineList[i].Data.Push(now.Current as IEnumerator);
                }
                else
                {
                    coroutineList[i].Data.Pop();
                    if (coroutineList[i].Data.Count == 0)
                        toRemove.Add(coroutineList[i]);
                }
            }
            isRunning = false;

            if (toRemove.Count > 0)
            {
                foreach (var r in toRemove)
                    coroutineList.Remove(r);
                toRemove.Clear();
            }
        }

        #endregion

        #region Functions

        public void EndCoroutine(int id)
        {
            foreach (var c in coroutineList)
            {
                if (c.ID == id)
                {
                    if (isRunning)
                        toRemove.Add(c);
                    else
                        coroutineList.Remove(c);
                    break;
                }
            }
        }

        public int StartCoroutine(IEnumerator functionCall)
        {
            var data = new CoroutineData(nextID++, functionCall);
            coroutineList.Add(data);
            return data.ID;
        }

        public static IEnumerator WaitForFrames(int frames)
        {
            for (int i = 0; i < frames; i++)
                yield return 0;
        }

        #endregion

        private class CoroutineData
        {
            public int ID;
            public Stack<IEnumerator> Data;

            public CoroutineData(int id, IEnumerator functionCall)
            {
                ID = id;
                Data = new Stack<IEnumerator>();
                Data.Push(functionCall);
            }
        }
    }
}
