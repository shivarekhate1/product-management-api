using System;
using System.Collections.Generic;

namespace Application.DTOs.Common
{
    public class PagedResponse<T>
    {
        public IReadOnlyList<T> Data { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public int TotalRecords { get; }
        public int TotalPages { get; }

        public PagedResponse(IReadOnlyList<T> data, int pageNumber, int pageSize, int totalRecords)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        }
    }
}
