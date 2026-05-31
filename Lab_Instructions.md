# Array Library Lab - Methods and Classes

## Objective
Learn to organize and reuse code by:
- Creating methods that encapsulate reusable behaviors
- Building a static class library for array operations
- Refactoring existing code to use your library
- Understanding the benefits of abstraction

## Prerequisites
You should have completed the Searching and Sorting worksheet and have working implementations of:
- Linear search
- Finding minimum/maximum
- Swapping elements
- Selection sort and/or insertion sort
- Binary search

---

## Introduction: The Problem with Copy-Paste Programming

Imagine you need to find the minimum value in an array 10 different times in your program. Would you copy-paste the same loop 10 times?

```csharp
// First time
int min1 = int.MaxValue;
for (int i = 0; i < array1.Length; i++) {
    if (array1[i] < min1) min1 = array1[i];
}

// Second time - same code, different array!
int min2 = int.MaxValue;
for (int i = 0; i < array2.Length; i++) {
    if (array2[i] < min2) min2 = array2[i];
}

// Third time... this is getting tedious...
```

**Problems with this approach:**
1. **Repetitive**: Writing the same logic over and over
2. **Error-prone**: One typo means fixing it in many places
3. **Hard to maintain**: Improving the algorithm requires changing every copy
4. **Cluttered**: The important logic gets buried in repetition

**The solution: Methods**

Methods let us write the logic once and reuse it everywhere:

```csharp
// Write once
static int FindMin(int[] arr) {
    int min = int.MaxValue;
    for (int i = 0; i < arr.Length; i++) {
        if (arr[i] < min) min = arr[i];
    }
    return min;
}

// Use many times
int min1 = FindMin(array1);
int min2 = FindMin(array2);
int min3 = FindMin(array3);
```

---

## Understanding Methods

### What is a Method?

A method is a named block of code that:
- Takes input (parameters)
- Performs a specific task
- Optionally returns output

### Method Anatomy

```csharp
//    ↓ return type (what it gives back)
static int FindMinIndex(int[] arr, int startIndex) {
//         ↑ method name          ↑ parameters (what info it needs)
    
    int minIndex = startIndex;
    for (int i = startIndex + 1; i < arr.Length; i++) {
        if (arr[i] < arr[minIndex]) {
            minIndex = i;
        }
    }
    return minIndex;  // ← returns a value
//  ↑ return statement
}
```

**This code can be read as:** "The static method FindMinIndex takes an integer array and a starting index as input, and returns an int representing the index of the minimum value."

**Key Components:**
- `static`: Makes the method belong to the **class** (ArrayLib), not to an instance/object
- `int`: The type of value this method returns (what it gives back)
- `FindMinIndex`: The name of the method - describes what it does or what it returns
- `(int[] arr, int startIndex)`: Parameters - the information or data the method needs to compute/run
- `return minIndex;`: Sends a value back to whoever called the method

### Static Methods vs Instance Methods

**Static methods** belong to the class itself:
```csharp
// Static class with static methods
public static class MathUtils {
    public static int Add(int a, int b) {
        return a + b;
    }
}

// Call it using the class name
int sum = MathUtils.Add(5, 3);  // No object needed!
```

**This code can be read as:** "The static method Add in the MathUtils class takes two integers as input and returns their sum as an int."

**Instance methods** belong to objects created from a class:
```csharp
// Regular class with instance methods
public class Counter {
    private int count;  // Each object has its own count
    
    public void Increment() {
        count++;  // Modifies THIS object's count
    }
    
    public int GetCount() {
        return count;  // Returns THIS object's count
    }
}

// Must create an object first
Counter c1 = new Counter();  // Create first counter object
Counter c2 = new Counter();  // Create second counter object

c1.Increment();  // Modifies c1's count
c2.Increment();  // Modifies c2's count (different object!)
c2.Increment();

Console.WriteLine(c1.GetCount());  // 1
Console.WriteLine(c2.GetCount());  // 2 (different state!)
```

**This code can be read as:** "The instance method Increment belongs to a Counter object and modifies that specific object's internal count. Each Counter object maintains its own separate state."

**For this lab:** We use static methods because we're creating utility functions that don't need to remember any data between calls. We just need to perform operations on arrays that are passed in.

### Calling Methods

