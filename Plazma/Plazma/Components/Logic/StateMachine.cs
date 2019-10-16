using Plazma.Components;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// StateMachine enables the entity to have multiple different behaviours and callbacks based on the selected state.
    /// Each state has a state id (int), update method (return type must be int), and three optional parameters:
    /// A coroutine that executes along with the update method, a begin and end action that is executed when a state
    /// is being changed (begin when the state is being set, and end when the state is being replaced).
    /// </summary>
    public class StateMachine : Component
    {
        #region Fields

        private int state;
        private Action[] begins;
        private Func<int>[] updates;
        private Action[] ends;
        private Func<IEnumerator>[] coroutines;
        private CoroutineComponent currentCoroutine;

        public bool ChangedStates;
        public bool Log;
        public int PreviousState { get; private set; }
        public bool Locked;

        #endregion

        public StateMachine(int maxStates = 10)
            : base(true, false)
        {
            PreviousState = state = -1;

            begins = new Action[maxStates];
            updates = new Func<int>[maxStates];
            ends = new Action[maxStates];
            coroutines = new Func<IEnumerator>[maxStates];

            currentCoroutine = new CoroutineComponent();
            currentCoroutine.RemoveOnComplete = false;
        }
        
        public static implicit operator int(StateMachine s)
        {
            return s.state;
        }
        
        #region Overriden

        public override void Added(Entity entity)
        {
            base.Added(entity);

            if (Entity.Scene != null && state == -1)
                State = 0;
        }

        public override void EntityAdded(Scene scene)
        {
            base.EntityAdded(scene);

            if (state == -1)
                State = 0;
        }

        public override void Update()
        {
            ChangedStates = false;
    
            if (updates[state] != null)
                State = updates[state]();
            if (currentCoroutine.Active)
            {
                currentCoroutine.Update();
                if (!ChangedStates && Log && currentCoroutine.Finished)
                    Calc.Log("Finished Coroutine " + state);
            }
        }

        #endregion

        #region Functions

        public int State
        {
            get { return state; }
            set
            {
#if DEBUG
                if (value >= updates.Length || value < 0)
                    throw new Exception("StateMachine state out of range");
#endif

                if (!Locked && state != value)
                {
                    if (Log)
                        Calc.Log("Enter State " + value + " (leaving " + state + ")");

                    ChangedStates = true;
                    PreviousState = state;
                    state = value;

                    if (PreviousState != -1 && ends[PreviousState] != null)
                    {
                        if (Log)
                            Calc.Log("Calling End " + PreviousState);
                        ends[PreviousState]();
                    }

                    if (begins[state] != null)
                    {
                        if (Log)
                            Calc.Log("Calling Begin " + state);
                        begins[state]();
                    }

                    if (coroutines[state] != null)
                    {
                        if (Log)
                            Calc.Log("Starting Coroutine " + state);
                        currentCoroutine.Replace(coroutines[state]());
                    }
                    else
                        currentCoroutine.Cancel();
                }
            }
        }

        public void ForceState(int toState)
        {
            if (state != toState)
                State = toState;
            else
            {
                if (Log)
                    Calc.Log("Enter State " + toState + " (leaving " + state + ")");

                ChangedStates = true;
                PreviousState = state;
                state = toState;

                if (PreviousState != -1 && ends[PreviousState] != null)
                {
                    if (Log)
                        Calc.Log("Calling End " + state);
                    ends[PreviousState]();
                }

                if (begins[state] != null)
                {
                    if (Log)
                        Calc.Log("Calling Begin " + state);
                    begins[state]();
                }

                if (coroutines[state] != null)
                {
                    if (Log)
                        Calc.Log("Starting Coroutine " + state);
                    currentCoroutine.Replace(coroutines[state]());
                }
                else
                    currentCoroutine.Cancel();
            }
        }

        public void SetCallbacks(int state, Func<int> onUpdate, Func<IEnumerator> coroutine = null, Action begin = null, Action end = null)
        {
            updates[state] = onUpdate;
            begins[state] = begin;
            ends[state] = end;
            coroutines[state] = coroutine;
        }

        /// <summary>
        /// Copies functions to a specific state from the given entity
        /// </summary>
        /// <param name="from">The entity the methods are copied from</param>
        /// <param name="index">The index of the state inside the state machine</param>
        /// <param name="name"></param>
        public void ReflectState(Entity from, int index, string name)
        {
            updates[index] = (Func<int>)Calc.GetMethod<Func<int>>(from, name + "Update");
            begins[index] = (Action)Calc.GetMethod<Action>(from, name + "Begin");
            ends[index] = (Action)Calc.GetMethod<Action>(from, name + "End");
            coroutines[index] = (Func<IEnumerator>)Calc.GetMethod<Func<IEnumerator>>(from, name + "Coroutine");
        }

        #endregion

        #region Logging

        public void LogAllStates()
        {
            for (int i = 0; i < updates.Length; i++)
                LogState(i);
        }

        public void LogState(int index)
        {
            Calc.Log("State " + index + ": "
                + (updates[index] != null ? "U" : "")
                + (begins[index] != null ? "B" : "")
                + (ends[index] != null ? "E" : "")
                + (coroutines[index] != null ? "C" : ""));
        }

        #endregion

    }
}
