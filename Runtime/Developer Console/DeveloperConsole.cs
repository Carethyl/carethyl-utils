// Description : Handles UI and processing for developer console and commands. 
// Author : Kieran Bishop

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Carethyl.Utils.Console
{
    public class DeveloperConsole : MonoBehaviour
    {
        public enum EConsoleVisibility
        {
            Hidden,
            CommandLineOnly,
            Visible,
        }
        public bool ConsoleOpen => consoleVisibility == EConsoleVisibility.CommandLineOnly || consoleVisibility == EConsoleVisibility.Visible;
        public event Action OnConsoleVisible;
        public event Action OnConsoleHidden;

        [Header("Console Properties")]
        [SerializeField] Key openConsoleInput = Key.Backquote;
        [SerializeField] int maxCharacters = 5000;
        [SerializeField] GameObject consoleContainer;
        [SerializeField] GameObject outputContainer;
        [SerializeField] TMP_InputField commandInputField;
        [SerializeField] TMP_Text outputTextField;
        [SerializeField] ScrollRect scrollRect;
        EConsoleVisibility consoleVisibility;
        bool logUnityMessages = true;
        Dictionary<string, object> commandDictionary = new Dictionary<string, object>();
        StringBuilder logBuffer = new StringBuilder();

        // History
        [Header("Command History")]
        [SerializeField] int maxHistorySize = 50;
        List<string> commandHistory = new List<string>();
        int historyIndex = -1;

        // Tab completion
        List<string> commandCompletionMatches = new List<string>();
        int commandCompletionIndex = -1;
        string lastSearchQuery = "";

        /// <summary>
        /// Register a new console command.
        /// </summary>
        /// <param name="_command">Command object to register.</param>
        public void RegisterCommand(object _command)
        {
            // Cast object to command base.
            ConsoleCommandBase newCommand = _command as ConsoleCommandBase;

            // NRE check
            if (newCommand == null) return;
            
            // Skip adding duplicate commands
            if (commandDictionary.ContainsKey(newCommand.ID)) return;

            // Register new command
            commandDictionary[newCommand.ID] = newCommand;
        }

        /// <summary>
        /// Deregister an existing command.
        /// </summary>
        /// <param name="_commandID">ID of command to deregister</param>
        [Obsolete("All commands should be accessible at any point during runtime.")] public void DeregisterCommand(string _commandID)
        {
            // Ensure command is contained in dictionary.
            if (!commandDictionary.ContainsKey(_commandID)) return;

            // Remove command from dictionary
            commandDictionary.Remove(_commandID);
        }

        /// <summary>
        /// Deregister an existing command.
        /// </summary>
        /// <param name="_command">Command object to deregister</param>
        [Obsolete("All commands should be accessible at any point during runtime.")] public void DeregisterCommnad(object _command)
        {
            // Cast object to command base.
            ConsoleCommandBase newCommand = _command as ConsoleCommandBase;

            // NRE check
            if (newCommand == null) return;

            // Deregister
            DeregisterCommnad(newCommand.ID);
        }

        /// <summary>
        /// Focus on input field for typing a new command.
        /// </summary>
        void FocusOnInputField()
        {
            if (commandInputField != null && commandInputField.gameObject.activeSelf)
            {
                commandInputField.Select();
                commandInputField.ActivateInputField();
            }
        }

        /// <summary>
        /// Toggle visibility of console.
        /// </summary>
        public void ToggleConsoleVisibility()
        {
            // Cycle through visibility options
            SetConsoleVisibility(consoleVisibility.Next());
        }

        /// <summary>
        /// Set visibility of console directly
        /// </summary>
        /// <param name="_consoleVisibility">New visibility state of console</param>
        public void SetConsoleVisibility(EConsoleVisibility _consoleVisibility)
        {
            // Set visibility
            consoleVisibility = _consoleVisibility;

            switch (consoleVisibility)
            {
                // Hidden
                case EConsoleVisibility.Hidden:
                {
                    consoleContainer.SetActive(false);
                    outputContainer.SetActive(false);

                    OnConsoleHidden?.Invoke();
                    
                    break;
                }
                
                // Command line only
                case EConsoleVisibility.CommandLineOnly:
                {
                    consoleContainer.SetActive(true);
                    outputContainer.SetActive(false);

                    FocusOnInputField();

                    OnConsoleVisible?.Invoke();

                    break;
                }
                
                // Visible
                case EConsoleVisibility.Visible:
                {
                    consoleContainer.SetActive(true);
                    outputContainer.SetActive(true);

                    FocusOnInputField();
                    
                    OnConsoleVisible?.Invoke();

                    break;
                }

                // Default
                default:
                    break;
            }
        }

        public void ToggleUnityMessageLogging()
        {
            logUnityMessages = !logUnityMessages;

            if (logUnityMessages) PrintToConsole("Unity message logging 'Enabled'");
            else PrintToConsole("Unity message logging 'Disabled'");
        }

        /// <summary>
        /// Print all registered commands.
        /// </summary>
        public void PrintAllHelpCommands()
        {
            // Iterate through each command in dictionary
            foreach (KeyValuePair<string, object> kvp in commandDictionary)
            {
                // Output command format and description to console.
                ConsoleCommandBase command = kvp.Value as ConsoleCommandBase;
                PrintToConsole($"{command.Format} | {command.Description}");
            }
        }

        /// <summary>
        /// Processes command input.
        /// </summary>
        void HandleCommandExecution()
        {
            string rawInput = commandInputField.text.Trim();
            PrintToConsole($"> {rawInput}");

            if (string.IsNullOrWhiteSpace(rawInput)) return;

            string[] tokens = rawInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string commandID = tokens[0];
            string[] arguments = tokens.Skip(1).ToArray();
        
            if (commandDictionary.TryGetValue(commandID, out object registeredCommand) && registeredCommand is ConsoleCommandBase commandBase)
            {
                try
                {
                    if (registeredCommand is ConsoleCommand unifiedCommand)
                    {
                        unifiedCommand.Invoke(arguments);
                    }

                    else
                    {
                        InvokeGenericCommand(registeredCommand, arguments);
                    }

                    CheckCommandClosesConsole(commandBase);
                }
                catch (Exception _exception)
                {
                    PrintToConsole($"<color=red>Error executing command '{commandID}': {_exception.Message}</color>");
                    throw;
                }
            }
            else
            {
                // Unrecognised command
                PrintToConsole($"<color=red>Unrecognised command '{commandInputField.text}'. Enter 'help' for a list of all commands.</color>");
            }
        }

        /// <summary>
        /// Parses typed arguments and invokes command action.
        /// </summary>
        /// <param name="_commandObject"></param>
        /// <param name="_arguments"></param>
        void InvokeGenericCommand(object _commandObject, string[] _arguments)
        {
            // Get invoke method
            MethodInfo invokeMethod = _commandObject.GetType().GetMethod("Invoke");
            
            // NRE check
            if (invokeMethod == null) return;

            // Get parameters of method
            ParameterInfo[] parameters = invokeMethod.GetParameters();
            if (parameters.Length != _arguments.Length)
            {
                // Output missing arguments
                PrintToConsole($"<color=yellow>Parameter count mismatch. Expected {parameters.Length}, got {_arguments.Length}.</color>");
                return;
            }

            // Convert arguments
            object[] convertedArgs = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                convertedArgs[i] = Convert.ChangeType(_arguments[i], parameters[i].ParameterType);
            }

            // Invoke command
            invokeMethod.Invoke(_commandObject, convertedArgs);
        }

        /// <summary>
        /// Close the console window if command requires such.
        /// </summary>
        /// <param name="_command">Command that was entered</param>
        void CheckCommandClosesConsole(ConsoleCommandBase _command)
        {
            // NRE check
            if (_command == null) return;
            
            // Check if command should close console
            if (_command.ClosesConsoleWhenExecuted)
            {
                // Close console
                SetConsoleVisibility(EConsoleVisibility.Hidden);
            }
        }

        /// <summary>
        /// Call when 'Enter' key is pressed.
        /// </summary>
        void OnEnterPressed()
        {
            // If console is visible
            if (ConsoleOpen)
            {
                // Ensure input is valid
                string currentInput = commandInputField.text.Trim();
                if (!string.IsNullOrEmpty(currentInput))
                {
                    // Add to history
                    commandHistory.Add(currentInput);
                    
                    // Max history count
                    if (commandHistory.Count > maxHistorySize)
                    {
                        commandHistory.RemoveAt(0);
                    }
                    
                    // Process command
                    HandleCommandExecution();
                }

                // Reset history index to end of list
                historyIndex = commandHistory.Count;
                ResetCommandCompletion();
                
                // Clear input field
                commandInputField.text = "";

                // Refocus on input field
                FocusOnInputField();
            }
        }

        /// <summary>
        /// Navigate command history list and place command into the input field.
        /// </summary>
        /// <param name="_direction">Direction to navigate command list</param>
        void NavigateHistory(int _direction)
        {
            // No history to navigate
            if (commandHistory.Count == 0) return;

            // Reset completion
            ResetCommandCompletion();

            // Clamp index to within history + navigation bounds
            historyIndex = Mathf.Clamp(historyIndex + _direction, 0, commandHistory.Count);

            // Index within bounds
            if (historyIndex < commandHistory.Count)
            {
                // Use saved command
                commandInputField.text = commandHistory[historyIndex];
            }

            // History outside bounds - No command
            else commandInputField.text = "";

            // Move cursor positon
            commandInputField.caretPosition = commandInputField.text.Length;
        }

        /// <summary>
        /// Performs tab-completion on the typed prefix. Repeated Tab presses cycle options.
        /// </summary>
        void HandleCommandCompletion()
        {
            // Cache current input value
            string currentText = commandInputField.text;

            // A search has not been made for this input state.
            if (commandCompletionMatches.Count == 0 || lastSearchQuery != currentText)
            {
                // Cache input as search query
                lastSearchQuery = currentText.Trim();

                // Get list of commands that start with the current input
                commandCompletionMatches = commandDictionary.Keys
                    .Where(_command => _command.StartsWith(lastSearchQuery, System.StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Reset index
                commandCompletionIndex = -1;

                // No command was found
                if (commandCompletionMatches.Count == 0) return;
            }

            // Cycle through matches
            commandCompletionIndex = (commandCompletionIndex + 1) % commandCompletionMatches.Count;
            string matchedCommand = commandCompletionMatches[commandCompletionIndex];

            // If there are existing arguments typed, retain them
            string[] parts = currentText.Split(' ');
            if (parts.Length > 1)
            {
                parts[0] = matchedCommand;
                commandInputField.text = string.Join(" ", parts);
            }

            // Assign command to input field (and a 'space' for if new arguments are required)
            else
            {
                commandInputField.text = matchedCommand + " ";
            }

            // Cache search query for next time "Tab" is pressed to cycle through
            lastSearchQuery = commandInputField.text;

            // Move cursor to end
            commandInputField.caretPosition = commandInputField.text.Length;
        }

        /// <summary>
        /// Resets tab completion state.
        /// </summary>
        void ResetCommandCompletion()
        {
            commandCompletionMatches.Clear();
            commandCompletionIndex = -1;
            lastSearchQuery = "";
        }

        /// <summary>
        /// Handle Unity logs to output to console
        /// </summary>
        /// <param name="_logString">Log message.</param>
        /// <param name="_stackTrace">Stack trace information.</param>
        /// <param name="_type">Type of log.</param>
        void HandleUnityLog(string _logString, string _stackTrace, LogType _type)
        {
            // Do nothing if not logging messages
            if (!logUnityMessages) return;

            // Decide color of message
            string color = "white";
            switch (_type)
            {
                // Normal log
                case LogType.Log:
                    color = "white";
                    break;
                
                // Warning
                case LogType.Warning:
                    color = "yellow";
                    break;

                // Error
                case LogType.Error:
                case LogType.Exception:
                    color = "red";
                    break;
                
                // Assertion
                case LogType.Assert:
                    color = "orange";
                    break;
            }

            // Format message with color
            string formattedLog = $"[<color={color}>{_type}</color>] {_logString}\n";
            
            // Include stack trace on errors and exceptions for better troubleshooting
            if (_type == LogType.Error || _type == LogType.Exception)
            {
                formattedLog += $"<color=grey>{_stackTrace}</color>\n";
            }

            // Output to console
            PrintToConsole(formattedLog);
        }

        /// <summary>
        /// Log a new message to the console.
        /// </summary>
        /// <param name="_message">Message to append</param>
        public void PrintToConsole(string _message)
        {
            // Append '\n' to end of message if one does not exist
            if (_message[_message.Length - 1] != '\n') logBuffer.Append(_message + "\n");   
            else logBuffer.Append(_message);

            // Prevent performance lag by trimming old messages
            if (logBuffer.Length > maxCharacters) logBuffer.Remove(0, logBuffer.Length - maxCharacters);

            // Update
            UpdateConsole();
        }

        /// <summary>
        /// Update console output UI
        /// </summary>
        void UpdateConsole()
        {
            // Copy from buffer
            outputTextField.text = logBuffer.ToString();
            
            // Update canvases
            Canvas.ForceUpdateCanvases();
            
            // Move to the bottom for new logs
            scrollRect.verticalNormalizedPosition = 0.0f;
        }

        /// <summary>
        /// Clear console
        /// </summary>
        public void ClearConsole()
        {
            // Clear buffer
            logBuffer.Clear();
            
            // Clear text
            outputTextField.text = "";
        }

        /// <summary>
        /// Called once when obejct is enabled
        /// </summary>
        void OnEnable()
        {
            // Subscribe to unity message log
            Application.logMessageReceived += HandleUnityLog;
        }

        /// <summary>
        /// Called once when object is disabled
        /// </summary>
        void OnDisable()
        {
            // Unsubscribe
            Application.logMessageReceived -= HandleUnityLog;
        }

        /// <summary>
        /// Called once before Update.
        /// </summary>
        void Start()
        {
            // Set initial console visibility state
            if (consoleContainer.activeSelf) consoleVisibility = EConsoleVisibility.Visible;
            else consoleVisibility = EConsoleVisibility.Hidden;

            // Register command library
            gameObject.AddComponent<ConsoleCommandLibrary>().RegisterCommandLibrary(this);

            // Default message when console is opened
            PrintToConsole("Enter 'help' for a list of all commands.");
        }

        /// <summary>
        /// Called once per frame.
        /// </summary>  
        void Update()
        {
            ProcessConsoleKeyboardInput();
        }

        void ProcessConsoleKeyboardInput()
        {
            // NRE
            if (Keyboard.current == null) return;

            // Open/Close console's visibility
            if (Keyboard.current[openConsoleInput].wasPressedThisFrame) ToggleConsoleVisibility();

            // If console is open
            if (ConsoleOpen)
            {
                // If 'Tab' was pressed - Command completion
                if (Keyboard.current.tabKey.wasPressedThisFrame) HandleCommandCompletion();

                // If 'Up/Down Arrow' was pressed - History navigation
                if (Keyboard.current.upArrowKey.wasPressedThisFrame) NavigateHistory(-1);
                if (Keyboard.current.downArrowKey.wasPressedThisFrame) NavigateHistory(1);

                // If 'Enter' was pressed - Command execution
                if (Keyboard.current.enterKey.wasPressedThisFrame) OnEnterPressed();
            }
        }
    }
}