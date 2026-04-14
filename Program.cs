using System;
using System.Collections.Generic;
using System.Linq;

namespace G_NET_26_Linq_01
{
    
    
    internal class Program
    {
     
        static List<Product> ProductList = new List<Product>()
        {
            new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
            new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
            new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
            new Product { ProductName = "Chef Anton", Category = "Condiments", UnitPrice = 22, UnitsInStock = 0 },
            new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
            new Product { ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 }
        };

        static void Main(string[] args)
        {

            #region Q1

            var result = ProductList.Where(p => p.Category == "Seafood");

            foreach (var item in result)
            {
                Console.WriteLine(item.ProductName);
            }

            #endregion


            #region Q2

            var names = ProductList.Select(p => p.ProductName);

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }

            #endregion


            #region Q3

            var sorted = ProductList.OrderBy(p => p.UnitPrice);

            foreach (var p in sorted)
            {
                Console.WriteLine(p.ProductName + " - " + p.UnitPrice);
            }

            #endregion


            #region Q4

            var items = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in items)
            {
                Console.WriteLine(p.ProductName);
            }

            #endregion


            #region Q5

            var res = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in res)
            {
                Console.WriteLine(p.ProductName);
            }

            #endregion


            #region Q6

            var data = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in data)
            {
                Console.WriteLine(item.Name + " - " + item.Price + " - " + item.StockStatus);
            }

            #endregion


            #region Q7

            var list = ProductList.Select((p, index) => new
            {
                Num = index + 1,
                Name = p.ProductName
            });

            foreach (var item in list)
            {
                Console.WriteLine(item.Num + ". " + item.Name);
            }

            #endregion


            #region Q8

            var result8 = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in result8)
            {
                Console.WriteLine(p.Category + " - " + p.ProductName + " - " + p.UnitPrice);
            }

            #endregion


            #region Q9

            var drinks = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var d in drinks)
            {
                Console.WriteLine(d.ProductName + " - " + d.UnitsInStock);
            }

            #endregion


            #region Q10

            List<Order> OrderList = new List<Order>()
            {
                new Order { OrderID = 1, CustomerID = "ALFKI", OrderDate = new DateTime(1996, 7, 4) },
                new Order { OrderID = 2, CustomerID = "ANATR", OrderDate = new DateTime(1998, 1, 15) },
                new Order { OrderID = 3, CustomerID = "ANTON", OrderDate = new DateTime(1997, 5, 20) }
            };

            var orders =
                from o in OrderList
                where o.OrderDate.Year >= 1997
                select new
                {
                    o.CustomerID,
                    o.OrderDate
                };

            foreach (var o in orders)
            {
                Console.WriteLine(o.CustomerID + " - " + o.OrderDate);
            }

            #endregion


            #region Q11

            var result11 = ProductList.Select((p, i) => (i + 1) + ". " + p.ProductName);

            foreach (var item in result11)
            {
                Console.WriteLine(item);
            }

            #endregion


            #region Q12

            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var w in sortedWords)
            {
                Console.WriteLine(w);
            }

            #endregion


            #region Q13

            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var res13 = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var d in res13)
            {
                Console.WriteLine(d);
            }

            #endregion

        }
    }
}