using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vince_ConsoleApp.Stack
{
    public class Stack
    {
        public int MaxSize { get; set; }
        public string[] StackArray { get; set; }
        public int Top { get; set; }

        public Stack(int size)
        {
            this.MaxSize = size;
            this.StackArray = new string[size];
            this.Top = -1;
        }

        public void Push(string item)
        {
            Top++;
            StackArray[Top] = item;
        }

        public string Pop()
        {
            int oldTop = Top;
            Top--;
            return StackArray[oldTop];
        }

        public string Peek()
        {
            return StackArray[Top];
        }

        public bool IsEmpty()
        {
            return (Top == -1);
        }

        public bool IsFull()
        {
            return (Top == MaxSize - 1);
        }

    }
}
