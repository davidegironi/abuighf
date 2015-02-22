#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Reflection;
using AB.Settings;

namespace AB.UI.GHF
{
    public class ABUIGHFFormSettingsSchemaBuilder
    {

        /// <summary>
        /// Get the setting schema for the current application
        /// </summary>
        /// <returns></returns>
        public static IList<ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABUIGHFFormSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }

        /// <summary>
        /// Build a setting schema for the current application
        /// </summary>
        /// <returns></returns>
        public IList<ABSettingsClient.SettingsSchema.Setting> BuildAndGetSettingsSchema()
        {
            List<ABSettingsClient.SettingsSchema.Setting> ret = new List<ABSettingsClient.SettingsSchema.Setting>();

            Assembly a = Assembly.GetCallingAssembly();
            foreach (Type t in a.GetTypes())
            {
                if (t.BaseType.Equals(typeof(ABUIGHFForm)))
                {
                    object instance = Activator.CreateInstance(t);
                    if (instance != null)
                    {
                        MethodInfo m = t.GetMethod("GetSettingsSchema");
                        List<ABSettingsClient.SettingsSchema.Setting> settings = (List<ABSettingsClient.SettingsSchema.Setting>)m.Invoke(instance, null);
                        foreach (ABSettingsClient.SettingsSchema.Setting setting in settings)
                        {
                            if (!ret.Contains(setting))
                            {
                                ret.Add(setting);
                            }
                        }
                    }
                }
            }

            return ret;
        }
        
    }
}
