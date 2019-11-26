using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Interfaces;
using Plazma.Utilities.Graphics.Transitions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Managers
{

    /*
        This class (in a further context: SceneManager) manages scenes working in the background
        (in a further context: BgScenes) as well the currently active scene (in a further context:
        CurrentScene). Every frame, first are all the BgScenes updated (all their life cycles are
        called) in a specific order managed by their priority, after which is the CurrentScene 
        updated. While updating BgScenes, every phase of their life cycle is executed in a parallel,
        so all BgScenes are all synched up. For example: For every BgScene is called the BeforeUpdate()
        and is waited until every scene executes that phase, until they all can call the Update() phase.
        After every BgScene completes their last phase, the SceneManager moves on to the CurrentScene
        and executes all the phases of the CurrentScene.
        Scene lifecycle:
        BeforeUpdate() -> Update() -> AfterUpdate() -> SendDataToBgScenes() -> GetDataFromBgScenes()
    */

    /// <summary>
    /// Handles updating and rendering scenes, stacking them, running in the background, 
    /// scene input, transitioning, communication between scenes, ...
    /// </summary>
    public class SceneManager
    {

        #region Fields and Constructors

        /// <summary>
        /// The position where the texture on the screen should be rendered
        /// </summary>
        public Vector2 RenderPosition = Vector2.Zero;
        internal Scene CurrentScene;
        internal Scene NextScene;

        #region Background Scene management

        // PriorityList already has a list of priorities, but to ensure that every
        // priority has one record (one background scene), we keep them in this list
        List<int> bgPriorities;
        PriorityList<Scene> backgroundScenes;
        List<(int, Scene)> toAddToBg, toRemoveFromBg;

        #endregion

        #region Scene Updating and stacking

        /*
         For every scene there is a byte that remembers whether the scene executed it or not.
         Each bit of that byte represents a phase in the life cycle of the scene:
         1 - BeforeUpdate()
         2 - Update()
         3 - AfterUpdate()
         4 - SendDataToBgScenes()
         5 - GetDataFromBgScenes()
        */
        readonly Dictionary<Scene, byte> eventUpdatedForScene;
        readonly Dictionary<Scene, List<DataBundle>> sceneBundles; // Keeps records of every Scene and every bundle it should get

        /*
            Every scene has several main flags:
            0 - Should we skip the scene's update methods (this flag is ignored for the CurrentScene)
            1 - Should we skip the Input update for the scene
        */
        readonly Dictionary<Scene, byte> mainSceneFlags;
        readonly Stack<Scene> sceneStack; // Stack of scenes that were active but set aside
        readonly List<Scene> removedFromStack;

        #endregion

        #region Transitions

        TransitionEffect currentTransition; // Currently applied transition

        /// <summary>
        /// Tells whether there is an active transition or not
        /// </summary>
        public bool HasRunningTransition
        {
            get { return currentTransition != null; }
        }

        /// <summary>
        /// Tells whether the currently active transition is loading a level or not.
        /// </summary>
        public bool TransitionIsLoadingLevel
        {
            get { return currentTransition != null ? currentTransition.IsTransitionLoadingLevel : false; }
        }

        #endregion

        public SceneManager()
        {
            
            // Instantiate
            CurrentScene = NextScene = null;
            
            // Background scene management
            bgPriorities = new List<int>();
            backgroundScenes = new PriorityList<Scene>();
            toAddToBg = new List<(int, Scene)>();
            toRemoveFromBg = new List<(int, Scene)>();

            // Scene updating
            eventUpdatedForScene = new Dictionary<Scene, byte>();
            sceneBundles = new Dictionary<Scene, List<DataBundle>>();
            mainSceneFlags = new Dictionary<Scene, byte>();
            sceneStack = new Stack<Scene>();
            removedFromStack = new List<Scene>();

        }

        #endregion

        #region Main functions

        internal void SceneManagerLifeCycle(GameTime gameTime)
        {
            
            UpdateBackgroundScenes();

            Base.ScenelessManager.BeforeUpdate();
            // If the freeze timer is active, dont update the current scene
            if (Base.FreezeTimer > 0)
                Base.FreezeTimer = Math.Max(Base.FreezeTimer - Base.RawDeltaTime, 0);
            else if (CurrentScene != null)
                UpdateCurrentScene();

            UpdateDebugConsole();
            ChangingCurrentScene();

            ResetSceneVars();
            UpdateBackgroundSceneLists();

            Base.ScenelessManager.AfterUpdate();
        }

        internal void SceneManagerDrawCycle()
        {
            RenderCore();
        }

        /// <summary>
        /// Perform scene change
        /// </summary>
        private void ChangingCurrentScene()
        {
            if (CurrentScene != NextScene)
            {
                var lastScene = CurrentScene;
                if (CurrentScene != null)
                {
                    CurrentScene.LoseFocus();

                    if (!sceneStack.Contains(CurrentScene))
                    {
                        CurrentScene.End();
                        RemoveSceneVars(CurrentScene);
                    }
                }
                CurrentScene = NextScene;

                SetupSceneVars(CurrentScene);
                OnSceneTransition(lastScene, NextScene);

                if (CurrentScene != null)
                {
                    if (!removedFromStack.Contains(CurrentScene))
                    {
                        CurrentScene.Begin();
                    }
                    else
                        removedFromStack.Remove(CurrentScene);

                    CurrentScene.GainFocus();
                }
            }
        }

        #endregion

        #region Background and Update functions

        #region public Functions

        #region Big functions

        /// <summary>
        /// Adds a scene to work in the background (with the smallest priority)
        /// </summary>
        /// <param name="scene">The scene to add to the background.</param>
        public void AddBackgroundScene(Scene scene)
        {
            AddBackgroundScene(bgPriorities.Count > 0 ? bgPriorities.Min() - 1 : 1, scene);
        }

        /// <summary>
        /// Adds a scene to work in the background with a given priority.
        /// </summary>
        /// <param name="scene">The scene to add</param>
        /// <param name="priority">Number indicating the priority of the scene.
        /// (Note: Scene lifecycle events are executed according to priorities. This means that
        /// a scene with a bigger priority will execute before a scene with a smaller priority)</param>
        public void AddBackgroundScene(int priority, Scene scene)
        {
            if (!bgPriorities.Contains(priority) && !toAddToBg.Contains( (priority,scene)))
            {
                bgPriorities.Add(priority);
                toAddToBg.Add((priority, scene));
            }
        }

        /// <summary>
        /// Removes a scene from the background, with a given priority.
        /// </summary>
        /// <param name="priority">The priority of the scene</param>
        /// <param name="scene">The scene to remove</param>
        public void RemoveBackgroundScene(int priority, Scene scene)
        {
            if (!bgPriorities.Contains(priority))
                return;

            if (!toRemoveFromBg.Contains((priority, scene)))
                toRemoveFromBg.Add((priority, scene));
        }

        #endregion

        #region Virtual functions

        protected virtual void OnSceneTransition(Scene from, Scene to)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Base.TimeRate = 1f;
        }

        #endregion

        #endregion

        #region Internal functions

        #region Small functions

        internal void SetScene(Scene scene)
        {
            NextScene = scene;
        }

        private void SetupSceneVars(Scene scene)
        {
            if (scene == null)
                return;

            if (!eventUpdatedForScene.ContainsKey(scene))
                eventUpdatedForScene.Add(scene, 0);

            if (!mainSceneFlags.ContainsKey(scene))
                mainSceneFlags.Add(scene, 0);
        }

        private void RemoveSceneVars(Scene scene)
        {
            if (scene == null)
                return;

            if (eventUpdatedForScene.ContainsKey(scene))
                eventUpdatedForScene.Remove(scene);

            if (mainSceneFlags.ContainsKey(scene))
                mainSceneFlags.Remove(scene);
        }

        private void ResetSceneVars()
        {
            var arr = eventUpdatedForScene.ToArray();
            foreach (var kv in arr)
                eventUpdatedForScene[kv.Key] = 0;
        }

        private void UpdateDebugConsole()
        {
            //Debug Console
            if (Base.Commands.Open)
                Base.Commands.UpdateOpen();
            else if (Base.Commands.Enabled)
                Base.Commands.UpdateClosed();
        }

        private void UpdateCurrentScene()
        {
            if (CurrentScene == null)
                return;

            // Force the main update phases
            ForceUpdateScene(CurrentScene);

            // Send DataBundles to other scenes
            byte bt = eventUpdatedForScene[CurrentScene];
            if (!bt.IsBitSet(4))
            {
                bt = bt.ToggleBit(4);

                // Verify the Data
                var ls = CurrentScene.SendDataToBgScenes();
                foreach (DataBundle db in ls)
                    VerifyCollectedDataBundle(db);

                ProcessDataBundlesFrom(CurrentScene, ls);
                eventUpdatedForScene[CurrentScene] = bt;
            }

            // Gather DataBundles from other scenes
            if (!bt.IsBitSet(5))
            {
                bt = bt.ToggleBit(5);
                CurrentScene.GetDataFromBgScenes(GatherBundlesFor(CurrentScene));
                eventUpdatedForScene[CurrentScene] = bt;
            }

        }

        /// <summary>
        /// Calls the lifecycle for the scene
        /// </summary>
        /// <param name="scene">The scene to update</param>
        private void ForceUpdateScene(Scene scene)
        {
            byte bt = eventUpdatedForScene[scene];

            if (!bt.IsBitSet(1))
            {
                bt = bt.ToggleBit(1);
                scene.BeforeUpdate();
            }
            if (!bt.IsBitSet(2))
            {
                bt = bt.ToggleBit(2);
                scene.Update();
            }
            if (!bt.IsBitSet(3))
            {
                bt = bt.ToggleBit(3);
                scene.AfterUpdate();
            }

            eventUpdatedForScene[scene] = bt;

        }

        private void VerifyCollectedDataBundle(DataBundle db)
        {
            string ekey = "toScene";
            if (!db.Has(ekey))
            {
                throw new Exception("The data bundle does not contain any record of type 'Scene' with the provided key '" + ekey + "'.");
            }
        }

        /// <summary>
        /// Sets the update state of a background scene (Current scene is not affected).
        /// </summary>
        /// <param name="scene">The scene which should be affected</param>
        /// <param name="state">True if the scene should be updated, false otherwise</param>
        public void SetUpdateState(Scene scene, bool state = true)
        {
            if (!mainSceneFlags.ContainsKey(scene))
                return;

            byte mf = mainSceneFlags[scene];
            mf = state ? mf.UnsetBit(0) : mf.SetBit(0);
            mainSceneFlags[scene] = mf;
        }

        /// <summary>
        /// Sets the Input update state of a background scene.
        /// </summary>
        /// <param name="scene">The scene which should be affected</param>
        /// <param name="state">True if the scene Input should be updated, false otherwise</param>
        public void SetInputState(Scene scene, bool state = false)
        {
            if (!mainSceneFlags.ContainsKey(scene))
                return;

            byte mf = mainSceneFlags[scene];
            mf = state ? mf.UnsetBit(1) : mf.SetBit(1);
            mainSceneFlags[scene] = mf;
        }



        #endregion

        #region Updating functions

        /// <summary>
        /// Removes pending scenes from background and adds new ones
        /// </summary>
        private void UpdateBackgroundSceneLists()
        {
            // First remove all pending scenes from the background
            if (toRemoveFromBg.Count > 0)
            {
                foreach ((int, Scene) item in toRemoveFromBg)
                {
                    bgPriorities.Remove(item.Item1);
                    backgroundScenes.Remove(item.Item1, item.Item2);
                    if (removedFromStack.Contains(item.Item2))
                        removedFromStack.Remove(item.Item2);
                    RemoveSceneVars(item.Item2);
                    if (item.Item2 is IBgSceneEvents)
                        (item.Item2 as IBgSceneEvents).OnSceneRemovedFromBackground();
                }
                toRemoveFromBg.Clear();
            }

            // Then add new scenes to background
            if (toAddToBg.Count > 0)
            {
                foreach ((int, Scene) item in toAddToBg)
                {
                    backgroundScenes.Add(item.Item1, item.Item2);
                    SetupSceneVars(item.Item2);
                    if (item.Item2 is IBgSceneEvents)
                        (item.Item2 as IBgSceneEvents).OnSceneAddedToBackground();
                }
                toAddToBg.Clear();
            }
        }
       
        /// <summary>
        /// Updates background scenes.
        /// </summary>
        private void UpdateBackgroundScenes()
        {
            
            // BeforeUpdate() Phase
            foreach (Scene sc in backgroundScenes)
            {
                byte bt = eventUpdatedForScene[sc];
                if (!bt.IsBitSet(1))
                {
                    bt = bt.ToggleBit(1);
                    sc.BeforeUpdate();
                }
                eventUpdatedForScene[sc] = bt;
            }

            // Update() Phase
            foreach (Scene sc in backgroundScenes)
            {
                byte bt = eventUpdatedForScene[sc];
                if (!bt.IsBitSet(2))
                {
                    bt = bt.ToggleBit(2);
                    sc.Update();
                }
                eventUpdatedForScene[sc] = bt;
            }

            // AfterUpdate() Phase
            foreach (Scene sc in backgroundScenes)
            {
                byte bt = eventUpdatedForScene[sc];
                if (!bt.IsBitSet(3))
                {
                    bt = bt.ToggleBit(3);
                    sc.AfterUpdate();
                }
                eventUpdatedForScene[sc] = bt;
            }

            // Every scene sends data to other scenes
            foreach (Scene sc in backgroundScenes)
            {
                byte bt = eventUpdatedForScene[sc];
                if (!bt.IsBitSet(4))
                {
                    bt = bt.ToggleBit(4);
                    if (bgPriorities.Count > 0)
                        ProcessDataBundlesFrom(sc, sc.SendDataToBgScenes());
                }
                eventUpdatedForScene[sc] = bt;
            }

            // Every scene collects data sent from other scenes
            foreach (Scene sc in backgroundScenes)
            {
                byte bt = eventUpdatedForScene[sc];
                if (!bt.IsBitSet(5))
                {
                    bt = bt.ToggleBit(5);
                    if (bgPriorities.Count > 0)
                        sc.GetDataFromBgScenes(GatherBundlesFor(sc));
                }
                eventUpdatedForScene[sc] = bt;
            }

        }

        /// <summary>
        /// Returns the DataBundles for the current scene which other scenes sent (if any).
        /// </summary>
        /// <param name="scene">The scene for which the DataBundles are</param>
        /// <returns>List of DataBundles or empty list if there are none</returns>
        private List<DataBundle> GatherBundlesFor(Scene scene)
        {
            sceneBundles.TryGetValue(scene, out List<DataBundle> bundles);

            if (bundles != null)
                sceneBundles.Remove(scene);
            else
                bundles = new List<DataBundle>();

            return bundles;
        }

        /// <summary>
        /// Gathers and categorizes DataBundles for each scene (if any passed).
        /// </summary>
        /// <param name="scene">The scene which sent the data bundles</param>
        /// <param name="bundles">The list of data bundles</param>
        private void ProcessDataBundlesFrom(Scene scene, List<DataBundle> bundles)
        {
            // If there aren't any bundles, don't process it
            if (scene == null || bundles == null || bundles.Count == 0)
                return;

            foreach (DataBundle db in bundles)
            {

                // If somehow the verification is skipped, this check fixes a null pointer exception below
                if (!db.Has("toScene"))
                    continue;
                
                // Process the DataBundle data
                Scene sc = db.Get<Scene>("toScene");
                db.Remove("toScene");
                db.Add("fromScene", scene);

                // Set the data bundle
                if (!sceneBundles.ContainsKey(sc))
                    sceneBundles.Add(sc, new List<DataBundle>());
                sceneBundles[sc].Add(db);
            }

        }

        #endregion

        #region Scene Stacking

        /// <summary>
        /// Pushes a scene to stack.
        /// </summary>
        /// <param name="scene">The scene to be pushed to the stack</param>
        public void PushScene(Scene scene)
        {
            if (scene == null)
                return;
            PushScene(scene, null);
        }

        /// <summary>
        /// Pushes a scene to stack. If the Current scene is supplied as
        /// the first argument, a replacement scene needs to be specified.
        /// </summary>
        /// <param name="scene">The scene to be pushed to the scene stack</param>
        /// <param name="replacedBy">The replacement scene, if the current scene is being pushed to stack</param>
        public void PushScene(Scene scene, Scene replacedBy = null)
        {
            if (scene == null)
                return;

            if (scene == CurrentScene && replacedBy == null)
                throw new Exception("Cannot push current scene to stack as no replacement scene is provided.");

            if (mainSceneFlags.ContainsKey(scene))
            {
                byte mf = mainSceneFlags[scene];
                mf.SetBit(0); // Dont update scene when on stack
                mf.SetBit(1); // Dont update scene input when on stack
                mainSceneFlags[scene] = mf;
            }

            sceneStack.Push(scene);

            // If we pushed the current scene, set the new scene as current
            if (scene == CurrentScene)
                SetScene(replacedBy);

        }

        /// <summary>
        /// Peeks at top of stack and returns the upmost Scene. (Note: if the scene is used as
        /// background scene or Current scene, the scene's main flags should be changed manually).
        /// </summary>
        /// <returns>Returns scene from top of stack if any, null if nothing is there</returns>
        public Scene PeekTopScene()
        {
            if (sceneStack.Count == 0)
                return null;

            return sceneStack.Peek();
        }

        /// <summary>
        /// Pops scene from the top of the stack. (Note: Scene's main update flag is enabled, so
        /// that the scene keeps updating after being poped. Other flags need to be set manually).
        /// </summary>
        /// <returns>Returns scene from top of stack if any; null otherwise.</returns>
        public Scene PopScene()
        {
            if (sceneStack.Count == 0)
                return null;

            Scene sc = sceneStack.Pop();

            if (mainSceneFlags.ContainsKey(sc))
            {
                byte mf = mainSceneFlags[sc];
                mf.UnsetBit(0);
            }

            removedFromStack.Add(sc);
            return sc;
        }

        /// <summary>
        /// Returns the size of the stack
        /// </summary>
        public int StackCount()
        {
            return sceneStack.Count;
        }

        /// <summary>
        /// Tells whether a scene is placed on the stack or not.
        /// </summary>
        /// <param name="scene">The scene to check for</param>
        /// <returns></returns>
        public bool StackContains(Scene scene)
        {
            return sceneStack.Contains(scene);
        }

        #endregion

        #endregion

        #endregion

        #region Rendering

        internal void UpdateSceneSizes()
        {
            RenderPosition = new Vector2(Base.ViewPadding, Base.ViewPadding/2);
            int nwid = Base.Viewport.Width;
            int nhei = Base.Viewport.Height;

            if (CurrentScene != null)
                CurrentScene.SceneTexture = new RenderTarget2D(Base.Graphics.GraphicsDevice, nwid, nhei);
            foreach (Scene sc in backgroundScenes)
            {
                sc.SceneTexture = null;
                sc.SceneTexture = new RenderTarget2D(Base.Graphics.GraphicsDevice, nwid, nhei);
            }

        }

        public RenderTarget2D RenderSceneToRenderTarget(Scene scene, RenderTarget2D tar)
        {
            if (scene == null)
                return null;

            // Set up the rendering target
            var vp = Base.Graphics.GraphicsDevice.Viewport;
            Base.Graphics.GraphicsDevice.Viewport = Base.Viewport;
            Base.Graphics.GraphicsDevice.SetRenderTarget(tar);
            Base.Graphics.GraphicsDevice.Clear(Base.ClearColor);

            // Call the render phases
            scene.BeforeRender();
            scene.Render();
            scene.AfterRender();
            scene.PostProcessing();
            scene.RenderGUI();
            scene.PostProcessingFinalize();

            // Restore the render target to screen
            Base.Graphics.GraphicsDevice.Viewport = vp;
            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
            return tar;
        }

        protected virtual void RenderCore()
        {

            if (CurrentScene == null)
                return;
            
            // Resizing the screen should be applied to all the textures

            RenderSceneToRenderTarget(CurrentScene, CurrentScene.SceneTexture);

            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
            Base.Graphics.GraphicsDevice.Viewport = Base.Viewport;
            Base.Graphics.GraphicsDevice.Clear(Base.ClearColor);

            Draw.SpriteBatch.Begin();

            Draw.SpriteBatch.Draw(CurrentScene.SceneTexture, Vector2.Zero-new Vector2(Base.ViewPadding, Base.ViewPadding / 2), Color.White);

            Draw.SpriteBatch.End();

            RenderTransition(CurrentScene);
        }

        private void RenderTransition(Scene scene)
        {
            if (currentTransition == null)
                return;
            
            currentTransition.PrepareDraw(scene);

            if (currentTransition.IsTransitionComplete())
                currentTransition = null;
        }

        #endregion

        #region Transitions

        internal void SetTransition(TransitionEffect transition)
        {
            if (currentTransition != null)
                return;
            currentTransition = transition;
        }

        #endregion

    }
}
