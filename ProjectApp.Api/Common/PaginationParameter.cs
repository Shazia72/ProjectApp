using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Api.Common;

public class PaginationParameters
{
    private const int MaxPageSize = 50;

    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be at least 1.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 50.")]
    public int PageSize { get; set; } = 10;

}
