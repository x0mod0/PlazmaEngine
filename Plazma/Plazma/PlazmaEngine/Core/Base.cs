using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Plazma.Interfaces;
using Plazma.Interfaces.CoroutinesAndTimers;
using Plazma.Utilities.CoroutinesAndTimers;
using Plazma.Utilities.Managers;
using Plazma.Utilities.Other;
using Plazma.Utilities.Universal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime;

namespace Plazma
{
    public class Base : Game
    {
        
        #region Fields

        #region Internal enums

        public enum ExitOnKeypressCondition
        {
            None = 0,
            ExitOnEscapeKeypress,
            ExitOnShiftEscapeKeypress
        }

        #endregion

        #region Content Directory
#if !CONSOLE
        private static string AssemblyDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
#endif
        public static string ContentDirectory
        {
#if PS4
            get { return Path.Combine("/app0/", Instance.Content.RootDirectory); }
#elif NSWITCH
            get { return Path.Combine("rom:/", Instance.Content.RootDirectory); }
#elif XBOXONE
            get { return Instance.Content.RootDirectory; }
#else
            get { return Path.Combine(AssemblyDirectory, Instance.Content.RootDirectory); }
#endif
        }
        #endregion

        #region Stuff

        /// <summary>
        /// The title placed at the top of the window
        /// </summary>
        public string WindowTitle { get; protected set; }
        /// <summary>
        /// The version of the engine
        /// </summary>
        public Version Version;
        /// <summary>
        /// Flag that is set to true once the Touch support is enabled
        /// </summary>
        public bool TouchSupportEnabled { get; protected set; }
        /// <summary>
        /// Flag that tells whether the app should be closed after the Escape key is pressed, Shift+Escape key, or not.
        /// </summary>
        ExitOnKeypressCondition ExitCondition;
        /// <summary>
        /// Flat that tells whether we are in the debug mode in app.
        /// </summary>
        internal bool IsDebugOn = false;
        /// <summary>
        /// Flag that tells wherer we are in the ui debug mode in app.
        /// </summary>
        internal bool IsUIDebugOn = false;

        #endregion

        #region References

        /// <summary>
        /// The Base instance handler.
        /// </summary>
        public static Base Instance;
        /// <summary>
        /// The Graphics Device Manager handler. All drawing is done through it.
        /// </summary>
        public static GraphicsDeviceManager Graphics;
        /// <summary>
        /// Timer manager for scheduling timed actions.
        /// </summary>
        TimerManager timerManager;
        /// <summary>
        /// Coroutine manager for creating coroutines.
        /// </summary>
        CoroutineManager coroutineManager;
        /// <summary>
        /// Command Console
        /// </summary>
        public static Commands Commands { get; private set; }
        /// <summary>
        /// Reference towards the currently active scene transition
        /// </summary>
        
        #endregion

        #region Screen
        public static int Width { get; private set; }
        public static int Height { get; private set; }
        public static int ViewWidth { get; private set; }
        public static int ViewHeight { get; private set; }
        private static bool IsResizing;
        private static Color ClearColor;
        #endregion

        #region View
        private static int viewPadding = 0;
        public static int ViewPadding
        {
            get { return viewPadding; }
            set
            {
                viewPadding = value;
                Instance.UpdateView();
            }
        }
        public static Viewport Viewport { get; private set; }
        public static Matrix ScreenMatrix;
        #endregion

        #region Scenes

        private Scene curScene;
        private Scene nextScene;
        /// <summary>
        /// Returns the current active scene. If a new scene is assigned, the scene
        /// won't be changed until the end of the current update.
        /// </summary>
        public static Scene Scene
        {
            get { return Instance.curScene; }
            set { Instance.nextScene = value; }
        }
        private static Stack<Scene> sceneStack;

        #endregion

        #region Time

        /// <summary>
        /// The scaled delta time (DeltaTime = RawDeltaTime*TimeRate).
        /// </summary>
        public static float DeltaTime { get; private set; }
        /// <summary>
        /// The raw (unscaled) delta time (DeltaTime = RawDeltaTime*TimeRate).
        /// </summary>
        public static float RawDeltaTime { get; private set; }
        /// <summary>
        /// The delta time rate multiplier (DeltaTime = RawDeltaTime*TimeRate).
        /// </summary>
        public static float TimeRate = 1f;
        public static float FreezeTimer;
        public static int FPS;
        private TimeSpan counterElapsed = TimeSpan.Zero;
        private int fpsCounter = 0;

        #endregion

        #endregion

        #region Constructors, setters and getters

