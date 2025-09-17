using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Counter
{
    public class Counter
    {
        private int _value;

        public int Value => _value;

        public Counter() : this(0)
        {
        }

        public Counter(int start)
        {
            if (start < 0)
            {
                throw new ArgumentException("Initial value cannot be negative", nameof(start));
            }

            this._value = start;
        }

        public void Increment()
        {
            this._value++;
        }

        public void Decrement()
        {
            if (this._value == 0)
            {
                throw new InvalidOperationException("Cannot decrement below 0");
            }

            this._value--;
        }

        public bool TryDecrement()
        {
            if (this._value == 0)
            {
                return false;
            }

            this._value--;
            return true;
        }

        public void Reset()
        {
            this._value = 0;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
             
                Counter counter = new Counter(5);
                Console.WriteLine($"Initial value: {counter.Value}");

         
                counter.Increment();
                Console.WriteLine($"After Increment(): {counter.Value}");

       
                counter.Decrement();
                Console.WriteLine($"After Decrement(): {counter.Value}");

        
                bool success = counter.TryDecrement();
                Console.WriteLine($"TryDecrement() result: {success}, value: {counter.Value}");

       
                counter.Reset();
                Console.WriteLine($"After Reset(): {counter.Value}");

       
                success = counter.TryDecrement();
                Console.WriteLine($"TryDecrement() at 0: {success}, value: {counter.Value}");

       

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}