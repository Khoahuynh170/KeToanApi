using System.Runtime.InteropServices;

namespace Playground;

public class Expense
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Category { get; set; } = string.Empty;

    public decimal CalculateVat(decimal rate = 0.1m)
    {
        return Amount * rate;
    }
    public string GetLevel()
    {
        string level = Amount switch
            {
                <1_000_000m  => "Nhỏ",
                >=1_000_000m and <=5_000_000m  => "Vừa",
                _    => "Lớn"
            };
        return level;
    }
}