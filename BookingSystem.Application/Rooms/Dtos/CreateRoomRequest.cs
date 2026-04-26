using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookingSystem.Application.Rooms.Dtos
{
    public class CreateRoomRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = null!;

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = null!;

        [Range(typeof(decimal), "0,01", "99999999")]
        public decimal PricePerHour { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