        public Base(int width = 320, int height = 180, int windowWidth = 1280, int windowHeight = 720, bool fullscreen = false)
        {
            Instance = this;

            // Setting variables
            ClearColor = Color.Black;
            ExitCondition = ExitOnKeypressCondition.None;
            WindowTitle = Window.Title = " ";
            Width = width;
            Height = height;

            #region Setup the Graphics device manager and displaying

            // Setup for the GD manager
            Graphics = new GraphicsDeviceManager(this)
            {
                SynchronizeWithVerticalRetrace = true,
                PreferMultiSampling = false,
                GraphicsProfile = GraphicsProfile.HiDef,
                PreferredBackBufferFormat = SurfaceFormat.Color,
                PreferredDepthStencilFormat = DepthFormat.Depth24Stencil8
            };
            Graphics.DeviceReset += OnGraphicsReset;
            Graphics.DeviceCreated += OnGraphicsCreate;
            Graphics.ApplyChanges();

#if PS4 || XBOXONE
            Graphics.PreferredBackBufferWidth = 1920;
            Graphics.PreferredBackBufferHeight = 1080;
#elif NSWITCH
            Graphics.PreferredBackBufferWidth = 1280;
            Graphics.PreferredBackBufferHeight = 720;
#else
            Window.AllowUserResizing = true;
            Window.ClientSizeChanged += OnClientSizeChanged;

            if (fullscreen)
            {
                Graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                Graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
                Graphics.IsFullScreen = true;
            }
            else
            {
                Graphics.PreferredBackBufferWidth = windowWidth;
                Graphics.PreferredBackBufferHeight = windowHeight;
                Graphics.IsFullScreen = false;
            }
#endif
            #endregion

            // Create the required controllers
            timerManager = new TimerManager();
            coroutineManager = new CoroutineManager();

            // Add the controllers to the list so they can be updated
            GlobalControllerManager.AddController(timerManager);
            GlobalControllerManager.AddController(coroutineManager);

            sceneStack = new Stack<Scene>();
            Content.RootDirectory = @"Content";

            IsMouseVisible = false;
            IsFixedTimeStep = false;

            GCSettings.LatencyMode = GCLatencyMode.LowLatency;
        }

        public void SetWindowTitle(string title)
        {
            WindowTitle = Window.Title = title;
            
        }

        public void SetClearColor(Color color)
        {
            ClearColor = color;
        }

        public void SetMouseVisibility(bool visible = true)
        {
            IsMouseVisible = visible;
        }

        /// <summary>
        /// Used internaly to set the touch support flag on. For enabling touch support call
        /// the method EnableTouchSupport();
        /// </summary>
        /// <param name="enabled"></param>
        internal void SetTouchSupport(bool enabled)
        {
            TouchSupportEnabled = enabled;
        }

        /// <summary>
        /// Enables touch support for mobile devices.
        /// </summary>
        public void EnableTouchSupport()
        {
            Input.touch.enableTouchSupport();
        }

        public void ExitAppOnKeypress(ExitOnKeypressCondition condition)
        {
            ExitCondition = condition;
        }

        public int WindowWidth
        {
            get
            {
                return Base.Instance.Window.ClientBounds.Width;
            }
        }

        public int WindowHeight
        {
            get
            {
                return Base.Instance.Window.ClientBounds.Height;
            }
        }

        #endregion

        #region Functions

        #region Screen Drawing

#if !CONSOLE
        protected virtual void OnClientSizeChanged(object sender, EventArgs e)
        {
            if (Window.ClientBounds.Width > 0 && Window.ClientBounds.Height > 0 && !IsResizing)
            {
                IsResizing = true;

                Graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
                Graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;
                UpdateView();

                IsResizing = false;
            }
        }
#endif

        protected void UpdateView()
        {
            float screenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
            float screenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

            // Get View Size
            if (screenWidth / Width > screenHeight / Height)
            {
                ViewWidth = (int)(screenHeight / Height * Width);
                ViewHeight = (int)screenHeight;
            }
            else
            {
                ViewWidth = (int)screenWidth;
                ViewHeight = (int)(screenWidth / Width * Height);
            }

            // Apply View Padding
            var aspect = ViewHeight / (float)ViewWidth;
            ViewWidth -= ViewPadding * 2;
            ViewHeight -= (int)(aspect * ViewPadding * 2);

            // Update screen matrix
            ScreenMatrix = Matrix.CreateScale(ViewWidth / (float)Width);
            //ScreenMatrix = Matrix.CreateScale(ViewWidth / (float)Width, ViewHeight / (float)Height, 1.0f);

            // Update the viewport
            Viewport = new Viewport
            {
                X = (int)(screenWidth / 2 - ViewWidth / 2),
                Y = (int)(screenHeight / 2 - ViewHeight / 2),
                Width = ViewWidth,
                Height = ViewHeight,
                MinDepth = 0,
                MaxDepth = 1
            };
        }

