// Description : Bind a float from a target object to the return of 'Value()'.
// Author : Kieran Bishop

using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    public class FloatBindingComponent : ValueBindingComponent<float>
    {
        [GetFloat][SerializeField] string floatMemberName;

        /// <summary>
        /// Called when value is changed in inspector, script is loaded, or script is compiled.
        /// </summary>
        void OnValidate()
        {
            BaseMemberName = floatMemberName;
        }
    }
}