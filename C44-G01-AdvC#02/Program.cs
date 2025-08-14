using System.Collections;

namespace C44_G01_AdvC_02
{
    internal class Program
    {
        #region Q1
        //static void Sort(int[] arr)
        //    {
        //        int n = arr.Length;
        //        bool swapped;
        //        for (int i = 0; i < n - 1; i++)
        //        {
        //            swapped = false;
        //            for (int j = 0; j < n - i - 1; j++)
        //            {
        //                if (arr[j] > arr[j + 1])
        //                {

        //                    int temp = arr[j];
        //                    arr[j] = arr[j + 1];
        //                    arr[j + 1] = temp;
        //                    swapped = true;
        //                }
        //            }

        //            if (!swapped)
        //                break;
        //        }
        //    }
        #endregion
        //#region Q2
        //public static void ReverseArrayList(ArrayList list)
        //{
        //    int left = 0;
        //    int right = list.Count - 1;

        //    while (left < right)
        //    {

        //        object temp = list[left];
        //        list[left] = list[right];
        //        list[right] = temp;

        //        left++;
        //        right--;
        //    }
        //}
        //#endregion
        #region Q5
        static void ReverseQueue<T>(Queue<T> queue)
        {
            Stack<T> stack = new Stack<T>();


            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }


            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }
        #endregion
        public static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 5, 1, 4, 2, 8 };
            //Console.WriteLine("Original array: " + string.Join(", ", arr));

            //Sort(arr);

            //Console.WriteLine("Sorted array: " + string.Join(", ", arr));
            #endregion
            //#region Q2
            //ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original ArrayList:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");
            //Console.WriteLine();

            //ReverseArrayList(myList);

            //Console.WriteLine("Reversed ArrayList:");
            //foreach (var item in myList)
            //    Console.Write(item + " ");
            //#endregion

            //#region Q3
            //Console.WriteLine("Enter The size of the array");
            //int size = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter the numbers of the query");
            //int NQurey = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //for(int i = 0;i < NQurey; i++) 
            //{
            //    Console.WriteLine($"Enter number {i + 1}:");
            //    arr[i] = int.Parse(Console.ReadLine());

            //}
            //for (int q = 0; q < NQurey; q++)
            //{
            //    Console.WriteLine("Enter X:");
            //    int x = int.Parse(Console.ReadLine());

            //    int count = 0;
            //    foreach (int num in arr)
            //    {
            //        if (num > x)
            //            count++;
            //    }

            //    Console.WriteLine(count);
            //}

            //#endregion

            //#region Q4
            //Console.WriteLine("Enter the size of the array:");
            //int n = int.Parse(Console.ReadLine());

            //int[] arr = new int[n];
            //Console.WriteLine("Enter the elements:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //bool isPalindrome = true;
            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - i - 1])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isPalindrome ? "YES" : "NO");
            //#endregion
            //#region Q5
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(10);
            //queue.Enqueue(20);
            //queue.Enqueue(30);
            //queue.Enqueue(40);

            //Console.WriteLine("Original Queue:");
            //foreach (var item in queue)
            //    Console.Write(item + " ");
            //Console.WriteLine();

            //ReverseQueue(queue);

            //Console.WriteLine("Reversed Queue:");
            //foreach (var item in queue)
            //    Console.Write(item + " ");
            //#endregion
            //#region Q6
            //Console.WriteLine("Enter a string to check if it is balanced:");
            //string input = Console.ReadLine();
            //bool isBalanced = Isblanced.IsBalanced(input);
            //if (isBalanced)
            //{
            //    Console.WriteLine("The string is balanced.");
            //}
            //else
            //{
            //    Console.WriteLine("The string is not balanced.");
            //}
            //#endregion
            //#region Q7
            //int[] arr = { 1, 3, 2, 3, 1 };
            //int[] result = RemoveDuplicates.Remove(arr);

            //Console.WriteLine("Array without duplicates:");
            //foreach (var num in result)
            //{
            //    Console.Write(num + " ");
            //}
            //#endregion
            //#region Q8
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //Console.WriteLine("Before removing odd numbers:");
            //foreach (var num in numbers)
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //Removeodd.RemoveOddNumbers(numbers); 

            //Console.WriteLine("After removing odd numbers:");
            //foreach (var num in numbers)
            //    Console.Write(num + " ");
            //#endregion
            //#region Q9
            //Queue queue = new Queue();


            //queue.Enqueue(1);        
            //queue.Enqueue("Apple");  
            //queue.Enqueue(5.28);     

            //Console.WriteLine("Queue contents:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            //#endregion
            // #region Q10
            // Stack<int> mystack = new Stack<int>();
            // StackSearch stack = new StackSearch();
            //stack.stackpush(mystack, new int[] { 10, 20, 30, 40, 50 });

            // Console.Write("Enter target value: ");
            // int target = int.Parse(Console.ReadLine());

            // stack.SearchTarget(mystack, target);
            // #endregion

            //#region Q11
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };

            //int[] result = ArrayIntersect.intersectin(arr1, arr2);

            //Console.WriteLine("[" + string.Join(", ", result) + "]");
            //#endregion
            //#region Q12
            //List<int> nums = new List<int> { 1, 2, 3, 7, 5 };
            //int target = 12;

            //var result = SublistSumFinder.FindSublistWithSum(nums, target);

            //if (result.Count > 0)
            //    Console.WriteLine($"[{string.Join(", ", result)}]");
            //else
            //    Console.WriteLine("No sublist found.");
            //#endregion
            #region Q13
            Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            int k = 3;

            QueueReverser.ReverseFirstKElements(queue, k);

            Console.WriteLine($"[{string.Join(", ", queue)}]");
            #endregion
        }

    }
}

                        