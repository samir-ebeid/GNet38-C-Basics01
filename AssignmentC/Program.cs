using AssignmentC;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;



#region Question 1ذ
//Q1 . Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object. Print it.
Book book = new Book("C# Basics", 300);
object obj = book;
Console.WriteLine(obj);
#endregion


#region Question 2
//Q2 . Using the Book class above, print the result of calling ToString(), Equals() (compare book with itself), GetHashCode(), and GetType() on book.
Console.WriteLine(book.ToString());
Console.WriteLine(book.Equals(book));
Console.WriteLine(book.GetHashCode());
Console.WriteLine(book.GetType());
#endregion


#region Question 3
//Q3 . Look at the line below. Is it a compile-time error, a runtime error, or a logical error? Fix it. int pages = "464"; Compile - time error — you can't put text (string) into an int variable. int pages = 464;
int pages = 464;
Console.WriteLine(pages);
#endregion


#region Question 4
//Q4 . Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by zero", and then prints "Done" in a finally block.
try
{
   int x = 10;
    int y = 0;
    int result = x / y;
}
catch (DivideByZeroException ex)
{
    Console.WriteLine("Cannot divide by zero: " + ex.Message);
}
finally
{
    Console.WriteLine("Done");
}

#endregion


#region Question 5
//Q5 . Declare an int pages = 300; then store it in a double variable without using a cast.
int pageCount = 300;

double pagesDouble = pageCount;
Console.WriteLine(pageCount);
Console.WriteLine(pagesDouble);
#endregion

#region Question 6
//Q6. Declare a double price = 49.99; then convert it into an int using a cast.
double price = 19.99;
int intPrice = (int)price;
Console.WriteLine(intPrice);
#endregion

#region Question 7
//Q7 . Given string pagesText = "464";, convert it into an int using the Convert class.
string pagesText = "464";
int pagesNumber = Convert.ToInt32(pagesText);
Console.WriteLine(pagesNumber);
#endregion

#region Question 8
//Q8 . Given string yearText = "2023";, convert it using int.Parse(). Then given string badText = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
string yearText = "2023";
int year = int.Parse(yearText);
Console.WriteLine(year);
string badText = "abc";
bool success = int.TryParse(badText , out int value);
if (!success)
{
    Console.WriteLine("Invalid number");
}

#endregion

#region Question 9
//Q9. Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string.
int bookPages = 464;
string pagesString = bookPages.ToString();
Console.WriteLine(pagesString.GetType());
#endregion

#region Question 10
//Q10. Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.
int copies = 100;
object boxesObject = copies;
int unboxedCopies = (int)boxesObject;
Console.WriteLine(boxesObject);
Console.WriteLine(unboxedCopies);
#endregion

#region Question 11
//Q11 . Declare an int? year = null;. Print whether it has a value, then assign it 2023 and print its value.
int? year1 = null;
Console.WriteLine(year1.HasValue);
year1 = 2023;
Console.WriteLine(year1);

#endregion

#region Question 12
//Q12 . Declare a string? reviewer = null;. Print whether it is null. 
string? reviewer = null;
Console.WriteLine(reviewer == null);
#endregion

#region Question 13
//Q13 . Declare a Book? book = null;. Use ?. to safely read book.Title without crashing the program, and print the result.
Book? nullBook = null;
string? title = nullBook?.Title;
Console.WriteLine(title);
#endregion

#region Question 14
//Q14 . Using title from the previous question, use ?? to print "Untitled" if title is null. Then use ??= to assign title the value "Untitled" only if it's still null.
Console.WriteLine(title ?? "Untitled");
title??= "Untitled";
Console.WriteLine(title);
#endregion

#region Question 15
//Q15 . Given string? name = "Ahmed"; (you are sure it's not null here), assign it to a non-nullable string confirmedName using the ! operator.
string? name = "Ahmed";
string confirmedName = name!;
Console.WriteLine(confirmedName);
#endregion
