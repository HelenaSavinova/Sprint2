using System;
using System.Linq.Expressions;

Console.WriteLine("Hello, Bubble!");

void BubbleSort()
{
   // int[] arr = [7, 4, 5, 3, 1, 8, 2, 6];
    int[] arr = [8, 3, 6, 0, 4, 3, 2, 1];

   int arrLength = arr.Length;
   int count = 0;

 for (int k = 0; k < arrLength; k++){
    for (int i = 0; i < arrLength-1; i++)
    {   
        count++;
        if (arr[i] > arr[i+1]) 
        {
            int temp = arr[i];   
            arr[i] = arr[i+1];  
            arr[i+1] = temp;
        }  
    }
}
    foreach (int element in arr)
    {
        Console.WriteLine(element);
    }
    Console.WriteLine(count);

}


BubbleSort();