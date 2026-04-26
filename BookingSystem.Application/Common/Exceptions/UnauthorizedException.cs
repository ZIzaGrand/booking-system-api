using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Application.Common.Exceptions
{
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}
