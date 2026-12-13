// Description : Contains a list of dev console commands. Code is placed here to avoid cluttering DeveloperConsoleController.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils.Console
{
    public class ConsoleCommandLibrary : MonoBehaviour
    {
        DeveloperConsole console;

        /// <summary>
        /// Register all commands in this class. Called by DeveloperConsoleController.
        /// </summary>
        public void RegisterCommandLibrary(DeveloperConsole _consoleController)
        {
            // Cache dev console controller
            console = _consoleController;
            
            // help
            console.RegisterCommand(new ConsoleCommand("help", "List all commands", "help", console.PrintAllHelpCommands));

            // hello_world_test
            console.RegisterCommand(new ConsoleCommand("hello_world_test", "Print 'Hello World!' to the console.", "hello_world_test", () => { console.PrintToConsole("Hello World!"); } ));

            // countdown_test
            console.RegisterCommand(new ConsoleCommand("countdown_test", "Print numbers counting down to the console", "countdown_test <initial number>", false, (_arguments) =>
            {
                if (_arguments.Length > 0 && int.TryParse(_arguments[0], out int startNumber))
                {
                    CountTestCommand(startNumber); 
                }
            }));

            // clear
            console.RegisterCommand(new ConsoleCommand("clear", "Clear console", "clear", console.ClearConsole));

            // toggle_log_unity_messages
            console.RegisterCommand(new ConsoleCommand("toggle_log_unity_messages", "Toggle wether Unity logs, warnings, errors, and exceptions will appear in the console.", "toggle_log_unity_messages", console.ToggleUnityMessageLogging));
        }

        /// <summary>
        /// Countdown test function, command for testing additional parameters in a command.
        /// </summary>
        /// <param name="_countDownFrom">Initial number to begin countdown from.</param>
        void CountTestCommand(int _countDownFrom)
        {
            console.PrintToConsole("Starting countdown...");
            for (int i = _countDownFrom; i > 0; i--)
            {
                console.PrintToConsole($"{i}...");
            }
            console.PrintToConsole("Finished countdown.");
        }
    }
}