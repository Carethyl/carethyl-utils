// Description : Extension methods to do with UnityEvents.
// Author : Kieran Bishop

using System.Reflection;
using UnityEngine.Events;

namespace Carethyl.Utils
{
    public class EventExtensions
    {
        /// <summary>
        /// Get number of listeners of an event.
        /// </summary>
        /// <param name="_unityEvent">Event to get listenres from</param>
        /// <returns>Int of number of listeners.</returns>
        public static int GetTotalListenerCount(UnityEventBase _unityEvent)
        {
            // Get "m_Calls" field from event
            FieldInfo field = typeof(UnityEventBase).GetField("m_Calls", BindingFlags.Instance | BindingFlags.NonPublic);

            // Get list of invokables from event
            object invokeCallList = field.GetValue(_unityEvent);

            // Get "Count" property
            PropertyInfo property = invokeCallList.GetType().GetProperty("Count");

            // Return number of enums
            return (int)property.GetValue(invokeCallList);
        }
    }
}
