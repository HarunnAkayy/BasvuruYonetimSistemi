using BasvuruYonetimSistemi.Domain.Enums;

namespace BasvuruYonetimSistemi.Application.Common;

public class PaginationQuery
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value < 1 ? 10 : value;
    }
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
    public ApplicationStatus? Status { get; set; }
    public SupportType? SupportType { get; set; }
}
