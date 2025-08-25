using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25August.Models
{
    internal class Pair<T,U>
    {
        private Pair<T,U>[] _arr  = new Pair<T,U>[0];

        public T Key { get; set; }
        public U Value { get; set; }


        public U this[T key]
        {
            get
            {
                foreach (var pair in _arr)
                {
                    if (pair.Key.Equals(key))
                    {
                        return pair.Value;
                    }
                }
                return default;
            }
        }

        public Pair()
        {
            
        }
        public Pair(T key, U value)
        {
            Key = key;
            Value = value;
        }
        public void Add(Pair<T, U> pair)
        {
            foreach (var pairs in _arr)
            {
                if (pairs.Key.Equals(pair.Key))
                {
                    return;
                }
            }
            Array.Resize(ref _arr, _arr.Length+1);
            _arr[_arr.Length-1] = pair;
        }

        public void PrintAll()
        {
            foreach (var pair in _arr)
            {
                Console.WriteLine(pair.Key+" "+pair.Value);
            }
        }
    }
}
