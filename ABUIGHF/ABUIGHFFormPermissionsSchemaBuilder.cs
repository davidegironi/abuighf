#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Reflection;
using AB.Permissions;

namespace AB.UI.GHF
{
    public class ABUIGHFFormPermissionsSchemaBuilder
    {

        /// <summary>
        /// Get the permission schema for the current application
        /// </summary>
        /// <returns></returns>
        public static IList<ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABUIGHFFormPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }

        /// <summary>
        /// Build a permission schema for the current application
        /// </summary>
        /// <returns></returns>
        public IList<ABPermissionsClient.PermissionsSchema.Permission> BuildAndGetPermissionsSchema()
        {
            List<ABPermissionsClient.PermissionsSchema.Permission> ret = new List<ABPermissionsClient.PermissionsSchema.Permission>();

            Assembly a = Assembly.GetCallingAssembly();
            foreach (Type t in a.GetTypes())
            {
                if (t.BaseType.Equals(typeof(ABUIGHFForm)))
                {
                    object instance = Activator.CreateInstance(t);
                    if (instance != null)
                    {
                        MethodInfo m = t.GetMethod("GetPermissionsSchema");
                        List<ABPermissionsClient.PermissionsSchema.Permission> permissions = (List<ABPermissionsClient.PermissionsSchema.Permission>)m.Invoke(instance, null);
                        foreach (ABPermissionsClient.PermissionsSchema.Permission permission in permissions)
                        {
                            if (!ret.Contains(permission))
                            {
                                ret.Add(permission);
                            }
                        }
                    }
                }
            }

            return ret;
        }
        
    }
}
