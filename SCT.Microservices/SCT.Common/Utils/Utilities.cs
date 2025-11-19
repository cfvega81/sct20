using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace SCT.Common.Utils
{
    public static class Utilities
    {
        public static void Clear<T>(T[] array)
        {
            if (array != null)
            {
                Array.Clear(array, 0, array.Length);
                array = null;
            }
        }

        public static void Clear<T>(List<T> list)
        {
            if (list != null)
            {
                list.Clear();
                list.TrimExcess();
                list = null;
            }
        }

        public static void Clear<T, U>(Dictionary<T,U> dictionary)
        {
            if (dictionary != null)
            {
                dictionary.Clear();
                dictionary.TrimExcess();
                dictionary = null;
            }
        }

        public static string GetLastMethod(this object @this)
        {
            var stackTrace = new StackTrace();
            return stackTrace.GetFrame(1).GetMethod().Name; 
        }
    }
}
