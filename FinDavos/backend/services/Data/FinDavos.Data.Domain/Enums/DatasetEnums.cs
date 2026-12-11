namespace FinDavos.Data.Domain.Enums;

public enum DatasetSourceType
{
    Csv = 1,
    Excel = 2,
    SqlView = 3
}

public enum TransformationType
{
    Pivot = 1,
    Unpivot = 2,
    Group = 3,
    Rank = 4,
    Filter = 5,
    Sort = 6,
    Aggregate = 7,
    MultiJoin = 8,
    CalculatedColumn = 9,
    DataMapping = 10
}