        protected virtual void OnGraphicsCreate(object sender, EventArgs e)
        {
            UpdateView();

            if (curScene != null)
                curScene.HandleGraphicsCreate();
            if (nextScene != null && nextScene != curScene)
                nextScene.HandleGraphicsCreate();
        }

        protected virtual void OnGraphicsReset(object sender, EventArgs e)
        {
            UpdateView();

            if (curScene != null)
                curScene.HandleGraphicsReset();
            if (nextScene != null && nextScene != curScene)
                nextScene.HandleGraphicsReset();

            if (TouchSupportEnabled)
                onResetTouchInputReset();
        }

        protected virtual void RenderCore()
        {
            
            if (curScene != null)
                curScene.BeforeRender();

            GraphicsDevice.SetRenderTarget(null);
            GraphicsDevice.Viewport = Viewport;
            GraphicsDevice.Clear(ClearColor);

            if (curScene != null)
            {
                curScene.Render();
                curScene.AfterRender();
            }
            
        }

        internal void onResetTouchInputReset()
        {
#if !FNA
            TouchPanel.DisplayWidth = Instance.GraphicsDevice.Viewport.Width;
            TouchPanel.DisplayHeight = Instance.GraphicsDevice.Viewport.Height;
            TouchPanel.DisplayOrientation = Instance.GraphicsDevice.PresentationParameters.DisplayOrientation;
#endif
        }

        public static Vector2 TargetResolutionScale
        {
            get
            {
                float tx = (Graphics.PreferredBackBufferWidth * 1.0f) / (Width * 1f);
                float ty = (Graphics.PreferredBackBufferHeight * 1.0f) / (Height * 1f);
                return new Vector2(tx, ty);
            }
        }

        #region View

        public static void SetWindowed(int width, int height)
        {
#if !CONSOLE
            if (width > 0 && height > 0)
            {
                IsResizing = true;
                Graphics.PreferredBackBufferWidth = width;
                Graphics.PreferredBackBufferHeight = height;
                Graphics.IsFullScreen = false;
                Graphics.ApplyChanges();
                Console.WriteLine("WINDOW-" + width + "x" + height);
                IsResizing = false;
            }
#endif
        }

        public static void SetFullscreen()
        {
#if !CONSOLE
            IsResizing = true;
            Graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            Graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            Graphics.IsFullScreen = true;
            Graphics.ApplyChanges();
            Console.WriteLine("FULLSCREEN");
            IsResizing = false;
#endif
        }

        #endregion

        #endregion

        #region Overriden

        protected override void OnActivated(object sender, EventArgs args)
        {
            base.OnActivated(sender, args);

            if (curScene != null)
                curScene.GainFocus();
        }

        protected override void OnDeactivated(object sender, EventArgs args)
        {
            base.OnDeactivated(sender, args);

            if (curScene != null)
                curScene.LoseFocus();
        }

        protected override void Initialize()
        {
            base.Initialize();

            { // This is just for initializing stuff
                int initGAccess = GAccess.SolidTag.ID;
            }
            Input.update();
            Tracker.Initialize();
            Commands = new Commands();
        }

