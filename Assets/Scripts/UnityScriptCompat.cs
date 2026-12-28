// UnityScriptCompat.cs
//
// Lost Frontier 1.0.5 was written in UnityScript (a.k.a. JavaScript for Unity),
// which compiled to IL that referenced the Boo.Lang / UnityScript.Lang runtime
// assemblies. Those assemblies are not part of modern Unity, so the decompiled
// scripts cannot compile without them.
//
// This file re-implements the small slice of that runtime the game actually
// uses. It is a compatibility shim only: no game logic lives here.
//
// Types provided:
//   UnityScript.Lang.Extensions        - get_length(Array|string), op_Equality(char,string)
//   UnityScript.Lang.UnityBuiltins     - parseInt, parseFloat
//   Boo.Lang.GenericGenerator<T>       - base class of the compiler-generated coroutines
//   Boo.Lang.GenericGeneratorEnumerator<T>
//   Boo.Lang.Runtime.RuntimeServices   - UnboxInt32 / Unbox
//
// NOTE: the original UnityScript.Lang.dll also declared
//   UnityScript.Lang.Extensions.op_Equality(char, string)
// as a *static* method. The decompiler emitted it as an instance-style call
// (`c.op_Equality("x")`), so it is provided here as an extension method, which
// is call-compatible with the decompiled source.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace UnityScript.Lang
{
    public static class Extensions
    {
        /// <summary>UnityScript's `array.length` on a System.Array.</summary>
        public static int get_length(Array a)
        {
            return a == null ? 0 : a.Length;
        }

        /// <summary>UnityScript's `string.length`.</summary>
        public static int get_length(string s)
        {
            return s == null ? 0 : s.Length;
        }

        /// <summary>UnityScript's `char == "x"` comparison.</summary>
        public static bool op_Equality(this char lhs, string rhs)
        {
            return rhs != null && rhs.Length == 1 && lhs == rhs[0];
        }
    }

    public static class UnityBuiltins
    {
        public static int parseInt(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0;
            }

            int result;
            if (int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            // UnityScript's parseInt is lenient: it parses the leading numeric
            // prefix and yields 0 when there is none.
            double d;
            if (double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
            {
                return (int)d;
            }

            return 0;
        }

        public static float parseFloat(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0f;
            }

            double d;
            if (double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
            {
                return (float)d;
            }

            return 0f;
        }
    }
}

namespace Boo.Lang
{
    /// <summary>
    /// Base class of the coroutine state machines the UnityScript compiler
    /// generated. Each generated class derives from this and returns its
    /// inner enumerator from GetEnumerator().
    /// </summary>
    [Serializable]
    public abstract class GenericGenerator<T>
    {
        public abstract IEnumerator<T> GetEnumerator();
    }

    /// <summary>
    /// Base class of the generated enumerators. `Yield(state, value)` records
    /// the state to resume at and yields the value; `YieldDefault(state)` ends
    /// the coroutine.
    /// </summary>
    [Serializable]
    public abstract class GenericGeneratorEnumerator<T> : IEnumerator, IEnumerator<T>
    {
        protected int _state;

        // The value most recently passed to Yield(). Unity's coroutine runner
        // reads IEnumerator.Current after MoveNext() returns true, so this must
        // hold the yielded object (e.g. the WaitForSeconds) or the coroutine
        // would resume on the next frame instead of after the intended delay.
        protected T _current;

        public object Current
        {
            get { return _current; }
        }

        T IEnumerator<T>.Current
        {
            get { return _current; }
        }

        public void Reset()
        {
            _state = 0;
            _current = default(T);
        }

        public abstract bool MoveNext();

        protected bool Yield(int state, T value)
        {
            _state = state;
            _current = value;
            return true;
        }

        protected void YieldDefault(int state)
        {
            _state = state;
            _current = default(T);
        }

        public void Dispose()
        {
        }
    }
}

namespace Boo.Lang.Runtime
{
    public static class RuntimeServices
    {
        public static int UnboxInt32(object value)
        {
            if (value == null)
            {
                return 0;
            }

            if (value is int)
            {
                return (int)value;
            }

            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        public static object Unbox(object value)
        {
            return value;
        }
    }
}