```csharp
int[] numbers = { 5, 2, 8, 1, 9 };

// Call the method and store the result
int indexOfMin = FindMinIndex(numbers, 0);

// Use the returned value
Console.WriteLine($"Min is at index {indexOfMin}");
Console.WriteLine($"Min value is {numbers[indexOfMin]}");
```

---

## Part 1: Creating the ArrayLib Class

### Setup Instructions

1. Create a new console project: `dotnet new console -n ArrayLibLab`
2. Navigate into the directory: `cd ArrayLibLab`
3. Create a new file called `ArrayLib.cs` in the same folder as `Program.cs`
4. Add this starter code to `ArrayLib.cs`:

```csharp
public static class ArrayLib
{
    // Your methods will go here
}
```

**What is `static class`?**
- A container for related methods
- Methods can be called without creating an object
- Perfect for utility functions like array operations
- Used like: `ArrayLib.FindMin(myArray)`

---

## Part 2: Implementing Search Methods

### Method 1: Linear Search

**Task:** Create a method that searches for a value and returns its index (or -1 if not found).

**Method Signature:**
```csharp
public static int LinearSearch(int[] arr, int target)
```

**What it should do:**
- Accept an array and a target value as parameters
- Search through the array from start to end
- Return the index where the target is found
- Return -1 if the target is not in the array

**Test your method in Program.cs:**

Open your `Program.cs` file and add this test code:

```csharp
{
    int[] data = { 10, 25, 30, 45, 50 };
    
    int index1 = ArrayLib.LinearSearch(data, 30);
    Console.WriteLine($"Found 30 at index: {index1}");  // Should be 2
    
    int index2 = ArrayLib.LinearSearch(data, 99);
    Console.WriteLine($"Found 99 at index: {index2}");  // Should be -1
}
```

**Expected Output:**
```
Found 30 at index: 2
Found 99 at index: -1
```

---

### Method 2: Find Minimum Value

**Task:** Create a method that finds and returns the smallest value in an array.

**Method Signature:**
```csharp
public static int FindMin(int[] arr)
```

**What it should do:**
- Accept an array as a parameter
- Find the smallest value in the array
- Return that minimum value

**Test your method in Program.cs:**

```csharp
{
    int[] scores = { 95, 72, 88, 65, 90 };
    
    int lowest = ArrayLib.FindMin(scores);
    Console.WriteLine($"Lowest score: {lowest}");  // Should be 65
}
```

---

### Method 3: Find Minimum Index

**Task:** Create a method that finds the INDEX of the minimum value in a range of the array.

**Method Signature:**
```csharp
public static int FindMinIndex(int[] arr, int startIndex)
```

**What it should do:**
- Accept an array and a starting index as parameters
- Search from `startIndex` to the end of the array
- Return the index where the minimum value is located

**Why is this useful?** This is a key building block for selection sort!

**Test your method in Program.cs:**

```csharp
{
    int[] values = { 64, 25, 12, 22, 11 };
    
    int index1 = ArrayLib.FindMinIndex(values, 0);
    Console.WriteLine($"Min from index 0: position {index1}");  // Should be 4 (value 11)
    
    int index2 = ArrayLib.FindMinIndex(values, 2);
    Console.WriteLine($"Min from index 2: position {index2}");  // Should be 4 (value 11)
}
```

---

### Method 4: Find Maximum Value

**Task:** Create a method that finds and returns the largest value in an array.

**Method Signature:**
```csharp
public static int FindMax(int[] arr)
```

**Challenge:** Can you implement this by modifying your FindMin logic?

**Test your method in Program.cs:**

```csharp
{
    int[] temperatures = { 72, 68, 75, 71, 80, 77 };
    
    int highest = ArrayLib.FindMax(temperatures);
    Console.WriteLine($"Highest temperature: {highest}");  // Should be 80
}
```

---

## Part 3: Implementing Manipulation Methods

### Method 5: Swap Elements

**Task:** Create a method that swaps two elements in an array.

**Method Signature:**
```csharp
public static void Swap(int[] arr, int index1, int index2)
```

**What it should do:**
- Accept an array and two indices
- Exchange the values at those two positions
- Note: `void` means this method doesn't return a value
- It modifies the array directly (arrays are reference types!)

**Test your method in Program.cs:**

```csharp
{
    int[] items = { 10, 20, 30, 40, 50 };
    Console.WriteLine($"Before: [{string.Join(", ", items)}]");
    
    ArrayLib.Swap(items, 1, 3);
    Console.WriteLine($"After swap(1,3): [{string.Join(", ", items)}]");
    // Should be: [10, 40, 30, 20, 50]
}
```