        protected override void LoadContent()
        {
            base.LoadContent();
            Plazma.Draw.Initialize(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            RawDeltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            DeltaTime = RawDeltaTime * TimeRate;
            
            Input.update();

            if (CheckExitCondition())
            {
                Exit();
                return;
            }

            // Update the global controllers
            GlobalControllerManager.UpdateAll();

            #region Scenes

            //Update current scene
            if (FreezeTimer > 0)
                FreezeTimer = Math.Max(FreezeTimer - RawDeltaTime, 0);
            else if (curScene != null)
            {

                curScene.BeforeUpdate();
                curScene.Update();
                curScene.AfterUpdate();

            }

            //Debug Console
            if (Commands.Open)
                Commands.UpdateOpen();
            else if (Commands.Enabled)
                Commands.UpdateClosed();

            //Changing scenes
            if (curScene != nextScene)
            {
                var lastScene = curScene;
                if (curScene != null)
                    curScene.End();
                curScene = nextScene;
                OnSceneTransition(lastScene, nextScene);
                if (curScene != null && !curScene.hasBegun)
                    curScene.Begin();
            }
            
            #endregion

            base.Update(gameTime);
        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

        }

        protected override void Draw(GameTime gameTime)
        {
            RenderCore();
            base.Draw(gameTime);

            // Draw the console
            if (Commands.Open)
                Commands.Render();

            // Frame couunting
            fpsCounter++;
            counterElapsed += gameTime.ElapsedGameTime;
            if (counterElapsed >= TimeSpan.FromSeconds(1))
            {
#if DEBUG
                Window.Title = WindowTitle + " " + fpsCounter.ToString() + " fps - " + (GC.GetTotalMemory(false) / 1048576f).ToString("F") + " MB";
#endif
                FPS = fpsCounter;
                fpsCounter = 0;
                counterElapsed -= TimeSpan.FromSeconds(1);
            }

        }

        #endregion

        #region Uncategorized

        private bool CheckExitCondition()
        {
            bool isTrue = false;

            switch (ExitCondition)
            {
                case ExitOnKeypressCondition.ExitOnEscapeKeypress:
                    if (Input.isKeyPressed(Keys.Escape))
                        isTrue = true;
                    break;
                case ExitOnKeypressCondition.ExitOnShiftEscapeKeypress:
                    if (Input.isShiftDown() && Input.isKeyPressed(Keys.Escape))
                        isTrue = true;
                    break;
            }

            return isTrue;
        }

        public void RunWithLogging()
        {
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                ErrorLogger.Write(ex);
                ErrorLogger.Open();
            }
        }

        protected virtual void OnSceneTransition(Scene from, Scene to)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();

            TimeRate = 1f;
        }

        #endregion

        #region Base utility functions

        #region Scene functions
        
        public void SetScene(Scene scene)
        {
            Scene = scene;
        }

        public void PushScene(Scene scene)
        {
            scene.DestroySelf = false;
            sceneStack.Push(scene);
        }

        public Scene PopScene()
        {
            if (SceneCount() > 0)
            {
                var scene = sceneStack.Pop();
                scene.DestroySelf = true;
                return scene;
            }

            return null;
        }

        public Scene PeekScene()
        {
            var ps =  sceneStack.Peek();
            ps.DestroySelf = true;
            return ps;
        }

        public bool ContainsScene(Scene scene)
        {
            return sceneStack.Contains(scene);
        }

        public int SceneCount()
        {
            return sceneStack.Count;
        }

        #endregion

        #region Scheduling and coroutines

        public static ITimer ScheduleOnce(float timeInSeconds, Action<ITimer> action)
        {
            return Instance.timerManager.schedule(timeInSeconds, false, null, action);
        }

        public static ITimer ScheduleOnce(float timeInSeconds, object context, Action<ITimer> action)
        {
            return Instance.timerManager.schedule(timeInSeconds, false, context, action);
        }

        public static ITimer Schedule(float timeInSeconds, bool repeats, Action<ITimer> action)
        {
                return Instance.timerManager.schedule(timeInSeconds, repeats, null, action);
        }
        
        public static ITimer Schedule(float timeInSeconds, bool repeats, object context, Action<ITimer> action)
        {
            return Instance.timerManager.schedule(timeInSeconds, repeats, context, action);
        }

        public static ICoroutine StartCoroutine(IEnumerator enumerator)
        {
            return Instance.coroutineManager.startCoroutine(enumerator);
        }

        #endregion

        #region Executing actions over time

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime(float time, Action action)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke();
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T>(float time, Action<T> action, T arg)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T1,T2>(float time, Action<T1,T2> action, T1 arg1, T2 arg2)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg1,arg2);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T1, T2, T3>(float time, Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg1, arg2, arg3);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<R>(float time, Func<R> action)
        {
            float elapsed = 0f;
            R result = default(R);
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke();
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T,R>(float time, Func<T,R> action, T arg)
        {
            float elapsed = 0f;
            R result = default(R);
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T1, T2, R>(float time, Func<T1, T2, R> action, T1 arg1, T2 arg2)
        {
            float elapsed = 0f;
            R result = default(R);
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg1, arg2);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T1, T2, T3, R>(float time, Func<T1, T2, T3, R> action, T1 arg1, T2 arg2, T3 arg3)
        {
            float elapsed = 0f;
            R result = default(R);
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg1, arg2, arg3);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        #endregion

        /// <summary>
        /// Checks whether we are in debug mode or not
        /// </summary>
        public bool GetDebugState()
        {
            return IsDebugOn;
        }

        /// <summary>
        /// Checks whether we are in UI debug mode or not
        /// </summary>
        public bool GetDebugUIState()
        {
            return IsUIDebugOn;
        }

        #endregion

        #endregion
        
    }

}
