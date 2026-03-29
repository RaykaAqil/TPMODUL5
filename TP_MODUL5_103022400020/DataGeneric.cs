using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL5_103022400020
{
    internal class DataGeneric<T>
    {
        private T y;

        public DataGeneric(T y)
        {
            this.y = y;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + y);
        }
    }
}