**Key Insight:** Methods can modify arrays! When you pass an array to a method, it gets a reference to the same array, not a copy.

---

### Method 6: Reverse Array

**Task:** Create a method that reverses an array in place.

**Method Signature:**
```csharp
public static void ReverseArray(int[] arr)
```

**What it should do:**
- Accept an array as a parameter
- Reverse the order of elements
- Modify the array directly (no return value needed)

**Hint:** You might want to use your `Swap()` method here...

**Test your method in Program.cs:**

```csharp
{
    int[] numbers = { 1, 2, 3, 4, 5 };
    Console.WriteLine($"Before: [{string.Join(", ", numbers)}]");
    
    ArrayLib.ReverseArray(numbers);
    Console.WriteLine($"After: [{string.Join(", ", numbers)}]");
    // Should be: [5, 4, 3, 2, 1]
}
```

---

## Part 4: Implementing Sorting Methods

### Method 7: Selection Sort

**Task:** Create a method that sorts an array using selection sort.

**Method Signature:**
```csharp
public static void SelectionSort(int[] arr)
```

**What it should do:**
- Accept an array as a parameter
- Sort the array in ascending order using selection sort
- Use your `FindMinIndex` and `Swap` methods to build it!

**Building blocks you already have:**
- `FindMinIndex(arr, startIndex)` - finds where the min is
- `Swap(arr, i, j)` - swaps two elements

**Think about how you might reuse these methods in your implementation.**

**The algorithm:**
For each position in the array, find the minimum in the remaining portion and swap it into place.

**Test your method in Program.cs:**

```csharp
{
    int[] unsorted = { 64, 25, 12, 22, 11 };
    Console.WriteLine($"Before: [{string.Join(", ", unsorted)}]");
    
    ArrayLib.SelectionSort(unsorted);
    Console.WriteLine($"After: [{string.Join(", ", unsorted)}]");
    // Should be: [11, 12, 22, 25, 64]
}
```

---

### Method 8: Insertion Sort

**Task:** Create a method that sorts an array using insertion sort.

**Method Signature:**
```csharp
public static void InsertionSort(int[] arr)
```

**What it should do:**
- Accept an array as a parameter
- Sort the array in ascending order using insertion sort
- Build a sorted region from left to right, inserting each element into its correct position

**Test your method in Program.cs:**

```csharp
{
    int[] unsorted = { 64, 25, 12, 22, 11 };
    Console.WriteLine($"Before: [{string.Join(", ", unsorted)}]");
    
    ArrayLib.InsertionSort(unsorted);
    Console.WriteLine($"After: [{string.Join(", ", unsorted)}]");
    // Should be: [11, 12, 22, 25, 64]
}
```

---

### Method 9: Binary Search

**Task:** Create a method that searches a SORTED array efficiently using binary search.

**Method Signature:**
```csharp
public static int BinarySearch(int[] arr, int target)
```

**What it should do:**
- Accept a SORTED array and a target value
- Search by repeatedly dividing the search space in half
- Return the index where the target is found
- Return -1 if the target is not in the array

**Important:** This method requires the array to already be sorted!

**Test your method in Program.cs:**

```csharp
{
    int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 67 };
    
    int index1 = ArrayLib.BinarySearch(sorted, 23);
    Console.WriteLine($"Found 23 at index: {index1}");  // Should be 5
    
    int index2 = ArrayLib.BinarySearch(sorted, 99);
    Console.WriteLine($"Found 99 at index: {index2}");  // Should be -1
}
```

---

## Part 5: Refactoring Your Original Code

Now comes the satisfying part - rewriting your original searching and sorting programs to use your library!

### Challenge 1: Rewrite Find Min/Max in Program.cs

**Before (without methods):**
```csharp
int[] scores = { 78, 92, 45, 88, 76, 95, 67, 84, 91, 73 };

int min = int.MaxValue;
for (int i = 0; i < scores.Length; i++) {
    if (scores[i] < min) min = scores[i];
}

int max = int.MinValue;
for (int i = 0; i < scores.Length; i++) {
    if (scores[i] > max) max = scores[i];
}

Console.WriteLine($"Min: {min}, Max: {max}");
```

