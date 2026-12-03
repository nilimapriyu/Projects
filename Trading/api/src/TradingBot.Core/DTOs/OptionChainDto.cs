namespace TradingBot.Core.DTOs;

public class OptionChainDto
{
    public string UnderlyingSymbol { get; set; } = "NIFTY";
    public decimal UnderlyingSpotPrice { get; set; }
    public decimal AtmStrike { get; set; }
    public int LotSize { get; set; } = 25;
    public string ExpiryDate { get; set; } = string.Empty;
    public List<string> AvailableExpiries { get; set; } = new();
    public double PcrRatio { get; set; } = 1.05;
    public decimal MaxPainStrike { get; set; }
    public double IndiaVix { get; set; } = 13.4;
    public List<OptionStrikeRowDto> Strikes { get; set; } = new();
}

public class OptionStrikeRowDto
{
    public decimal StrikePrice { get; set; }
    public bool IsAtm { get; set; }
    public OptionContractDto Call { get; set; } = new();
    public OptionContractDto Put { get; set; } = new();
}

public class OptionContractDto
{
    public string ContractSymbol { get; set; } = string.Empty;
    public string OptionType { get; set; } = "CE"; // "CE" or "PE"
    public decimal StrikePrice { get; set; }
    public decimal Ltp { get; set; }
    public decimal ChangePercent { get; set; }
    public double Iv { get; set; } // Implied Volatility
    public long OpenInterest { get; set; }
    public long ChangeInOpenInterest { get; set; }
    public long Volume { get; set; }
    public double Delta { get; set; }
    public double Theta { get; set; }
    public double Gamma { get; set; }
    public double Vega { get; set; }
    public bool IsInTheMoney { get; set; }
}
