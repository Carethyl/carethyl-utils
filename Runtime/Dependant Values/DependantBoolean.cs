// Description : Allows multiple IDs to affect a single boolean.
// Author : Kieran Bishop

using System;
using System.Collections.Generic;

namespace Carethyl.Utils
{
    [Serializable]
    public class DependantBoolean
    {
        bool baseState = false;
        HashSet<string> registeredIds = new HashSet<string>();
        
        /// <summary>
        /// Default Constructor
        /// </summary>
        public DependantBoolean()
        {
            baseState = false;
        }

        /// <summary>
        /// Parametersied Constructor
        /// </summary>
        /// <param name="_baseState">'baseState' value.</param>
        public DependantBoolean(bool _baseState)
        {
            baseState = _baseState;
        }

        /// <summary>
        /// The current state of the DependantBoolean.
        /// </summary>
        /// <returns>True if atleast 1 ID is registered. False otherwise.</returns>
        public bool Value() => (registeredIds.Count <= 0) ? baseState : !baseState;

        /// <summary>
        /// Register a new ID. Will always set the DependantBoolean value to 'true'.
        /// </summary>
        /// <param name="_id">ID being registered.</param>
        public void Register(string _id)
        {
            // Add ID
            registeredIds.Add(_id);
        }

        /// <summary>
        /// Deregister an existing ID. If removing the last registered ID, will set the DependantBoolean value to 'false'.
        /// </summary>
        /// <param name="_id">ID being deregistered.</param>
        public void Deregister(string _id)
        {
            // Remove ID
            registeredIds.Remove(_id);
        }

        /// <summary>
        /// Returns whether an ID has been registered.
        /// </summary>
        /// <param name="_id">ID being checked,.</param>
        /// <returns>True if ID has been registered. False otherwise.</returns>
        public bool Contains(string _id)
        {
            return registeredIds.Contains(_id);
        }

        /// <summary>
        /// 'baseState' setter.
        /// </summary>
        /// <param name="_newBaseState">New 'baseState' value.</param>
        public void SetBaseState(bool _newBaseState)
        {
            baseState = _newBaseState;
        }

        /// <summary>
        /// Deregister all registered IDs. Will set the DependantBoolean value to 'false'.
        /// </summary>
        public void Reset()
        {
            // Clear ID list
            registeredIds.Clear();
        }
    }
}