**After (with your library) - write this in Program.cs:**
```csharp
int[] scores = { 78, 92, 45, 88, 76, 95, 67, 84, 91, 73 };

int min = ArrayLib.FindMin(scores);
int max = ArrayLib.FindMax(scores);

Console.WriteLine($"Min: {min}, Max: {max}");
```

**What do you notice?** Write your observations on paper:
- How many lines of code did the method version save?
- Which version is easier to understand?
- Which version would be easier to debug if there was a problem?

---

### Challenge 2: Rewrite Sort and Search in Program.cs

**Task:** Rewrite the student score analysis program from the previous lab using your ArrayLib methods in Program.cs.

**Requirements:**
1. Create an array of 10 student test scores
2. Find and display the minimum score using `ArrayLib.FindMin()`
3. Find and display the maximum score using `ArrayLib.FindMax()`
4. Sort the scores using `ArrayLib.SelectionSort()` or `ArrayLib.InsertionSort()`
5. Search for a specific score using `ArrayLib.BinarySearch()`
6. Display all results clearly

**Your implementation in Program.cs:**
```csharp
{
    int[] scores = { 78, 92, 45, 88, 76, 95, 67, 84, 91, 73 };
    
    Console.WriteLine("=== Student Score Analysis ===");
    Console.WriteLine($"Original: [{string.Join(", ", scores)}]");
    
    // Your code here using ArrayLib methods
    
}
```

**Expected output structure:**
```
=== Student Score Analysis ===
Original: [78, 92, 45, 88, 76, 95, 67, 84, 91, 73]
Minimum score: 45
Maximum score: 95
Sorted: [45, 67, 73, 76, 78, 84, 88, 91, 92, 95]
Searching for 88: Found at index 6
```

---

### Challenge 3: Compare Search Efficiency

**Task:** Modify your `LinearSearch()` and `BinarySearch()` methods to count and display how many iterations they take.

**Step 1:** Edit your methods in ArrayLib.cs to count iterations:

For `LinearSearch()`:
```csharp
public static int LinearSearch(int[] arr, int target) {
    int iterations = 0;
    
    for (int i = 0; i < arr.Length; i++) {
        iterations++;
        if (arr[i] == target) {
            Console.WriteLine($"LinearSearch took {iterations} iterations!");
            return i;
        }
    }
    
    Console.WriteLine($"LinearSearch took {iterations} iterations!");
    return -1;
}
```

For `BinarySearch()`:
```csharp
public static int BinarySearch(int[] arr, int target) {
    int iterations = 0;
    int left = 0;
    int right = arr.Length - 1;
    
    while (left <= right) {
        iterations++;
        int mid = (left + right) / 2;
        
        if (arr[mid] == target) {
            Console.WriteLine($"BinarySearch took {iterations} iterations!");
            return mid;
        }
        else if (arr[mid] < target) {
            left = mid + 1;
        }
        else {
            right = mid - 1;
        }
    }
    
    Console.WriteLine($"BinarySearch took {iterations} iterations!");
    return -1;
}
```

**Step 2:** Test both methods in Program.cs with the same sorted array:

```csharp
{
    int[] sorted = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 67, 72, 85, 91, 96 };
    int target = 91;
    
    Console.WriteLine("=== Search Comparison ===");
    
    // Test linear search
    Console.Write("Linear: ");
    int linearResult = ArrayLib.LinearSearch(sorted, target);
    Console.WriteLine($"Found at index {linearResult}");
    
    // Test binary search
    Console.Write("Binary: ");
    int binaryResult = ArrayLib.BinarySearch(sorted, target);
    Console.WriteLine($"Found at index {binaryResult}");
}
```

**Questions to answer on paper:**
- Which method took fewer iterations?
- Why is there such a big difference?
- Would the difference be even larger with a bigger array?

---

## Part 6: Extending Your Library

Now that you have a working library, add some new useful methods!

### Method 10: Check if Sorted

**Task:** Create a method that checks if an array is sorted in ascending order.

**Method Signature:**
```csharp
public static bool IsSorted(int[] arr)
```

**What it should do:**
- Return `true` if the array is sorted in ascending order
- Return `false` otherwise

**Test your method in Program.cs:**

```csharp
{
    int[] sorted = { 1, 2, 3, 4, 5 };
    int[] unsorted = { 3, 1, 4, 2, 5 };
    
    Console.WriteLine($"Is [1,2,3,4,5] sorted? {ArrayLib.IsSorted(sorted)}");      // true
    Console.WriteLine($"Is [3,1,4,2,5] sorted? {ArrayLib.IsSorted(unsorted)}");    // false
}
```

