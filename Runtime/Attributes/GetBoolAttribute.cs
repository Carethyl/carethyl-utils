// Description : Definition of custom attribute for use with 'GetBoolDrawer'.
// Author : Carethyl

using System;
using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    [AttributeUsage(AttributeTargets.Field)] public class GetBoolAttribute : PropertyAttribute {}
}
