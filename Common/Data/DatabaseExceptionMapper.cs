using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;

namespace QueueFlow.Common.Data;




public static class DatabaseExceptionMapper
{
    private static readonly Dictionary<string, string> UniqueConstraints = new()
    {
        ["IX_Providers_PhoneNumber"] =
            "A provider with this phone number already exists.",
        ["IX_Users_Email"] =
            "A user with this email already exists.",
        ["IX_WorkingHours_ProviderId_DayOfWeek"] =
            "Working hours for this day already exist for this provider.",
        ["IX_ProviderHolidays_ProviderId_Date"] =
            "A holiday for this date already exists for this provider.",
        ["IX_Queues_ProviderId_ServiceId_QueueDate"] =
            "A queue for this service on this date already exists.",
        ["IX_QueueTickets_QueueId_TicketNumber"] =
            "A ticket with this number already exists in this queue.",
        ["IX_Appointments_Employee_Date_Active"] =
            "This time slot is already booked for the selected employee.",

        // Future examples:
        // ["IX_Users_Email"] = "A user with this email already exists.",
        // ["IX_Appointments_BookingNumber"] = "This booking number already exists."
    };

    public static AppException? TryMap(DbUpdateException exception)
    {
        var sqlException = FindSqlException(exception);

        if (sqlException is null)
            return null;

        if (sqlException.Number is not (2601 or 2627))
            return null;

        foreach (var constraint in UniqueConstraints)
        {
            if (sqlException.Message.Contains(
                    constraint.Key,
                    StringComparison.OrdinalIgnoreCase))
            {
                return new ConflictException(constraint.Value);
            }
        }

        return new ConflictException(
            "A record with a duplicate unique value already exists.");
    }

    private static SqlException? FindSqlException(Exception? exception)
    {
        while (exception is not null)
        {
            if (exception is SqlException sqlException)
                return sqlException;

            exception = exception.InnerException;
        }

        return null;
    }
}