---

### Method 11: Count Occurrences

**Task:** Create a method that counts how many times a value appears in an array.

**Method Signature:**
```csharp
public static int CountOccurrences(int[] arr, int value)
```

**Test your method in Program.cs:**

```csharp
{
    int[] grades = { 85, 90, 85, 78, 90, 85, 92 };
    
    int count = ArrayLib.CountOccurrences(grades, 85);
    Console.WriteLine($"The grade 85 appears {count} times");  // Should be 3
}
```

---

### Method 12: Find All Indices (Challenge)

**Task:** Create a method that finds ALL indices where a value appears.

**Method Signature:**
```csharp
public static int[] FindAllIndices(int[] arr, int value)
```

**What it should do:**
- Find every position where the value appears
- Return a new array containing those indices
- Return an empty array if the value is not found

**Hint:** You might want to use your `CountOccurrences()` method here...

**Test your method in Program.cs:**

```csharp
{
    int[] numbers = { 5, 2, 8, 2, 9, 2, 1 };
    
    int[] indices = ArrayLib.FindAllIndices(numbers, 2);
    Console.WriteLine($"Value 2 found at indices: [{string.Join(", ", indices)}]");
    // Should be: [1, 3, 5]
}
```

---

## Part 7: Practical Applications

### Application 1: Grade Statistics Calculator in Program.cs

**Task:** Build a complete program that uses multiple library methods to analyze student grades.

**Requirements:**
Create a program in Program.cs that:
1. Stores an array of student grades
2. Uses `FindMin()` to find the lowest grade
3. Uses `FindMax()` to find the highest grade
4. Uses `SelectionSort()` or `InsertionSort()` to sort the grades
5. Calculates and displays the median grade (middle value after sorting)
6. Counts how many students passed (≥ 60) and failed (< 60)

**Starter code for Program.cs:**
```csharp
{
    int[] grades = { 78, 92, 45, 88, 76, 95, 67, 84, 55, 91, 73, 82 };
    
    Console.WriteLine("=== Grade Statistics ===");
    Console.WriteLine($"All grades: [{string.Join(", ", grades)}]");
    
    // Use your ArrayLib methods to calculate and display:
    // - Lowest grade
    // - Highest grade
    // - Median grade (after sorting)
    // - Pass/Fail counts
    
}
```

---

### Application 2: Library Catalog Search in Program.cs

**Task:** Simulate a library catalog system using your search methods.

**Scenario:** You have arrays storing book IDs and you need to check if books are available.

**Requirements:**
1. Create a sorted array of available book IDs (1000s)
2. Prompt the user to enter a book ID to search for
3. Use `BinarySearch()` to quickly check if the book is available
4. Display whether the book was found and at what position

**Starter code for Program.cs:**
```csharp
{
    // Simulate a sorted catalog of book IDs
    int[] catalog = { 1001, 1005, 1012, 1023, 1034, 1045, 1056, 1067, 1078, 1089 };
    
    Console.WriteLine("=== Library Catalog Search ===");
    Console.Write("Enter book ID to search: ");
    int bookId = int.Parse(Console.ReadLine());
    
    // Use BinarySearch to find the book
    // Display appropriate message
    
}
```

---

## Reflection Questions

Write your answers on paper:

1. **Code Reuse**: How many times did you reuse methods you wrote? Give specific examples.

2. **Maintainability**: If you found a bug in your selection sort logic, would you rather fix it in:
   - 5 different places where you copy-pasted the code?
   - 1 place in the `ArrayLib.SelectionSort()` method?
   
   Explain why.

3. **Readability**: Compare these two code snippets:

```csharp
// Version A
int min = int.MaxValue;
for (int i = 0; i < scores.Length; i++) {
    if (scores[i] < min) min = scores[i];
}

// Version B
int min = ArrayLib.FindMin(scores);
```

Which version makes it clearer what the code is trying to do? Why?

4. **Abstraction**: What does "abstraction" mean in programming? How did creating methods help you abstract away complexity?

5. **Building Blocks**: How did having `FindMinIndex()` and `Swap()` methods make implementing `SelectionSort()` easier?

6. **Future Reuse**: Name 3 programs you could write in the future that would benefit from having your ArrayLib class available.