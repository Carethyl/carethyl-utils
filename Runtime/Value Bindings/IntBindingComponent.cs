// Description : Bind an integer from a target object to the return of 'Value()'.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    public class IntBindingComponent : ValueBindingComponent<int>
    {
        [GetInt][SerializeField] string intMemberName;

        /// <summary>
        /// Called when value is changed in inspector, script is loaded, or script is compiled.
        /// </summary>
        void OnValidate()
        {
            BaseMemberName = intMemberName;
        }
    }
}
