using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Plazma.Utilities.Graphics.Transitions;
using Plazma.Utilities.Managers;
using Plazma.Utilities.Other;
using Plazma.Utilities.OtherUtilities.Uncategorized;
using System;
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


        public enum Platforms
        {
            Windows,
            Android
        }

        #endregion

        #region Content Directory

        private static string AssemblyDirectory
        {
#if ANDROID
            get { return Path.GetDirectoryName(typeof(Base).GetTypeInfo().Assembly.Location); }
#elif !CONSOLE
            get { return Path.GetDirectoryName(Assembly.GetEntryAssembly().Location); }
#endif
    }

        public static string ContentDirectory
        {
#if PS4
            get { return Path.Combine("/app0/", Instance.Content.RootDirectory); }
#elif NSWITCH
            get { return Path.Combine("rom:/", Instance.Content.RootDirectory); }
#elif XBOXONE
            get { return Instance.Content.RootDirectory; }
#elif ANDROID
            //get { return Instance.Content.RootDirectory; }
            get { return Path.Combine(AssemblyDirectory, Instance.Content.RootDirectory); }
#else
            get { return Path.Combine(AssemblyDirectory, Instance.Content.RootDirectory); }
#endif
        }

        public static CContentManager ContentManager;

        #endregion

        #region Stuff

        private bool isDebugingApp = false;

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

        public float Scale { get { return _Scale.X; } }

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
        /// Command Console
        /// </summary>
        public static Commands Commands { get; private set; }
        /// <summary>
        /// Manager of scenes
        /// </summary>
        public static SceneManager SceneManager { get; private set; }

        public static SamplerState SamplerState { get; set; } = SamplerState.PointClamp;

        public static ScenelessObjectUpdater ScenelessManager { get; private set; }

        #endregion

        #region Screen
        /// <summary>
        /// Initial Game width
        /// </summary>
        public static int Width { get; private set; }
        /// <summary>
        /// Initial Game height
        /// </summary>
        public static int Height { get; private set; }
        /// <summary>
        /// What part of the screen takes the view width
        /// </summary>
        public static int ViewWidth { get; private set; }
        /// <summary>
        /// What part of the screen takes the view height
        /// </summary>
        public static int ViewHeight { get; private set; }
        private static bool IsResizing;
        internal static Color ClearColor;

        public static bool HasRunningTransition
        {
            get { return SceneManager.HasRunningTransition; }
        }

        public static int DeviceWidth
        {
            get
            {
                return Instance.GraphicsDevice.PresentationParameters.BackBufferWidth;
            }
        }

        public static int DeviceHeight
        {
            get
            {
                return Instance.GraphicsDevice.PresentationParameters.BackBufferHeight;
            }
        }

        // Tells us whether we swapped width with height on android devices
        private static bool _swappedDimension = false;

        public static bool SwappedScreenSizes => _swappedDimension;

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

        internal Vector2 _Scale = Vector2.One;

        public static bool MouseVisibility
        {
            get { return Instance.IsMouseVisible; }
            set
            {
                if (Instance.CurrentPlatform == Platforms.Windows)
                    Instance.IsMouseVisible = value;
            }
        }

        #endregion

        #region Scenes

        private Scene curScene
        {
            get { return SceneManager.CurrentScene; }
            set { SceneManager.CurrentScene = value; }
        }
        private Scene nextScene
        {
            get { return SceneManager.NextScene; }
            set { SceneManager.NextScene = value; }
        }
        /// <summary>
        /// Returns the current active scene. If a new scene is assigned, the scene
        /// won't be changed until the end of the current update.
        /// </summary>
        public static Scene Scene
        {
            get { return Instance.curScene; }
            set { Instance.nextScene = value; }
        }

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

        #region Platforms

        public readonly Platforms CurrentPlatform;

        #endregion

        #endregion

        #region Constructors, setters and getters

        public Base(int width = 320, int height = 180, int windowWidth = 1280, int windowHeight = 720,
            bool fullscreen = false, Platforms platform = Platforms.Windows)
        {
            Instance = this;
            SceneManager = new SceneManager();
            ScenelessManager = new ScenelessObjectUpdater();

            // Setting variables
            ClearColor = Color.Black;
            ExitCondition = ExitOnKeypressCondition.None;
            WindowTitle = Window.Title = " ";
            Width = width;
            Height = height;

#if DEBUG
            isDebugingApp = true;
#endif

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
            if (platform == Platforms.Android)
            {
                // Android platform
                Graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
                Graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
                Window.AllowUserResizing = false;
                Graphics.IsFullScreen = true;
            }
            else
            {
                // Windows platform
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
            }
#endif
            #endregion

            Content.RootDirectory = @"Content";

            IsMouseVisible = false;
            IsFixedTimeStep = false;

            CurrentPlatform = platform;

            ContentManager = new CContentManager();
            GCSettings.LatencyMode = GCLatencyMode.LowLatency;
        }

        #region Window Properties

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

                SceneManager.UpdateSceneSizes();

                IsResizing = false;
            }
        }
