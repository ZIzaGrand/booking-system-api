using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Common.Models
{
    public class PagedResponse<T>
    {
        public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();

        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}
