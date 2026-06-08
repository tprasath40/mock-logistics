using System;
using System.Xml.Schema;

namespace DotnetLogistics.Playground
{
    public static class SnippetPlay
    {
        public class ProductDto
        {
            public string Title { get; set; } = "";
            public decimal MRP { get; set; }
        }

        public static void Run()
        {
            // ✅ Put all quick tests here. They print before Kestrel starts.

            // Q1: Reverse a string
            string input = "Hello, World!";
            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            Console.WriteLine("Reversed string: " + new string(charArray));


            // Q2: Reverse words in a sentence

            string sentance = "I love chatgpt";
            string[] sentanceArray = sentance.Split(' ');
            Array.Reverse(sentanceArray);
            string reversedSentance = string.Join(" ", sentanceArray);
            Console.WriteLine("Reversed sentence: " + reversedSentance);



            // Add more snippet calls below as you practice…
            // Q3: Find duplicate characters in a string
            string input1 = "programmming";
            var duplicates = input1.GroupBy(p => p)
                .Where(g => g.Count() > 1)
                .Select(g => "Duplicate character: " + g.Key + " Count: " + g.Count());

            foreach (var d in duplicates)
                Console.WriteLine(d);

            // Q4: Check if a string is a palindrome
            string input2 = "madam";
            char[] arr = input.ToCharArray();
            Array.Reverse(arr);
            string reversed = new string(arr);

            if (input.Equals(reversed, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"{input} is a palindrome");
            else
                Console.WriteLine($"{input} is not a palindrome");

            // Q5: Check if two strings are anagrams
            string str1 = "listen";
            string str2 = "silent";

            bool isAnagram = string.Concat(str1.OrderBy(c => c))
                              == string.Concat(str2.OrderBy(c => c));

            Console.WriteLine(isAnagram
                ? $"{str1} and {str2} are anagrams"
                : $"{str1} and {str2} are not anagrams");

            // Q6: Count character frequencies in a string
            string input3 = "success";
            var frequencies = input.GroupBy(c => c)
                                   .Select(g => new { Char = g.Key, Count = g.Count() });

            foreach (var f in frequencies)
                Console.WriteLine($"{f.Char} → {f.Count}");


            // Q7: Find the first non-repeated character in a string
            string input4 = "swiss";
            char firstUnique = input.GroupBy(c => c)
                                    .Where(g => g.Count() == 1)
                                    .Select(g => g.Key)
                                    .FirstOrDefault();

            Console.WriteLine(firstUnique == '\0' ? "No unique char" : $"First non-repeating: {firstUnique}");


            // Q8: FizzBuzz
            for (int i = 1; i <= 20; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                    Console.WriteLine("FizzBuzz");
                else if (i % 3 == 0)
                    Console.WriteLine("Fizz");
                else if (i % 5 == 0)
                    Console.WriteLine("Buzz");
                else
                    Console.WriteLine(i);
            }

            // Q9: Factorial of a number
            int n = 5;
            int fact = 1;

            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }

            Console.WriteLine($"Factorial of {n} = {fact}");


            var products = new List<Product> {
    new Product { Id = 1, Name = "Mouse",     Price = 799,  Category = "Peripherals" },
    new Product { Id = 2, Name = "Keyboard",  Price = 1499, Category = "Peripherals" },
    new Product { Id = 3, Name = "SSD",       Price = 4999, Category = "Storage" },
    new Product { Id = 4, Name = "HDD",       Price = 2999, Category = "Storage" },
    new Product { Id = 5, Name = "Monitor",   Price = 8999, Category = "Display" },
    new Product { Id = 6, Name = "SSD",       Price = 4599, Category = "Storage" }, // duplicate name
};

            // Price low → high
            var byPriceAsc = products.OrderBy(p => p.Price);

            // Price high → low
            var byPriceDesc = products.OrderByDescending(p => p.Price);

            // Category A→Z, then Price low→high inside each category
            var byCategoryThenPrice = products
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Price);

            Console.WriteLine("Sort: Category then Price");
            foreach (var p in byCategoryThenPrice)
                Console.WriteLine($"{p.Category,-12} {p.Name,-10} ₹{p.Price}");



            //Simple Distinct() for primitives
            var names = new[] { "SSD", "Mouse", "SSD", "Keyboard" };
            var uniqueNames = names.Distinct();  // SSD, Mouse, Keyboard


            // Distinct by a key(✅ .NET 6 +: DistinctBy)
            // Keep first product per Name
            var distinctByName = products.DistinctBy(p => p.Name);
            foreach (var p in distinctByName)
                Console.WriteLine($"{p.Name} → Id:{p.Id}, Price:{p.Price}");

            // If DistinctBy not available → GroupBy fallback
            var distinctByName2 = products
                .GroupBy(p => p.Name)
                .Select(g => g.First());


            //Pagination (Skip / Take)
            int page = 2;          // 1-based page number
            int pageSize = 2;

            var ordered = products.OrderBy(p => p.Id); // always order before paginating
            var pageItems = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            Console.WriteLine($"Page {page} (size {pageSize}):");
            foreach (var p in pageItems)
                Console.WriteLine($"{p.Id}. {p.Name} - ₹{p.Price}");

            // (Optional) total pages
            int total = products.Count;
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
            Console.WriteLine($"Total: {total}, Pages: {totalPages}");



            //4) Select particular fields (projection)
            //a) Anonymous type (fast demo)
            var lightList = products
                .Select(p => new { p.Name, p.Price }); // only what I need

            foreach (var x in lightList)
                Console.WriteLine($"{x.Name} - ₹{x.Price}");

            //b) Project to DTO (best practice in APIs/EF Core)
            var dtoList = products.Select(p => new ProductDto
            {
                Title = p.Name,
                MRP = p.Price
            }).ToList();



            // Q10: Reverse an integer
            int num = 12345;
            int rev = 0;

            while (num > 0)
            {
                int pop = num % 10;         // get last digit
                rev = rev * 10 + pop;       // push digit into reversed number
                num = num / 10;             // drop last digit
            }

            Console.WriteLine(rev); // 54321


        }
    }
}
