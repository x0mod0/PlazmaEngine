using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;

namespace Plazma.Utilities.Graphics.Transitions
{
    public abstract class TransitionEffect
    {
        #region Fields

        bool loadedScene = false;
        bool shouldLoadScene = false;
        bool transitionStarted = false;
        Func<Scene> loadSceneAct;

        /// <summary>
        ///  Executed once the transition is complete.
        /// </summary>
        public Action OnTransitionCompleted;

        /// <summary>
        /// Executes once the screen is obstructed and the level load starts.
        /// </summary>
        public Action OnScreenObscured;

        public bool IsTransitionLoadingLevel
        {
            get { return shouldLoadScene; }
        }

        protected bool IsSceneLoaded
        {
            get { return loadedScene; }
        }

        #endregion

        #region Ctors

        public TransitionEffect() : this(null)
        {
        }

        public TransitionEffect(Func<Scene> loadSceneAction)
        {
            loadSceneAct = loadSceneAction;
            shouldLoadScene = loadSceneAct != null;
        }

        #endregion

        #region Internal / Protected

        /// <summary>
        /// Draws the transition on the screen. Also calls OnTransitionBegin() and OnTransitionCompleted();
        /// </summary>
        internal void PrepareDraw(Scene scene)
        {
            if (scene == null)
                return;

            PreRender();

            if (!transitionStarted)
            {
                Scheduler.StartCoroutine(OnTransitionBegin());
                transitionStarted = true;
            }

            OnDraw(scene.SceneTexture);

            if (IsTransitionComplete())
            {
                OnTransitionCompleted?.Invoke();
            }

        }

        /// <summary>
        /// Can be used for loading next scene
        /// </summary>
        protected IEnumerator LoadNextScene()
        {
            if (loadedScene)
                yield break;

            OnScreenObscured?.Invoke();

            if (shouldLoadScene)
                Base.SetScene(loadSceneAct());

            loadedScene = true;

            // Wait until the next frame to continue with the execution
            yield return null;

        }

        #endregion

        #region Overrideable

        /// <summary>
        /// Starts before the first frame is rendered while the transition is active.
        /// </summary>
        protected virtual IEnumerator OnTransitionBegin()
        {
            yield return null;
        }

        /// <summary>
        /// Called only once before the rendering of the first frame with this transition occurs.
        /// Should be used for setting things up or pre-drawing needed resources.
        /// </summary>
        protected virtual void PreRender()
        {
        }

        #endregion

        #region Abstract

        /// <summary>
        /// Tells when the transition is complete.
        /// </summary>
        public abstract bool IsTransitionComplete();

        /// <summary>
        /// Rendering of the transition should be done here.
        /// </summary>
        /// <param name="texture"></param>
        /// <returns></returns>
        public abstract void OnDraw(RenderTarget2D texture);

        #endregion

    }
}
