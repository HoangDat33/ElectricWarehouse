using System;
using System.Collections;
using System.Collections.Generic;

namespace wm_be.Helpers
{
    public static class IsEmpty
    {
        public static bool Check(object obj)
        {
            if (obj == null)
                return true;

            switch (obj)
            {
                case string str:
                    return string.IsNullOrWhiteSpace(str);

                case Guid guid:
                    return guid == Guid.Empty;

                case IEnumerable enumerable:
                    return !enumerable.GetEnumerator().MoveNext();

                case int i:
                    return i == 0;

                case long l:
                    return l == 0;

                case short s:
                    return s == 0;

                case decimal d:
                    return d == 0;

                case double db:
                    return db == 0;

                case float f:
                    return f == 0;

                case DateTime dt:
                    return dt == default(DateTime);

                case bool b:
                    return b == false;

                default:
                    return false; // Các kiểu khác coi là không empty
            }
        }
    }
}
