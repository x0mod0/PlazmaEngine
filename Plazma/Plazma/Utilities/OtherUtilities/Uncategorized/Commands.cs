using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Plazma.Utilities.Other
{
    public class Commands
    {

        #region Fields

        #region Original
        private const float UNDERSCORE_TIME = .5f;
        private const float REPEAT_DELAY = .5f;
        private const float REPEAT_EVERY = 1 / 30f;
        private const float OPACITY = .8f;

        public bool Enabled = true;
        public bool Open;
        public Action[] FunctionKeyActions { get; private set; }

        private Dictionary<string, CommandInfo> commands;
        private List<string> sorted;

        private KeyboardState oldState;
        private KeyboardState currentState;
        private string currentText = "";
        private List<Line> drawCommands;
        private bool underscore;
        private float underscoreCounter;
        private List<string> commandHistory;
        private int seekIndex = -1;
        private int tabIndex = -1;
        private string tabSearch;
        private float repeatCounter = 0;
        private Keys? repeatKey = null;
        private bool canOpen;

        private struct Line
        {
            public string Text;
            public Color Color;

            public Line(string text)
            {
                Text = text;
                Color = Color.White;
            }

            public Line(string text, Color color)
            {
                Text = text;
                Color = color;
            }
        }
        #endregion

        #region Additional

        Color ConsoleColor = Color.Black;
        Color TextColor = Color.White;

        #endregion

        #endregion

        public Commands()
        {
            commandHistory = new List<string>();
            drawCommands = new List<Line>();
            commands = new Dictionary<string, CommandInfo>();
            sorted = new List<string>();
            FunctionKeyActions = new Action[12];

            BuildCommandsList();
        }

        #region Log functions

        public void Log(object obj, Color color)
        {
            string str = obj.ToString();

            //Newline splits
            if (str.Contains("\n"))
            {
                var all = str.Split('\n');
                foreach (var line in all)
                    Log(line, color);
                return;
            }

            //Split the string if you overlow horizontally
            int maxWidth = Base.Instance.Window.ClientBounds.Width - 40;
            while (Draw.DefaultFont.MeasureString(str).X > maxWidth)
            {
                int split = -1;
                for (int i = 0; i < str.Length; i++)
                {
                    if (str[i] == ' ')
                    {
                        if (Draw.DefaultFont.MeasureString(str.Substring(0, i)).X <= maxWidth)
                            split = i;
                        else
                            break;
                    }
                }

                if (split == -1)
                    break;

                drawCommands.Insert(0, new Line(str.Substring(0, split), color));
                str = str.Substring(split + 1);
            }

            drawCommands.Insert(0, new Line(str, color));

            //Don't overflow top of window
            int maxCommands = (Base.Instance.Window.ClientBounds.Height - 100) / 30;
            while (drawCommands.Count > maxCommands)
                drawCommands.RemoveAt(drawCommands.Count - 1);
        }

        public void Log(object obj)
        {
            Log(obj, Color.White);
        }

        #endregion

        #region Console Behaviour

        #region Updating and Rendering

        #region Updating

        internal void UpdateClosed()
        {
            if (!canOpen)
                canOpen = true;
            else if (Input.IsKeyPressed(Keys.OemTilde, Keys.Oem8))
            { 
                Open = true;
                currentState = Keyboard.GetState();
            }

            for (int i = 0; i < FunctionKeyActions.Length; i++)
                if (Input.IsKeyPressed((Keys)(Keys.F1 + i)))
                    ExecuteFunctionKeyAction(i);
        }

        internal void UpdateOpen()
        {
            oldState = currentState;
            currentState = Keyboard.GetState();

            underscoreCounter += Base.DeltaTime;
            while (underscoreCounter >= UNDERSCORE_TIME)
            {
                underscoreCounter -= UNDERSCORE_TIME;
                underscore = !underscore;
            }

            if (repeatKey.HasValue)
            {
                if (currentState[repeatKey.Value] == KeyState.Down)
                {
                    repeatCounter += Base.DeltaTime;

                    while (repeatCounter >= REPEAT_DELAY)
                    {
                        HandleKey(repeatKey.Value);
                        repeatCounter -= REPEAT_EVERY;
                    }
                }
                else
                    repeatKey = null;
            }

            foreach (Keys key in currentState.GetPressedKeys())
            {
                if (oldState[key] == KeyState.Up)
                {
                    HandleKey(key);
                    break;
                }
            }
        }

        #endregion

        #region Input handing

        private void HandleKey(Keys key)
        {
            if (key != Keys.Tab && key != Keys.LeftShift && key != Keys.RightShift && key != Keys.RightAlt && key != Keys.LeftAlt && key != Keys.RightControl && key != Keys.LeftControl)
                tabIndex = -1;

            if (key != Keys.OemTilde && key != Keys.Oem8 && key != Keys.Enter && repeatKey != key)
            {
                repeatKey = key;
                repeatCounter = 0;
            }

            /// Handle input
            switch (key)
            {
                default:
                    if (key.ToString().Length == 1)
                    {
                        if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                            currentText += key.ToString();
                        else
                            currentText += key.ToString().ToLower();
                    }
                    break;

                case (Keys.D1):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '!';
                    else
                        currentText += '1';
                    break;
                case (Keys.D2):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '@';
                    else
                        currentText += '2';
                    break;
                case (Keys.D3):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '#';
                    else
                        currentText += '3';
                    break;
                case (Keys.D4):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '$';
                    else
                        currentText += '4';
                    break;
                case (Keys.D5):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '%';
                    else
                        currentText += '5';
                    break;
                case (Keys.D6):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '^';
                    else
                        currentText += '6';
                    break;
                case (Keys.D7):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '&';
                    else
                        currentText += '7';
                    break;
                case (Keys.D8):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '*';
                    else
                        currentText += '8';
                    break;
                case (Keys.D9):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '(';
                    else
                        currentText += '9';
                    break;
                case (Keys.D0):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += ')';
                    else
                        currentText += '0';
                    break;
                case (Keys.OemComma):
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '<';
                    else
                        currentText += ',';
                    break;
                case Keys.OemPeriod:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '>';
                    else
                        currentText += '.';
                    break;
                case Keys.OemQuestion:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '?';
                    else
                        currentText += '/';
                    break;
                case Keys.OemSemicolon:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += ':';
                    else
                        currentText += ';';
                    break;
                case Keys.OemQuotes:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '"';
                    else
                        currentText += '\'';
                    break;
                case Keys.OemBackslash:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '|';
                    else
                        currentText += '\\';
                    break;
                case Keys.OemOpenBrackets:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '{';
                    else
                        currentText += '[';
                    break;
                case Keys.OemCloseBrackets:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '}';
                    else
                        currentText += ']';
                    break;
                case Keys.OemMinus:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '_';
                    else
                        currentText += '-';
                    break;
                case Keys.OemPlus:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                        currentText += '+';
                    else
                        currentText += '=';
                    break;

                case Keys.Space:
                    currentText += " ";
                    break;
                case Keys.Back:
                    if (currentText.Length > 0)
                        currentText = currentText.Substring(0, currentText.Length - 1);
                    break;
                case Keys.Delete:
                    currentText = "";
                    break;

                case Keys.Up:
                    if (seekIndex < commandHistory.Count - 1)
                    {
                        seekIndex++;
                        currentText = string.Join(" ", commandHistory[seekIndex]);
                    }
                    break;
                case Keys.Down:
                    if (seekIndex > -1)
                    {
                        seekIndex--;
                        if (seekIndex == -1)
                            currentText = "";
                        else
                            currentText = string.Join(" ", commandHistory[seekIndex]);
                    }
                    break;

                case Keys.Tab:
                    if (currentState[Keys.LeftShift] == KeyState.Down || currentState[Keys.RightShift] == KeyState.Down)
                    {
                        if (tabIndex == -1)
                        {
                            tabSearch = currentText;
                            FindLastTab();
                        }
                        else
                        {
                            tabIndex--;
                            if (tabIndex < 0 || (tabSearch != "" && sorted[tabIndex].IndexOf(tabSearch) != 0))
                                FindLastTab();
                        }
                    }
                    else
                    {
                        if (tabIndex == -1)
                        {
                            tabSearch = currentText;
                            FindFirstTab();
                        }
                        else
                        {
                            tabIndex++;
                            if (tabIndex >= sorted.Count || (tabSearch != "" && sorted[tabIndex].IndexOf(tabSearch) != 0))
                                FindFirstTab();
                        }
                    }
                    if (tabIndex != -1)
                        currentText = sorted[tabIndex];
                    break;

                case Keys.F1:
                case Keys.F2:
                case Keys.F3:
                case Keys.F4:
                case Keys.F5:
                case Keys.F6:
                case Keys.F7:
                case Keys.F8:
                case Keys.F9:
                case Keys.F10:
                case Keys.F11:
                case Keys.F12:
                    ExecuteFunctionKeyAction((int)(key - Keys.F1));
                    break;

                case Keys.Enter:
                    if (currentText.Length > 0)
                        EnterCommand();
                    break;

                case Keys.Oem8:
                case Keys.OemTilde:
                    Open = canOpen = false;
                    break;
            }
        }

        private void EnterCommand()
        {
            string[] data = currentText.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (commandHistory.Count == 0 || commandHistory[0] != currentText)
                commandHistory.Insert(0, currentText);
            drawCommands.Insert(0, new Line(currentText, Color.Aqua));
            currentText = "";
            seekIndex = -1;

            string[] args = new string[data.Length - 1];
            for (int i = 1; i < data.Length; i++)
                args[i - 1] = data[i];
            ExecuteCommand(data[0].ToLower(), args);
        }

        private void FindFirstTab()
        {
            for (int i = 0; i < sorted.Count; i++)
            {
                if (tabSearch == "" || sorted[i].IndexOf(tabSearch) == 0)
                {
                    tabIndex = i;
                    break;
                }
            }
        }

        private void FindLastTab()
        {
            for (int i = 0; i < sorted.Count; i++)
                if (tabSearch == "" || sorted[i].IndexOf(tabSearch) == 0)
                    tabIndex = i;
        }

        #endregion

        internal void Render()
        {
            int screenWidth = Base.ViewWidth;
            int screenHeight = Base.ViewHeight;

            Draw.SpriteBatch.Begin();

            Draw.Rect(10, screenHeight - 50, screenWidth - 20, 40, ConsoleColor * OPACITY);
            if (underscore)
                Draw.SpriteBatch.DrawString(Draw.DefaultFont, ">" + currentText + "_", new Vector2(20, screenHeight - 42), TextColor);
            else
                Draw.SpriteBatch.DrawString(Draw.DefaultFont, ">" + currentText, new Vector2(20, screenHeight - 42), TextColor);

            if (drawCommands.Count > 0)
            {
                int height = 10 + (30 * drawCommands.Count);
                Draw.Rect(10, screenHeight - height - 60, screenWidth - 20, height, ConsoleColor * OPACITY);
                for (int i = 0; i < drawCommands.Count; i++)
                    Draw.SpriteBatch.DrawString(Draw.DefaultFont, drawCommands[i].Text, new Vector2(20, screenHeight - 92 - (30 * i)), drawCommands[i].Color);
            }

            Draw.SpriteBatch.End();
        }

        #endregion

        #region Execute

        public void ExecuteCommand(string command, string[] args)
        {
            if (commands.ContainsKey(command))
                commands[command].Action(args);
            else
                Log("Command '" + command + "' not found! Type 'help' for list of commands", Color.Yellow);
        }

        public void ExecuteFunctionKeyAction(int num)
        {
            if (FunctionKeyActions[num] != null)
                FunctionKeyActions[num]();
        }

        #endregion

        #region Parse Commands

        private void BuildCommandsList()
        {
#if !CONSOLE
            //Check Plazma for Commands
            foreach (var type in Assembly.GetCallingAssembly().GetTypes())
                foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                    ProcessMethod(method);

            // Check the calling assembly for Commands
            // NOTE: This may be removed in future, but it works for now only on windows
            // as the Commands class is not partial, so this is redundant
            if (Base.Instance.CurrentPlatform == Base.Platforms.Windows)
            {
                foreach (var type in Assembly.GetEntryAssembly().GetTypes())
                    foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                        ProcessMethod(method);
            }

            //Maintain the sorted command list
            foreach (var command in commands)
                sorted.Add(command.Key);
            sorted.Sort();
#endif
        }

        private void ProcessMethod(MethodInfo method)
        {
            Command attr = null;
            {
                var attrs = method.GetCustomAttributes(typeof(Command), false);
                if (attrs.Length > 0)
                    attr = attrs[0] as Command;
            }

            if (attr != null)
            {
                if (!method.IsStatic)
                    throw new Exception(method.DeclaringType.Name + "." + method.Name + " is marked as a command, but is not static");
                else
                {
                    CommandInfo info = new CommandInfo();
                    info.Help = attr.Help;
                    info.Description = attr.Description;
                    info.IsListed = attr.isListed;

                    var parameters = method.GetParameters();
                    var defaults = new object[parameters.Length];
                    string[] usage = new string[parameters.Length];

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        var p = parameters[i];
                        usage[i] = p.Name + ":";

                        if (p.ParameterType == typeof(string))
                            usage[i] += "string";
                        else if (p.ParameterType == typeof(int))
                            usage[i] += "int";
                        else if (p.ParameterType == typeof(float))
                            usage[i] += "float";
                        else if (p.ParameterType == typeof(bool))
                            usage[i] += "bool";
                        else
                            throw new Exception(method.DeclaringType.Name + "." + method.Name + " is marked as a command, but has an invalid parameter type. Allowed types are: string, int, float, and bool");

                        if (p.DefaultValue == DBNull.Value)
                            defaults[i] = null;
                        else if (p.DefaultValue != null)
                        {
                            defaults[i] = p.DefaultValue;
                            if (p.ParameterType == typeof(string))
                                usage[i] += "=\"" + p.DefaultValue + "\"";
                            else
                                usage[i] += "=" + p.DefaultValue;
                        }
                        else
                            defaults[i] = null;
                    }

                    if (usage.Length == 0)
                        info.Usage = "";
                    else
                        info.Usage = "[" + string.Join(" ", usage) + "]";

                    info.Action = (args) =>
                    {
                        if (parameters.Length == 0)
                            InvokeMethod(method);
                        else
                        {
                            object[] param = (object[])defaults.Clone();

                            for (int i = 0; i < param.Length && i < args.Length; i++)
                            {
                                if (parameters[i].ParameterType == typeof(string))
                                    param[i] = ArgString(args[i]);
                                else if (parameters[i].ParameterType == typeof(int))
                                    param[i] = ArgInt(args[i]);
                                else if (parameters[i].ParameterType == typeof(float))
                                    param[i] = ArgFloat(args[i]);
                                else if (parameters[i].ParameterType == typeof(bool))
                                    param[i] = ArgBool(args[i]);
                            }

                            InvokeMethod(method, param);
                        }
                    };

                    commands[attr.Name] = info;
                }
            }
        }

        private void InvokeMethod(MethodInfo method, object[] param = null)
        {
            try
            {
                method.Invoke(null, param);
            }
            catch (Exception e)
            {
                Base.Commands.Log(e.InnerException.Message, Color.Yellow);
                LogStackTrace(e.InnerException.StackTrace);
            }
        }

        private void LogStackTrace(string stackTrace)
        {
            foreach (var call in stackTrace.Split('\n'))
            {
                string log = call;

                //Remove File Path
                {
                    var from = log.LastIndexOf(" in ") + 4;
                    var to = log.LastIndexOf('\\') + 1;
                    if (from != -1 && to != -1)
                        log = log.Substring(0, from) + log.Substring(to);
                }

                //Remove arguments list
                {
                    var from = log.IndexOf('(') + 1;
                    var to = log.IndexOf(')');
                    if (from != -1 && to != -1)
                        log = log.Substring(0, from) + log.Substring(to);
                }

                //Space out the colon line number
                var colon = log.LastIndexOf(':');
                if (colon != -1)
                    log = log.Insert(colon + 1, " ").Insert(colon, " ");

                log = log.TrimStart();
                log = "-> " + log;

                Base.Commands.Log(log, Color.White);
            }
        }

        private struct CommandInfo
        {
            public Action<string[]> Action;
            public string Help;
            public string Usage;
            public string Description;
            public bool IsListed;
        }

        #region Parsing Arguments

        private static string ArgString(string arg)
        {
            if (arg == null)
                return "";
            else
                return arg;
        }

        private static bool ArgBool(string arg)
        {
            if (arg != null)
                return !(arg == "0" || arg.ToLower() == "false" || arg.ToLower() == "f");
            else
                return false;
        }

        private static int ArgInt(string arg)
        {
            try
            {
                return Convert.ToInt32(arg);
            }
            catch
            {
                return 0;
            }
        }

        private static float ArgFloat(string arg)
        {
            try
            {
                return Convert.ToSingle(arg);
            }
            catch
            {
                return 0;
            }
        }

        #endregion

        #endregion

        #endregion

        #region Built-In Commands
#if !CONSOLE

        #region Main commands
        [Command("clear", "Clears the terminal","",false)]
        public static void Clear()
        {
            Base.Commands.drawCommands.Clear();
        }

        [Command("exit", "Exits the game","",false)]
        private static void Exit()
        {
            Base.Instance.Exit();
        }

        [Command("vsync", "Enables or disables vertical sync","",false)]
        private static void Vsync(bool enabled = true)
        {
            Base.Graphics.SynchronizeWithVerticalRetrace = enabled;
            Base.Graphics.ApplyChanges();
            Base.Commands.Log("Vertical Sync " + (enabled ? "Enabled" : "Disabled"));
        }

        [Command("fixed-timetep", "Enables or disables fixed time step","",false)]
        private static void Fixed(bool enabled = false)
        {
            Base.Instance.IsFixedTimeStep = enabled;
            Base.Commands.Log("Fixed Time Step " + (enabled ? "Enabled" : "Disabled"));
        }

        [Command("framerate", "Sets the target framerate","",false)]
        private static void Framerate(float target)
        {
            if (target>0)
                Base.Instance.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / target);
        }

        [Command("count", "Logs amount of Entities in the Scene. Pass a tagIndex to count only Entities with that tag","",false)]
        private static void Count(int tagIndex = -1)
        {
            if (Base.Scene == null)
            {
                Base.Commands.Log("Current Scene is null!");
                return;
            }

            if (tagIndex < 0)
                Base.Commands.Log(Base.Scene.Entities.Count.ToString());
            else if (tagIndex < BitTag.TotalTags)
                Base.Commands.Log(BitTag.Get(tagIndex).Name+ " : " + Base.Scene.TagLists[tagIndex].Count.ToString());
        }

        [Command("tracker", "Logs all tracked objects in the scene. Set mode to 'e' for just entities, 'c' for just components, or 'cc' for just collidable components","",false)]
        private static void Tracker(string mode)
        {
            if (Base.Scene == null)
            {
                Base.Commands.Log("Current Scene is null!");
                return;
            }

            switch (mode)
            {
                default:
                    Base.Commands.Log("-- Entities --");
                    Base.Scene.Tracker.LogEntities();
                    Base.Commands.Log("-- Components --");
                    Base.Scene.Tracker.LogComponents();
                    Base.Commands.Log("-- Collidable Components --");
                    Base.Scene.Tracker.LogCollidableComponents();
                    break;

                case "e":
                    Base.Scene.Tracker.LogEntities();
                    break;

                case "c":
                    Base.Scene.Tracker.LogComponents();
                    break;

                case "cc":
                    Base.Scene.Tracker.LogCollidableComponents();
                    break;
            }
        }
        
        [Command("fullscreen", "Switches to fullscreen mode", "", false)]
        private static void Fullscreen()
        {
            Base.SetFullscreen();
        }

        [Command("window", "Switches to window mode","",false)]
        private static void Window(float scale = 2.5f)
        {
            Base.SetWindowed((int)(Base.Width * scale), (int)(Base.Height * scale));
            Base.SceneManager.UpdateSceneSizes();
        }

        [Command("help", "Shows usage help for a given command","",false)]
        private static void Help(string command)
        {
            if (Base.Commands.sorted.Contains(command))
            {
                CommandInfo c = Base.Commands.commands[command];
                StringBuilder str = new StringBuilder();

                //Title
                str.Append(":: ");
                str.Append(command);

                //Usage
                if (!string.IsNullOrEmpty(c.Usage))
                {
                    str.Append(" ");
                    str.Append(c.Usage);
                }
                Base.Commands.Log(str.ToString());

                //Help
                if (string.IsNullOrEmpty(c.Help))
                    Base.Commands.Log("No help info set");
                else
                    Base.Commands.Log(c.Help);

                if (!string.IsNullOrWhiteSpace(c.Description))
                    Base.Commands.Log(c.Description);
            }
            else
            {
                StringBuilder str = new StringBuilder();
                str.Append("Commands list: ");
                var lst = new List<string>();
                foreach (var kv in Base.Commands.commands)
                    if (kv.Value.IsListed)
                        lst.Add(kv.Key);
                lst.Sort();
                str.Append(string.Join(", ", lst));
                Base.Commands.Log(str.ToString());
                Base.Commands.Log("Type 'help command' for more info on that command!");
            }
        }

        [Command("debug","Sets the debug state on/off.","",false)]
        private static void ToggleDebug()
        {
            Base.Instance.IsDebugOn = !Base.Instance.IsDebugOn;
        }

        [Command("debug-ui", "Sets the ui debug state on/off.", "", false)]
        private static void ToggleUIDebug()
        {
            Base.Instance.IsUIDebugOn = !Base.Instance.IsUIDebugOn;
        }
        
        #endregion

        #region Helper Commands

        private const string consDesc = "help - Shows usage help for a given command\n" +
                                        "clear - Clears the console display\n" +
                                        "exit - Exits the game\n" +
                                        "debug - Toggles the debug state\n" +
                                        "debug-ui - Toggles the ui debug state\n" +
                                        "count - Counts the number of Entities in the scene\n"+
                                        "tracker - Logs all tracked objects in the scene\n";
        [Command("console","Try entering one of the following commands when dealing with the console:\n",consDesc)]
        private static void ConsoleCommandData()
        {
            Help("console");
        }

        private const string setingDesc = "fullscreen - Switches to fullscreen mode\n" +
                                        "window - Switches to window mode\n" +
                                        "vsync - Toggles vertical sync\n" +
                                        "framerate - Sets the target framerate\n" +
                                        "fixed-timestep - Enables\\Disables fixed time step\n";
        [Command("settings", "Try entering one of the following commands when dealing with game settings:\n", setingDesc)]
        private static void SettingsCommandData()
        {
            Help("settings");
        }

        private const string instDesc = "instance-position id - Gets the position of the instance with given id\n" +
                                        "instance-teleport id xpos ypos - Moves instance with given id to a new position\n" +
                                        "instance-list page instance_type - Lists instaces by a given type \n";
        [Command("instance", "Try entering one of the following commands when dealing with instances:\n", instDesc)]
        private static void InstanceCommandData()
        {
            Help("instance");
        }


        #endregion

        #region Instance Commands

        [Command("instance-position", "Gets the position of the instance with the given id.","",false)]
        private static void GetInstancePosition(int id)
        {
            if (Base.Scene == null || id<0)
            {
                Base.Commands.Log("An error occured trying to execute the command.");
                return;
            }
            
            foreach (Entity ent in Base.Scene.Entities)
            {
                if (ent.ObjID==id)
                {
                    Base.Commands.Log("Instance with id = "+id + " is at position : ("+ent.Position.X+","+ent.Position.Y+").");
                    break;
                }
            }
        }

        [Command("instance-teleport", "Moves the instance with the given id to a new position.", "", false)]
        private static void SetInstancePosition(int id, int xpos, int ypos)
        {
            if (Base.Scene == null || id < 0)
            {
                Base.Commands.Log("An error occured trying to execute the command.");
                return;
            }

            foreach (Entity ent in Base.Scene.Entities)
            {
                if (ent.ObjID == id)
                {
                    ent.Position = new Vector2(xpos, ypos);
                }
            }
        }

        [Command("instance-list","Displays the list of instances, their IDs and positions.","",false)]
        private static void ListInstances(int page = 1, string instanceType="all")
        {
            List<Entity> showThese = new List<Entity>();
            int itemsPerPage = 10;
            if (instanceType == "all")
            {
                foreach (var kv in Base.Scene.Tracker.Entities)
                    showThese.AddRange(kv.Value);
                if (showThese.Count > 0)
                {
                    int numOfPages = ((showThese.Count - 1) / itemsPerPage) + 1;
                    if (page>numOfPages || page<1)
                    {
                        Base.Commands.Log("Invalid page. Check that you entered the correct page number before pressing Enter.");
                        return;
                    }

                    Base.Commands.Log("Page " + page + " of " + numOfPages+" of All Instances\n", Color.LawnGreen);
                    int ipp = (showThese.Count - (page - 1) * itemsPerPage >= 10) ? itemsPerPage : showThese.Count - (page-1) * itemsPerPage;
                    showThese = showThese.GetRange((page - 1) * itemsPerPage, ipp);
                    for (int i = 0; i < showThese.Count; i++)
                    {
                        Base.Commands.Log("" + showThese[i].GetType().Name + " with ID "+ showThese[i].ObjID + " at Position (" + showThese[i].Position.X + "," + showThese[i].Position.Y + ")");
                    }
                }
                else
                    Base.Commands.Log("Could not find any trackable instance.");
            }
            else
            {
                foreach (var kv in Base.Scene.Tracker.Entities)
                {
                    if (instanceType == kv.Key.Name)
                        showThese.AddRange(kv.Value);
                }
                // If we didn't find anything, try again but with searching through the lists
                if (showThese.Count == 0)
                    foreach (var kv in Base.Scene.Tracker.Entities)
                        foreach (var ent in kv.Value)
                        {
                            if (instanceType == ent.GetType().Name)
                                showThese.Add(ent);
                        }

                if (showThese.Count >0)
                {
                    int numOfPages = ((showThese.Count - 1) / itemsPerPage) + 1;
                    if (page > numOfPages || page < 1)
                    {
                        Base.Commands.Log("Invalid page. Check that you entered the correct page number before pressing Enter.");
                        return;
                    }

                    Base.Commands.Log("Page " + page + " of " + numOfPages + " of " + instanceType + "\n", Color.LawnGreen);
                    int ipp = (showThese.Count - (page - 1) * itemsPerPage >= 10) ? itemsPerPage : showThese.Count - (page - 1) * itemsPerPage;
                    showThese = showThese.GetRange((page - 1) * itemsPerPage, ipp);
                    for (int i = 0; i < showThese.Count; i++)
                    {
                        Base.Commands.Log("" + showThese[i].GetType().Name + " with ID " + showThese[i].ObjID + " at Position (" + showThese[i].Position.X + "," + showThese[i].Position.Y + ")");
                    }
                }
                else
                    Base.Commands.Log("Could not find trackable instances of the given type.");
            }
        }

        #endregion


#endif
        #endregion

    }

    public class Command : Attribute
    {
        public string Name;
        public string Help;
        public string Description;
        public bool isListed;

        public Command(string name, string help, string description="", bool listed=true)
        {
            Name = name;
            Help = help;
            Description = description;
            isListed = listed;
        }
    }

}


