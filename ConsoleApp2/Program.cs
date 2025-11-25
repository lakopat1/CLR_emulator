using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class MyObject
    {
        // идентификатор
        public int Id { get; }

        // размер в килобайтах
        public int Size { get; }


        public MyObject(int id, int size)
        {
            Id = id;
            Size = size;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
