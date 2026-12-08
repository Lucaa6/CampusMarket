using Microsoft.ML.Data;

namespace CampusMarket.Trainer;

public sealed class ModelOutput
{
    [ColumnName("Score")]
    public float Score { get; set; }
}

