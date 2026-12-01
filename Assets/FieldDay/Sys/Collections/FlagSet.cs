using BeauUtil;
using System;
using System.Runtime.CompilerServices;

namespace FieldDay.Collections {
    static public class FlagSet {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool Consume<TEnum>(ref TEnum set, TEnum check) where TEnum : unmanaged, Enum {
            if (Enums.IsNotZero(Enums.And(set, check))) {
                set = Enums.And(set, Enums.Not(check));
                return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public void Add<TEnum>(ref TEnum set, TEnum check) where TEnum : unmanaged, Enum {
            set = Enums.Or(set, check);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public void Clear<TEnum>(ref TEnum set) where TEnum : unmanaged, Enum {
            set = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool TryAdd<TEnum>(ref TEnum set, TEnum check) where TEnum : unmanaged, Enum {
            if (Enums.IsZero(Enums.And(set, check))) {
                set = Enums.Or(set, check);
                return true;
            }

            return false;
        }
    }
}