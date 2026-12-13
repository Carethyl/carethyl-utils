// Description : Bind a boolean from a target object to the return of 'Value()'.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    public class BoolBindingComponent : ValueBindingComponent<bool>
    {
        [GetBool][SerializeField] string boolMemberName;

        /// <summary>
        /// Called when value is changed in inspector, script is loaded, or script is compiled.
        /// </summary>
        void OnValidate()
        {
            BaseMemberName = boolMemberName;
        }
    }
}