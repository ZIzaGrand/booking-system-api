using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Rooms.Dtos
{
    public class GetRoomsQuery
    {
        [Required]
        public DateTime StartAtUtc { get; set; }

        [Required]
        public DateTime EndAtUtc { get; set; }
        [MaxLength(200)]
        public string? Location { get; set; }

        [Range(1, int.MaxValue)]
        public int? MinCapacity { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? MinPrice { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? MaxPrice { get; set; }

        [MaxLength(50)]
        public string? SortBy { get; set; } = "createdAt";

        [MaxLength(10)]
        public string? SortOrder { get; set; } = "desc";

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}

