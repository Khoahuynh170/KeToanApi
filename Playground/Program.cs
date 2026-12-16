using System;
using System.Collections.Generic;
using System.Linq;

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
        decimal totalAmount = expenses.Sum(e => e.Amount);
        decimal totalAmountWithVat = expenses.Sum(e => e.Amount + e.CalculateVat());
        Console.WriteLine($"Tổng chi: {totalAmount:N0} đ");
        Console.WriteLine($"Tổng chi đã gồm VAT: {totalAmountWithVat:N0} đ");
        var biggest = expenses.MaxBy(e => e.Amount);
        Console.WriteLine($"Khoản lớn nhất: {biggest?.Description}");
        var largeCount = expenses.Count(e => e.GetLevel() == "Lớn");
        Console.WriteLine($"Số Khoản chi lớn: {largeCount}");
        var groups = expenses.GroupBy(e => e.Category);
        foreach (var group in groups)
        {
            decimal total = group.Sum(e => e.Amount);
            Console.WriteLine($"Tổng chi cho {group.Key}: {total:N0} đ");
        }

        var novemberExpenses = expenses
            .Where(e => e.Date.Month == 11 && e.Date.Year == 2026)
            .OrderByDescending(e => e.Amount)
            .ToList();
        foreach (var item in novemberExpenses)
        {
            Console.WriteLine($"[{item.Id}] {item.Date:dd/MM/yyyy} - {item.Description} ({item.Category}): {item.Amount:N0} đ");
        }
        var budgets = new Dictionary<string, decimal>
        {
            ["Hành chính"] = 3_000_000m,
            // ["Mua hàng"]   = 20_000_000m,
            // ["Dịch vụ"]    = 2_000_000m
        };
        foreach (var group in groups)
        {
            decimal total = group.Sum(e => e.Amount);

            if (budgets.TryGetValue(group.Key, out decimal limit))
            {
                if (total > limit)
                {
                    Console.WriteLine($"{group.Key} vượt ngân sách {total - limit:N0} đ");
                }
            }
            else
            {
                Console.WriteLine($"{group.Key} chưa có ngân sách");
            }
        }
    }
}