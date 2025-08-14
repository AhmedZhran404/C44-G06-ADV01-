

namespace Demo
{
    static class Helper<T> where T : IComparable<T> 
    {


        #region SWAP() Example 
        #region Poor Use Of OverLoading
        public static void SWAP(ref int X, ref int Y)
        {
            Console.WriteLine("========= SWAP ==========");
            int Temp = X;
            X = Y;
            Y = Temp;
        }
        public static void SWAP(ref double X, ref double Y)
        {
            Console.WriteLine("========= SWAP ==========");
            double Temp = X;
            X = Y;
            Y = Temp;
        }
        public static void SWAP(ref Point X, ref Point Y)
        {
            Console.WriteLine("========= SWAP ==========");
            Point Temp = X;
            X = Y;
            Y = Temp;
        }
        #endregion

        #region With Object

        ///  public static void SWAP(ref object X, ref object Y)
        ///  {
        /// 
        ///      // int numberX = (int)X; // Unsafe Caste
        ///      // int numberY = (int)Y; // Unsafe Caste
        /// 
        ///      Console.WriteLine("========= SWAP ==========");
        ///      object Temp = X;
        ///      X = Y;
        ///      Y = Temp;
        ///  }

        #endregion

        #region With Generics

        public static void SWAP(ref T X, ref T Y) /*where T  : struct*/
        {
            T Temp = X;
            X = Y;
            Y = Temp;
        }

        #endregion

        #endregion

        #region LinearSearch example

        public static int LinearSearch(T[] Arr, T value)
        {
            if (Arr?.Length > 0 && value != null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {

                    if (value.Equals(Arr[i]))
                    { return i; }

                }
            }
            return -1;
        }
        public static int LinearSearch(T[] Arr, T value, IEqualityComparer<T> equalityComparer)
        {
            if (Arr?.Length > 0 && value != null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {

                    if (equalityComparer.Equals(Arr[i], value))
                    {
                        return i;
                    }

                }
            }
            return -1;
        }

        public static int LinearSearch(T[] Arr, T value, Func<T, T, bool> equals)
        {
            if (Arr?.Length > 0 && value != null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {

                    if (equals(Arr[i], value))
                    {
                        return i;
                    }

                }
            }
            return -1;
        }

        #endregion

        #region Bubble Sort Example

        public static void BubbleSort(T[] Arr)
        {

            if (Arr is not null || Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length - 1; i++)
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (Arr[j].CompareTo(Arr[j + 1]) == 1)
                        {
                            SWAP(ref Arr[j], ref Arr[j + 1]);
                        }
                    }
                }
            }
            else
            {
                return;
            }
        }
        public static void BubbleSort(T[] Arr , IComparer<T> comparer)
        {

            if (Arr is not null || Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length - 1; i++)
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (comparer.Compare(Arr[j] , Arr[j + 1]) == 1)
                        {
                            SWAP(ref Arr[j], ref Arr[j + 1]);
                        }
                    }
                }
            }
            else
            {
                return;
            }
        }
        public static void BubbleSort(T[] Arr , Func<T , T , bool> comparer)
        {

            if (Arr is not null || Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length - 1; i++)
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (comparer(Arr[j] , Arr[j + 1]))
                        {
                            SWAP(ref Arr[j], ref Arr[j + 1]);
                        }
                    }
                }
            }
            else
            {
                return;
            }
        }

        #endregion

        
    }
}
