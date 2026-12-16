// Description : Definition of custom attribute for use with 'GetIntDrawer'.
// Author : Carethyl

using System;
using UnityEngine;

namespace Carethyl.Utils.Bindings
{
    [AttributeUsage(AttributeTargets.Field)] public class GetIntAttribute : PropertyAttribute {}
}

