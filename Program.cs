{
    int[] data = { 10, 25, 30, 45, 50 };
    
    int index1 = ArrayLib.LinearSearch(data, 30);
    Console.WriteLine($"Found 30 at index: {index1}");  // Should be 2
    
    int index2 = ArrayLib.LinearSearch(data, 99);
    Console.WriteLine($"Found 99 at index: {index2}");  // Should be -1
}

{
    int[] scores = { 95, 72, 88, 65, 90 };
    
    int lowest = ArrayLib.FindMin(scores);
    Console.WriteLine($"Lowest score: {lowest}");  // Should be 65
}

{
    int[] items = { 10, 20, 30, 40, 50 };
    Console.WriteLine($"Before: [{string.Join(", ", items)}]");
    
    ArrayLib.Swap(items, 1, 3);
    Console.WriteLine($"After swap(1,3): [{string.Join(", ", items)}]");
    // Should be: [10, 40, 30, 20, 50]
}

{
    int[] numbers = { 1, 2, 3, 4, 5 };
    Console.WriteLine($"Before: [{string.Join(", ", numbers)}]");
    
    ArrayLib.ReverseArray(numbers);
    Console.WriteLine($"After: [{string.Join(", ", numbers)}]");
    // Should be: [5, 4, 3, 2, 1]
}

{
    int[] unsorted = { 64, 25, 12, 22, 11 };
    Console.WriteLine($"Before: [{string.Join(", ", unsorted)}]");
    
    ArrayLib.SelectionSort(unsorted);
    Console.WriteLine($"After: [{string.Join(", ", unsorted)}]");
    // Should be: [11, 12, 22, 25, 64]
}

{
    int[] unsorted = { 64, 25, 12, 22, 11 };
    Console.WriteLine($"Before: [{string.Join(", ", unsorted)}]");
    
    ArrayLib.InsertionSort(unsorted);
    Console.WriteLine($"After: [{string.Join(", ", unsorted)}]");
    // Should be: [11, 12, 22, 25, 64]
}

{
    int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 67 };
    
    int index1 = ArrayLib.BinarySearch(sorted, 23);
    Console.WriteLine($"Found 23 at index: {index1}");  // Should be 5
    
    int index2 = ArrayLib.BinarySearch(sorted, 99);
    Console.WriteLine($"Found 99 at index: {index2}");  // Should be -1
}


{
    int[] sorted = { 1, 2, 3, 4, 5 };
    int[] unsorted = { 3, 1, 4, 2, 5 };
    
    Console.WriteLine($"Is [1,2,3,4,5] sorted? {ArrayLib.IsSorted(sorted)}");      // true
    Console.WriteLine($"Is [3,1,4,2,5] sorted? {ArrayLib.IsSorted(unsorted)}");    // false
}



{
    int[] grades = { 85, 90, 85, 78, 90, 85, 92 };
    
    int count = ArrayLib.CountOccurrences(grades, 85);
    Console.WriteLine($"The grade 85 appears {count} times");  // Should be 3

}


{
    int[] numbers = { 5, 2, 8, 2, 9, 2, 1 };
    
    int[] indices = ArrayLib.FindAllIndices(numbers, 2);
    Console.WriteLine($"Value 2 found at indices: [{string.Join(", ", indices)}]");
    // Should be: [1, 3, 5]
}
