// TODO: Implement the ArrayLib static class described in Lab_Instructions.md.


public static int LinearSearch(int[] arr, int target)
{
    for (int i=0; i< arr.Length; i++) 
    {
        if(arr[i]== target)
        {
            return i;
        }
    }
    return -1;
}


public static int FindMin(int[] arr)
{
    for (int i=0; i< arr.Length; i++)
    {
        if (arr[i]< min)
        {
            min=arr[i];
        }
    } 
    return min;
}

public static int FindMinIndex(int[] arr, int startIndex)
{
    int min=0;
    for (int i=0; i<arr.Length; i++)
    {
        if (arr [i]<arr[min])
        {
            min=i;
        }
    }
    return min;
}


public static int FindMax(int[] arr)
{
        int max= int.MinValue;
        for( int i=0 ; i< arr.Length ; i++)
        {
            if ( max < arr[i])
            {
                max = arr[i];
            }
        }
        return max;
}


public static void Swap(int[] arr, int index1, int index2)
{
    int element= arr[index1];
    arr[index1]=arr[index2];
    arr[index2]=element;
}

public static void ReverseArray(int[] arr)
{
    for ( int i=0 ; i< arr.Length/2; i++)
    {
        Swap(arr,i,arr.Length-1-i);
    }
}

public static void SelectionSort(int[]arr)

{
        for(int=0; i< arr.Length-1; i++)
}
    int minInd =FindMinIndex(arr,i+1)
 {
    int minInd=FindMinIndex(arr,i);

    Swap(arr,i,minInd);

}

public static void InsertionSort(int[] arr)
{
        for(int i=1; i<arr.Length ; i++)
        int sortingValue=arr[i];
        int comparingIndex= i-1;
        
        while(comparingIndex >= 0 && sortingValue< arr[comparingIndex])
        {
            arr[comparingIndex + 1]= arr[comparingIndex]
            comparingIndex -- ;
        }
       arr[comparingIndex+1]= sortingValue; 
}
   

   public static int BinarySearch(int[] arr, int target)
   int left= arr[0];
   int right= arr[arr.Length-1];

while (left<=right)
{
    int mid=(right-left)/2;
if (mid==0){
    break;
}
else if( arr[mid]== target){
    return mid;
}
else if (arr[mid]<target){
    left=mid +1 ;
}
else{
    right= mid-1;
}
}
return -1;


using System;

class Program
{
    static void Main()
    {
        int[] scores = { 78, 92, 45, 88, 76, 95, 67, 84, 91, 73 };
        
        Console.WriteLine("=== Student Score Analysis ===");
        Console.WriteLine($"Original: [{string.Join(", ", scores)}]");

        // Use ArrayLib methods
        int min = ArrayLib.FindMin(scores);
        int max = ArrayLib.FindMax(scores);

        Console.WriteLine($"Minimum score: {min}");
        Console.WriteLine($"Maximum score: {max}");

        // Sort the array using your library method
        ArrayLib.SelectionSort(scores);
        Console.WriteLine($"Sorted: [{string.Join(", ", scores)}]");

        // Search for a specific score (example: 88)
        int target = 88;
        int index = ArrayLib.BinarySearch(scores, target);

        if (index != -1)
            Console.WriteLine($"Searching for {target}: Found at index {index}");
        else
            Console.WriteLine($"Searching for {target}: Not found");
    }
}






public static bool IsSorted(int[] arr)
{
    for (int i = 0; i < arr.Length - 1; i++)
    {
        if (arr[i] > arr[i + 1])
            return false;
    }
    return true;
}



public static int CountOccurrences(int[] arr, int value)
{
    int count = 0;

    foreach (int num in arr)
    {
        if (num == value)
            count++;
    }

    return count;
}


Console.Write("Enter a score to find all indices: ");
int searchValue = int.Parse(Console.ReadLine());

int[] foundIndices = ArrayLib.FindAllIndices(scores, searchValue);

if (foundIndices.Length == 0)
    Console.WriteLine($"The score {searchValue} was not found in the array.");
else
    Console.WriteLine($"The score {searchValue} was found at indices: [{string.Join(", ", foundIndices)}]");


    using System;

class Program
{
    static void Main()
    {
        int[] grades = { 78, 92, 45, 88, 76, 95, 67, 84, 55, 91, 73, 82 };
        
        Console.WriteLine("=== Grade Statistics ===");
        Console.WriteLine($"All grades: [{string.Join(", ", grades)}]");

        // Use ArrayLib methods
        int min = ArrayLib.FindMin(grades);
        int max = ArrayLib.FindMax(grades);

        Console.WriteLine($"Lowest grade: {min}");
        Console.WriteLine($"Highest grade: {max}");

        // Sort grades
        ArrayLib.SelectionSort(grades);
        Console.WriteLine($"Sorted grades: [{string.Join(", ", grades)}]");

    
        // Count pass/fail
        int passCount = 0;
        int failCount = 0;
        for (int i = 0; i < grades.Length; i++)
        {
            if (grades[i] >= 60)
                passCount++;
            else
                failCount++;
        }

        Console.WriteLine($"Students passed: {passCount}");
        Console.WriteLine($"Students failed: {failCount}");
    }
}


using System;

class Program
{
    static void Main()
    {
        // Simulate a sorted catalog of book IDs
        int[] catalog = { 1001, 1005, 1012, 1023, 1034, 1045, 1056, 1067, 1078, 1089 };

        Console.WriteLine("=== Library Catalog Search ===");
        Console.Write("Enter book ID to search: ");
        int bookId = int.Parse(Console.ReadLine());

        // Use BinarySearch from ArrayLib
        int index = ArrayLib.BinarySearch(catalog, bookId);

        if (index != -1)
        {
            Console.WriteLine($"Book ID {bookId} found at index {index}.");
        }
        else
        {
            Console.WriteLine($"Book ID {bookId} not found in catalog.");
        }
    }
}