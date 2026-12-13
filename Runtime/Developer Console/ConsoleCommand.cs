// Description : Contains data structures for implementing new commands.
// Author : Kieran Bishop

using System;

namespace Carethyl.Utils.Console
{
    public class ConsoleCommandBase 
    {
        public string ID { get; }
        public string Description { get; }
        public string Format { get; }
        public bool ClosesConsoleWhenExecuted { get; }

        /// <summary>
        /// Parameterised Constructor.
        /// </summary>
        /// <param name="_id">Command ID</param>
        /// <param name="_description">Command description</param>
        /// <param name="_format">Command format</param>
        /// <param name="_closesConsoleWhenExecuted">Does entering this command close the console window.</param>
        public ConsoleCommandBase(string _id, string _description, string _format, bool _closesConsoleWhenExecuted = false)
        {
            ID = _id;
            Description = _description;
            Format = _format;
            ClosesConsoleWhenExecuted = _closesConsoleWhenExecuted;
        }
    }

    public class ConsoleCommand : ConsoleCommandBase
    {
        Action<string[]> commandAction;

        /// <summary>
        /// Parameterised constructor for actions that require arguments.
        /// </summary>
        /// <param name="_id">Command ID</param>
        /// <param name="_description">Command description</param>
        /// <param name="_format">Command format</param>
        /// <param name="_closesConsoleWhenExecuted">Does entering this command close the console window.</param>
        /// <param name="_commandAction">Action to perform</param>
        public ConsoleCommand(string _id, string _description, string _format, bool _closesConsoleWhenExecuted,  Action<string[]> _commandAction) : base(_id, _description, _format, _closesConsoleWhenExecuted)
        {
            commandAction = _commandAction;
        }

        /// <summary>
        /// Parameterised constructor for commands taking no arguments.
        /// </summary>
        public ConsoleCommand(string _id, string _description, string _format, Action _commandAction, bool _closesConsoleWhenExecuted = false) : base(_id, _description, _format, _closesConsoleWhenExecuted)
        {
            commandAction = (_args) => _commandAction();
        }

        /// <summary>
        /// Invoke associated command action.
        /// </summary>
        public void Invoke(string[] _arguments)
        {
            commandAction.Invoke(_arguments);
        }
    }
}