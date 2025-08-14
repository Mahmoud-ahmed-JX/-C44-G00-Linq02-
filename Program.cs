using System.Collections;
using System.Diagnostics.Metrics;
using System.Net;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading;
using static Linq2.ListGenerator;
namespace Linq2
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region LINQ - Aggregate Operators

            //1. Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddCount = Arr.Count(X => X % 2 == 1);
            //Console.WriteLine($"Number of odd numbers: {oddCount}");

            //2. Return a list of customers and how many orders each has.

            //var res = CustomersList.Select(C => new {
            //    C.CustomerID, C.CustomerName, C.Address,C.City,C.Region, C.PostalCode, C.Country, C.Phone, C.Fax,OrdersNumbers=C.Orders.Count()}
            //);


            //3. Return a list of categories and how many products each has
            //var res = ProductsList.Select(C => new
            //{ C.Category, ProductNumbers = ProductsList.Where(P => P.Category == C.Category).Count() }
            //).Distinct();


            //4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = Arr.Sum();
            //Console.WriteLine(res);


            //5. Get the total number of characters of all words in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First).
            //var res = File.ReadAllLines("D:\\courses\\Route\\LINQ\\Files\\dictionary_english.txt").Sum(C=>C.Length);
            //Console.WriteLine(res);


            //6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var arr = File.ReadAllLines("D:\\courses\\Route\\LINQ\\Files\\dictionary_english.txt");
            //int min=    arr.Min(C=>C.Length);
            //var res=(from item in arr
            //        where item.Length == min
            //        select item).FirstOrDefault();
            //Console.WriteLine(res);


            //7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var arr = File.ReadAllLines("D:\\courses\\Route\\LINQ\\Files\\dictionary_english.txt");
            //int Max=    arr.Max(C=>C.Length);
            //var res=(from item in arr
            //         where item.Length == Max
            //         select item).FirstOrDefault();
            //Console.WriteLine(res);

            //8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var arr = File.ReadAllLines("D:\\courses\\Route\\LINQ\\Files\\dictionary_english.txt");
            //var Avg=Math.Round( arr.Average(C => C.Length));
            //var res=(from item in arr
            //         where item.Length==Avg
            //         select item).FirstOrDefault();
            //Console.WriteLine(res);

            #endregion
            #region LINQ - Ordering Operators
            //1.Sort a list of products by name

            //var res=ProductsList.OrderBy(C => C.ProductName);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.ProductName);
            //}


            //2. Uses a custom comparer to do a case-insensitive sort of the words in an array.

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(C =>C.ToLower() );//Arr.OrderBy(C => C, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //3. Sort a list of products by units in stock from highest to lowest.

            //var res = ProductsList.OrderByDescending(P => P.UnitsInStock);
            //foreach(var item in res)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitsInStock} units in stock");
            //}


            //4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var res = Arr.OrderBy(C => C.Length).ThenBy(C => C);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}


            //5. Sort first by-word length and then by a case-insensitive sort of the words in an array.

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res=Arr.OrderBy(C=>C.Length).ThenBy(C=>C,StringComparer.OrdinalIgnoreCase);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var res=ProductsList.OrderBy(C => C.Category).ThenByDescending(C => C.UnitPrice);
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.Category} - {item.UnitPrice:C}");
            //}

            //7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(C => C.Length).ThenByDescending(C => C, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var res = Arr.Where(C => C.Length>1&& C[1]=='i').Reverse();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region LINQ – Transformation Operators
            //1. Return a sequence of just the names of a list of products.

            //List<string> res=ProductsList.Select(C=>C.ProductName).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).

            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var res = words.Select(C => new
            //{
            //    UpperCase = C.ToUpper(),
            //    LowerCase = C.ToLower()
            //}).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Upper: {item.UpperCase}, Lower: {item.LowerCase}");
            //}

            //3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var res = ProductsList.Select(P => new
            //{
            //    P.ProductID,
            //    P.ProductName,
            //    P.Category,
            //    Price = P.UnitPrice,
            //}).ToList();
            //foreach(var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var res = Arr.Select((num, i) => new {number= num,InPlace= num == i });
            //Console.WriteLine("Number: In-Place?");
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.number} : {item.InPlace}");
            //}

            //5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var res=numbersA.SelectMany(a=>numbersB, (a, b) => new { A = a, B = b }).Where(P => P.A <P.B).ToList();
            //Console.WriteLine("Pairs where a < b");
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.A} is less than {item.B}");
            //}


            //6. Select all orders where the order total is less than 500.00.

            //var res = CustomersList.SelectMany(C => C.Orders, (C, O) => O).Where(O => O.Total < 500.00M).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.ToString());
            //}


            //7. Select all orders where the order was made in 1998 or later.

            //var res=CustomersList.SelectMany(C=>C.Orders).Where( O => O.OrderDate >= DateTime.Parse("1998-01-01")).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.ToString());
            //}

            #endregion
        }

    }
}
