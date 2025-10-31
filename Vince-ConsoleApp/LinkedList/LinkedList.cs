using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vince_ConsoleApp.LinkedList
{
    public class LinkedList
    {
        // first is head
        public Node? First { get; set; }

        public void InsertFirst(int data) // make the new node first node (head) then assign the reference into old first
        {
            //create a new node
            Node newNode = new Node();
            // assign data to the node
            newNode.Data = data;
            // link the old first to the new node
            newNode.Next = First;
            // now assign first to the new node
            First = newNode;
        }

        public Node DeleteFirst() // deleting the current first(head) and assign the head to the current next
        {
            // save the reference to the first node
            // assign the temporary var
            Node temp = First;
            // assign first to the next node
            First = First.Next;
            // return the deleted node
            return temp;
        }

        public void DisplayList()
        {
            Console.WriteLine("iterating thru list...");
            Node current = First;
            // iterate starting at head(first) until it reached null to list the node
            while (current != null)
            {
                current.DisplayNode();
                current = current.Next; // this is to iterate all the node
            }
        }

        public void InsertLast(int data)
        {
            Node current = First;
            // while current next is not null loop thru node then if its null add the new node in the current next
            while (current.Next != null)
            {
                current = current.Next;
            }
            Node newNode = new Node();
            newNode.Data = data;
            current.Next = newNode;
        }


    }
}
