using ASSLINQ;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using static ASSLINQ.ListGenerators;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LINQ_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Restriction Operators
		
            #region Q1
            //1.Find all products that are out of stock.

            //fluent syntax 
            var result = ProductList.Where((p) => p.UnitsInStock == 0);

            ////query syntax
            result = from p in ProductList
                     where p.UnitsInStock == 0
                     select p;

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q2
            //2.Find all products that are in stock and cost more than 3.00 per unit.

            //fluent syntax
            var result2 = ProductList.Where((p) => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

            //query syntax
            result2 = from p in ProductList
                      where p.UnitsInStock > 0 && p.UnitPrice > 3
                      select p;

            foreach (var item in result2)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q3
            //3.Returns digits whose name is shorter than their value.
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //fluent syntax
            var result3 = Arr.Where((s, i) => s.Length < i);

            //query syntax
            result3 = from s in Arr.Select((s, i) => new { Value = s, Index = i })
                      where s.Value.Length < s.Index
                      select s.Value;

            foreach (var item in result3)
            {
                Console.WriteLine(item);
            }

            #endregion

            #endregion

            #region LINQ - Element Operators

            #region Q1
            //1.Get first Product out of Stock

            //fluent syntax
            var firstPoutofStock = ProductList.Where((p) => p.UnitsInStock == 0).First();

            //query syntax
            firstPoutofStock = (from p in ProductList
                                where p.UnitsInStock == 0
                                select p).First();

            Console.WriteLine(firstPoutofStock);
            #endregion

            #region Q2
            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //fluent syntax
            var firsrtPOver1000=ProductList.FirstOrDefault((p) => p.UnitPrice > 1000);

            //query syntax
            firsrtPOver1000 = (from p in ProductList
                              where p.UnitPrice > 1000
                              select p).FirstOrDefault();

            Console.WriteLine(firsrtPOver1000);

            #endregion

            #region Q3
            //3.Retrieve the second number greater than 5
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var secondNumberGreaterThan5 = arr.Where((n) => n > 5).Skip(1).FirstOrDefault();

            //query syntax
            secondNumberGreaterThan5 = (from n in arr 
                                       where n > 5
                                       select n).Skip(1).FirstOrDefault();

            Console.WriteLine(secondNumberGreaterThan5);

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1
            //1.Uses Count to get the number of odd numbers in the array 
            int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var CountOddNumbers = arr2.Count(n => n % 2 == 1);

            //query syntax
            CountOddNumbers = (from n in arr2
                              where n % 2 == 1
                              select n).Count();

            Console.WriteLine(CountOddNumbers);
            #endregion

            #region Q2
            //2. Return a list of customers and how many orders each has.

            //fluent syntax 
            var customerOrderCount = CustomerList
                .Select(c => new {c.CustomerName, ordercount = c.Orders.Count()});

            //query syntax
            customerOrderCount = from c in CustomerList
                                 select new {c.CustomerName, ordercount = c.Orders.Count()};

            foreach (var item in customerOrderCount)
            {
                Console.WriteLine($"{item.CustomerName} has {item.ordercount} orders.");
            }
            #endregion

            #region Q3
            //3.Return a list of categories and how many products each has
            //fluent syntax
            var categoryProductCount = ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, ProductCount = g.Count()});

            //query syntax
            categoryProductCount = from p in ProductList
                                   group p by p.Category into g
                                   select new { Category = g.Key, ProductCount = g.Count() };

            foreach (var item in categoryProductCount)
            {
                Console.WriteLine($"{item.Category} has {item.ProductCount} products.");
            }




            #endregion

            #region Q4
            //4.Get the total of the numbers in an array.
            int[] arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //fluent syntax
            var total = arr3.Sum();

            //query syntax
            total = (from n in arr3
                     select n).Sum();

            Console.WriteLine(total);

            #endregion

            #region Q5
            //5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            string[] dictionaryWords = File.ReadAllLines("dictionary_english.txt");

            //fluent syntax
            var totalCharacters = dictionaryWords.Sum(word => word.Length);

            //query syntax
            totalCharacters = (from word in dictionaryWords
                               select word.Length).Sum();

            Console.WriteLine(totalCharacters);

            #endregion

            #region Q6
            //6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //fluent syntax
            var shortestWordLength = dictionaryWords.Min(word => word.Length);

            //query syntax
            shortestWordLength = (from word in dictionaryWords
                                  select word.Length).Min();

            Console.WriteLine(shortestWordLength);

            #endregion

            #region Q7
            //7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //fluent syntax
            var longestWordLength = dictionaryWords.Max(word => word.Length);

            //query syntax
            longestWordLength = (from word in dictionaryWords
                                 select word.Length).Max();

            Console.WriteLine(longestWordLength);

            #endregion

            #region Q8
            //8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //fluent syntax

            var averageWordLength = dictionaryWords.Average(word => word.Length);

            //query syntax
            averageWordLength = (from word in dictionaryWords
                                 select word.Length).Average();

            Console.WriteLine(averageWordLength);
            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region Q1
            //1.Sort a list of products by name

            //fluent syntax
            var sortedProductByName = ProductList.OrderBy(p => p.ProductName);

            //query syntax
            sortedProductByName = from p in ProductList
                                  orderby p.ProductName
                                  select p;

            foreach (var item in sortedProductByName)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Q2
            //2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            string[] arr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //fluent syntax
            var sortedWords = arr4.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);

            //query syntax
            sortedWords = from s in arr4
                          orderby s.ToLower()
                          select s;

            foreach (var item in sortedWords)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Q3
            //3.Sort a list of products by units in stock from highest to lowest.

            //fluent syntax
            var sortedProductByStock = ProductList.OrderByDescending(p => p.UnitsInStock);

            //query syntax
            sortedProductByStock = from p in ProductList
                                   orderby p.UnitsInStock descending
                                   select p;

            foreach (var item in sortedProductByStock)
            {
                Console.WriteLine(item);
            }


            #endregion

            #region Q4
            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] arr5 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //fluent syntax
            var sortedDigits = arr5
                .OrderBy(s => s.Length)
                .ThenBy(s => s);

            //query syntax
            sortedDigits = from s in arr5
                           orderby s.Length, s
                           select s;

            foreach (var item in sortedDigits)
            {
                Console.WriteLine(item);
            }

            #region Q5

            #endregion

            #endregion

            #region Q5
            //Sort first by - word length and then by a case -insensitive sort of the words in an array.
             string[] arr6 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //fluent syntax
            var sortedWordsByLength= arr6.OrderBy(s=>s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

            //query syntax
            sortedWordsByLength = from s in arr6
                                  orderby s.Length, s.ToLower()
                                  select s;

            foreach (var item in sortedWordsByLength)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q6
            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //fluent syntax
            var sortedProductByCategoryAndPrice = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            //query syntax
            sortedProductByCategoryAndPrice = from p in ProductList
                                              orderby p.Category, p.UnitPrice descending
                                              select p;

            foreach (var item in sortedProductByCategoryAndPrice)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Q7
            //7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.
            string[] arr7 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //fluent syntax
            var sortedWordsByLengthAndDesc = arr7
                .OrderBy(s => s.Length)
                .ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);

            //query syntax
            sortedWordsByLengthAndDesc = from s in arr7
                                         orderby s.Length, s.ToLower() descending
                                         select s;

            foreach (var item in sortedWordsByLengthAndDesc)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Q8
            //8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            string[] arr8 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //fluent syntax
            var reversedDigitsWithI = arr8
                .Where(s => s.Length > 1 && s[1] == 'i')
                .Reverse();

            //query syntax
            reversedDigitsWithI = (from s in arr8
                                   where s.Length > 1 && s[1] == 'i'
                                   select s).Reverse();

            foreach (var item in reversedDigitsWithI)
            {
                Console.WriteLine(item);
            }

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region Q1
            //1.Return a sequence of just the names of a list of products.

            //fluent syntax
            var productNames = ProductList.Select(p => p.ProductName);

            //query syntax
            productNames = from p in ProductList
                           select p.ProductName;

            foreach (var item in productNames)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Q2
            //2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //fluent syntax
            var upperLowerWords = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });

            //query syntax
            upperLowerWords = from w in words
                              select new { Upper = w.ToUpper(), Lower = w.ToLower()};

            foreach (var item in upperLowerWords)
            {
                Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            }

            #endregion

            #region Q3
            //3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //fluent syntax
            var productDetails = ProductList.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });

            //query syntax
            productDetails = from p in productDetails
                             select new { p.ProductName, Price = p.Price, p.Category };

            foreach (var item in productDetails)
            {
                Console.WriteLine($"Product: {item.ProductName}, Price: {item.Price}, Category: {item.Category}");
            }


            #endregion

            #region Q4
            //4.Determine if the value of int in an array match their position in the array.
            int[] Numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //fluent syntax
            var numbersWithIndex = Numbers.Select((n, i) => new { Number = n, Index = i })
                                           .Where(x => x.Number == x.Index);

            //query syntax
            numbersWithIndex = from n in Numbers.Select((n, i) => new { Number = n, Index = i })
                               where n.Number == n.Index
                               select n;

            Console.WriteLine("Number: In-place?");
            for (int i = 0; i < Numbers.Length; i++)
            {
                bool inPlace = (Numbers[i] == i);
                Console.WriteLine($"{Numbers[i]}: {inPlace}");
            }
            #endregion

            #region Q5
            //5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
             int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
             int[] numbersB = { 1, 3, 5, 7, 8 };

            //fluent syntax
            var pairs = numbersA.SelectMany(a => numbersB, (a, b) => new { A = a, B = b })
                                .Where(pair => pair.A < pair.B);

            //query syntax
            pairs = from a in numbersA
                    from b in numbersB
                    where a < b
                    select new { A = a, B = b };

            Console.WriteLine("Pairs where a < b:");
            foreach (var pair in pairs)
            {
                Console.WriteLine($"{pair.A} is less than {pair.B}");
            }

            #endregion

            #region Q6
            //6.Select all orders where the order total is less than 500.00.

            //fluent syntax
            var ordersUnder500 = CustomerList
                .SelectMany(c => c.Orders)
                .Where(o => o.Total < 500.00m);

            //query syntax
            ordersUnder500 = from c in CustomerList
                             from o in c.Orders
                             where o.Total < 500.00m
                             select o;

            foreach (var item in ordersUnder500)
            {
                Console.WriteLine(item);
            }


            #endregion

            #region Q7
            //7.Select all orders where the order was made in 1998 or later.

            //fluent syntax
            var ordersFrom1998 = CustomerList
                .SelectMany(c => c.Orders)
                .Where(o => o.OrderDate.Year >= 1998);

            //query syntax
            ordersFrom1998 = from c in CustomerList
                             from o in c.Orders
                             where o.OrderDate.Year >= 1998
                             select o;

            foreach (var item in ordersFrom1998)
            {
                Console.WriteLine(item);
            }

            #endregion

            #endregion


        }
    }
}
