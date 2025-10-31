using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vince_ConsoleApp.Arrays
{
    public class AllAboutArrays
    {
        //Arrays
        //
        public static void Array()
        {


            // LINEAR SEARCH ARRAY
            int[] array = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // key means what value to search
            bool LinearSearch(int[] array, int key)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] == key)
                    {
                        return true; // found the key
                    }
                }
                return false; // key not found
            }

            Console.WriteLine(LinearSearch(array, 2));


            // #######################################
            // ##### Array Insertion and Deletion ####
            // #######################################

            //int[] intArray = new int[9];
            //int length = 0;

            //// just adding value in the array
            //for (int i = 0; i < 6; i++)
            //{
            //    intArray[i] = i + 1;
            //    length++;
            //}

            // ##### INSERTION #####

            // insertion at the end
            //intArray[length] = 7;
            //length++;

            // insertion at the beginning, shift all elements to the right
            //for (int i = 6; i >= 0; i--)
            //{
            //    // this logic move the value to the right
            //    intArray[i + 1] = intArray[i];
            //}
            //intArray[0] = 10; // insert value at the beginning
            //length++;

            // insertion in the middle(anywhere), shift elements to the right
            // int i = length - 1 is flexible for moving value to also include the last element
            //for (int i = length - 1; i >= 1; i--) // change the value where you want to insert (i >= (value))
            //{
            //    // this logic move the value to the right
            //    intArray[i + 1] = intArray[i];
            //}

            //intArray[1] = 20; // insert value at index 2
            //length++;


            // ##### DELETION #####

            // deletion from anywhere, just adjust the index and shift elements
            //for (int i = 2; i < length; i++)
            //{
            //    intArray[i - 1] = intArray[i];
            //}

            //length--;

            // deletion from the end, just length-- to not include the last element
            //length--;

            // Deletion at the beginning, shift all elements to the left
            //for (int i = 1; i < length; i++)
            //{
            //    intArray[i - 1] = intArray[i];
            //}

            //length--;

            // print value of array
            //for (int i = 0; i < length; i++)
            //{
            //    Console.WriteLine(intArray[i]);
            //}


        }


    }
}
