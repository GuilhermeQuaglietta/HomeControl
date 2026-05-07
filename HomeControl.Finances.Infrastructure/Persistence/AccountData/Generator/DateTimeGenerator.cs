using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using System;
using System.Diagnostics.CodeAnalysis;

namespace HomeControl.Finances.Infrastructure.AccountData.Generator
{
    public class DateTimeGenerator : ValueGenerator
    {
        public override bool GeneratesTemporaryValues => false;
        protected override object NextValue([NotNull] EntityEntry entry)
        {
            return DateTime.Now;
        }
    }
}