#endif

        
        protected void UpdateView()
        {
            float screenWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
            float screenHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

            // Get View Size
            bool viewCondition = screenWidth / Width > screenHeight / Height;

            // Different view policy for android (we want that the whole screen
            // is filled and don't have black bars on the sides)
            if (CurrentPlatform == Platforms.Android)
            {
                viewCondition = screenWidth / Width < screenHeight / Height;
                _swappedDimension = viewCondition;
            }
                

            if (viewCondition)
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

            _Scale.X = ViewWidth / (float)Width;
            _Scale.Y = ViewHeight / (float)Height;

            // Update screen matrix
            ScreenMatrix = Matrix.CreateScale(_Scale.X);
            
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

            if (SceneManager.CurrentScene != null)
                SceneManager.CurrentScene.HandleGraphicsCreate();
            if (SceneManager.NextScene != null && SceneManager.NextScene != SceneManager.CurrentScene)
                SceneManager.NextScene.HandleGraphicsCreate();
        }

        protected virtual void OnGraphicsReset(object sender, EventArgs e)
        {
            UpdateView();

            if (SceneManager.CurrentScene != null)
                SceneManager.CurrentScene.HandleGraphicsReset();
            if (SceneManager.NextScene != null && SceneManager.NextScene != SceneManager.CurrentScene)
                SceneManager.NextScene.HandleGraphicsReset();

            if (TouchSupportEnabled)
                onResetTouchInputReset();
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
                float tx = (float)Instance.GraphicsDevice.PresentationParameters.BackBufferWidth / (float)Width;
                float ty = (float)Instance.GraphicsDevice.PresentationParameters.BackBufferHeight / (float)Height;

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
            SceneManager.UpdateSceneSizes();
            IsResizing = false;
#endif
        }

        #endregion

#endregion

        #region Overriden

        protected override void Initialize()
        {
            base.Initialize();

            { // This is just for initializing stuff
                int initGAccess = GAccess.SolidTag.ID;
                Scheduler.ScheduleOnce(0.001f, t => { }); // Shouldn't do anything but initialize the scheduler
                GlobalControllerManager.AddController(ScenelessManager);
            }
            Input.Update();
            Tracker.Initialize();
            Commands = new Commands();
        }

        protected override void OnActivated(object sender, EventArgs args)
        {
            base.OnActivated(sender, args);

            if (SceneManager.CurrentScene != null)
                SceneManager.CurrentScene.GainFocus();
        }

        protected override void OnDeactivated(object sender, EventArgs args)
        {
            base.OnDeactivated(sender, args);

            if (SceneManager.CurrentScene != null)
                SceneManager.CurrentScene.LoseFocus();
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
            
            Input.Update();

            if (CheckExitCondition())
            {
                Exit();
                return;
            }

            // Update the global controllers
            GlobalControllerManager.UpdateAll();

            // Update all scenes
            SceneManager.SceneManagerLifeCycle(gameTime);
            
            base.Update(gameTime);
        }

        protected override void OnExiting(object sender, EventArgs args)
        {
            base.OnExiting(sender, args);

        }

        protected override void Draw(GameTime gameTime)
        {
            
            SceneManager.SceneManagerDrawCycle();
            base.Draw(gameTime);

            // Draw the console
            if (Commands.Open && isDebugingApp)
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

        #region Setter functions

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
            Input.Touch.EnableTouchSupport();
        }

        public void ExitAppOnKeypress(ExitOnKeypressCondition condition)
        {
            ExitCondition = condition;
        }


#endregion

        private bool CheckExitCondition()
        {
            bool isTrue = false;

            switch (ExitCondition)
            {
                case ExitOnKeypressCondition.ExitOnEscapeKeypress:
                    if (Input.IsKeyPressed(Keys.Escape))
                        isTrue = true;
                    break;
                case ExitOnKeypressCondition.ExitOnShiftEscapeKeypress:
                    if (Input.IsShiftDown() && Input.IsKeyPressed(Keys.Escape))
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

        /// <summary>
        /// Adds an assembly manually instead of searching for it via the entry assembly (which
        /// returns null on Android). Should be called before the Game's Initialize method.
        /// </summary>
        /// <param name="assembly">The assembly to add</param>
        public static void AddAssemblyManually(Assembly assembly)
        {
            Tracker.AddAssemblyManually(assembly);
        }

        #endregion

        #region Base utility functions

        #region Scene functions

        public static void SetScene(Scene scene)
        {
            SceneManager.SetScene(scene);
        }

        public static void SetTransition(TransitionEffect transition)
        {
            SceneManager.SetTransition(transition);
        }

#endregion

        #region Debug functions

        /// <summary>
        /// Checks whether we are in debug mode or not
        /// </summary>
        public bool GetDebugState()
        {
            return IsDebugOn && isDebugingApp;
        }

        /// <summary>
        /// Checks whether we are in UI debug mode or not
        /// </summary>
        public bool GetDebugUIState()
        {
            return IsUIDebugOn && isDebugingApp;
        }

        /// <summary>
        /// Checks whether we are in the debug mode for the app or not.
        /// </summary>
        public bool IsAppInDebugMode()
        {
            return isDebugingApp;
        }

#endregion

        
#endregion

#endregion
       
    }

}
