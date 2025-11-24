using System;
using System.Data;
using System.Data.SqlClient;

public static class RegistrationRepository
{
    public static int Register(int eventId, int userId)
    {
        string sql = "INSERT INTO Registrations (EventId,UserId) VALUES(@e,@u)";
        return DbHelper.ExecuteNonQuery(sql, new SqlParameter("@e", eventId), new SqlParameter("@u", userId));
    }

    public static int GetCountForEvent(int eventId)
    {
        string sql = "SELECT COUNT(*) FROM Registrations WHERE EventId=@e";
        var obj = DbHelper.ExecuteScalar(sql, new SqlParameter("@e", eventId));
        return Convert.ToInt32(obj);
    }
}
