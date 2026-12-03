using BeauUtil;
using System;
using System.Runtime.CompilerServices;

namespace FieldDay.Collections {
    static public class FlagSet {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool Consume<TEnum>(ref TEnum set, TEnum value) where TEnum : unmanaged, Enum {
            if (Enums.IsNotZero(Enums.And(set, value))) {
                set = Enums.And(set, Enums.Not(value));
                return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public void Add<TEnum>(ref TEnum set, TEnum value) where TEnum : unmanaged, Enum {
            set = Enums.Or(set, value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public void Remove<TEnum>(ref TEnum set, TEnum value) where TEnum : unmanaged, Enum {
            set = Enums.And(set, Enums.Not(value));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public void Clear<TEnum>(ref TEnum set) where TEnum : unmanaged, Enum {
            set = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool TryAdd<TEnum>(ref TEnum set, TEnum value) where TEnum : unmanaged, Enum {
            if (Enums.IsZero(Enums.And(set, value))) {
                set = Enums.Or(set, value);
                return true;
            }

            return false;
        }
    }
}