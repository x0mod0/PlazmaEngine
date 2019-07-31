using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{

    /// <summary>
    /// Class representing a three state variable
    /// </summary>
    public class TriState
    {

        #region Fields

        public enum TSValue { True = 1, False = 0, None = -1 };

        public TSValue Value = TSValue.None;

        #endregion

        #region Conversions

        public static implicit operator int(TriState ts)
        {
            return (int)ts.Value;
        }

        public static implicit operator TriState(bool val)
        {
            TriState ts = new TriState();
            if (val)
                ts.Value = TSValue.True;
            else
                ts.Value = TSValue.False;
            return ts;
        }

        public static implicit operator TriState(int num)
        {
            int corrected = num;
            if (corrected < -1)
                corrected = -1;
            if (corrected > 1)
                corrected = 1;

            TriState ts = new TriState();
            ts.Value = (TSValue)corrected;
            return ts;
        }

        public static implicit operator TriState(float num)
        {
            int corrected = (int)num;
            if (corrected < -1)
                corrected = -1;
            if (corrected > 1)
                corrected = 1;

            TriState ts = new TriState();
            ts.Value = (TSValue)corrected;
            return ts;
        }

        public static implicit operator TriState(string val)
        {
            TriState ts = new TriState();
            string lower = val.ToLower();
            lower = lower.Trim(' ', '\n', '\t');

            if (lower == "true" || lower == "t" || lower == "yes" || lower == "1")
                ts.Value = TSValue.True;

            if (lower == "false" || lower == "f" || lower == "no" || lower == "0")
                ts.Value = TSValue.False;

            return ts;
        }

        #endregion

        #region Comparations

        public static bool operator ==(TriState ts, bool val){
            if (ts.Value == TSValue.None)
                return false;
            bool tsval = false;
            if (ts.Value == TSValue.True)
                tsval = true;

            return tsval == val;
        }

        public static bool operator !=(TriState ts, bool val)
        {
            if (ts.Value == TSValue.None)
                return true;
            bool tsval = false;
            if (ts.Value == TSValue.True)
                tsval = true;

            return tsval != val;
        }

        public override bool Equals(object obj)
        {
            if (obj is TriState)
                return (obj as TriState) == this;

            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        #endregion

    }
}
