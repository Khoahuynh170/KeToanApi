using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime;

namespace Playground;

class Program
{
    static void Main(string[] args)
    {
        var expenses = new List<Expense>
        {
            new Expense { Id = 1, Description = "Tiền điện", Amount = 3_350_000m,   Date = new DateTime(2026, 10, 28), Category = "Hành chính" },
            new Expense { Id = 2, Description = "Nhập hàng", Amount = 2_000_000m, Date = new DateTime(2026, 11, 2),  Category = "Mua hàng" },
            new Expense { Id = 3, Description = "Nhập hàng", Amount = 6_000_000m, Date = new DateTime(2026, 11, 3),  Category = "Mua hàng" },
            new Expense { Id = 4, Description = "Vận chuyển", Amount = 600_000m, Date = new DateTime(2026, 11, 6),  Category = "Dịch vụ" },
            new Expense { Id = 5, Description = "Nhập hàng", Amount = 9_000_000m, Date = new DateTime(2026, 11, 7),  Category = "Mua hàng" },
            new Expense { Id = 6, Description = "Vận chuyển", Amount = 700_000m, Date = new DateTime(2026, 11, 9),  Category = "Dịch vụ" },
            new Expense { Id = 7, Description = "Nhập hàng", Amount = 10_000_000m, Date = new DateTime(2026, 11, 20),  Category = "Mua hàng" },
            new Expense { Id = 8, Description = "Tiền điện", Amount = 1_000_000m, Date = new DateTime(2026, 11, 21),  Category = "Hành chính" }
        };
        foreach (var item in expenses)
        {
            string level = item.GetLevel();
            Console.WriteLine($"[{item.Id}] {item.Date:dd/MM/yyyy} - {item.Description} ({item.Category}): {item.Amount:N0} đ - {level}");
        }
    }



    static decimal CalculateVat(decimal price, decimal rate = 0.1m)
    {
        price = price + price * rate;
        return price;
    }

    // ==================================
}