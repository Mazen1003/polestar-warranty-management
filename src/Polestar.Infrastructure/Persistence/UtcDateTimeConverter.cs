using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Polestar.Infrastructure.Persistence;

/// <summary>Markerar tider från databasen som UTC, så att klienten kan visa dem i rätt tidszon.</summary>
public sealed class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
