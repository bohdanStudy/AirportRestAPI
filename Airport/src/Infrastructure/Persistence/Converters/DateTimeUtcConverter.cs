using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Converters
{
    public class DateTimeUtcConverter : ValueConverter<DateTime, DateTime>
    {
        public DateTimeUtcConverter() : base(
            x => x.ToUniversalTime(),
            x => x.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(x, DateTimeKind.Utc)
                : x.ToUniversalTime())
        {
        }
    }
}
