using System;
using System.Data;
using System.Data.SqlClient;

public static class UserRepository
{
    public static User GetByEmail(string email)
    {
        string sql = "SELECT * FROM Users WHERE Email=@email";
        var dt = DbHelper.ExecuteSelect(sql, new SqlParameter("@email", email));
        if (dt.Rows.Count == 0) return null;
        var r = dt.Rows[0];
        return new User
        {
            UserId = (int)r["UserId"],
            Username = r["Username"].ToString(),
            Email = r["Email"].ToString(),
            PasswordHash = r["PasswordHash"].ToString(),
            UserType = r["UserType"] == DBNull.Value ? (byte)1 : Convert.ToByte(r["UserType"]),
        };
    }

    public static int Create(User u)
    {
        string sql = "INSERT INTO Users (Username,Email,PasswordHash,UserType,Department,Semester,Position) " +
                     "VALUES(@username,@email,@ph,@type,@dept,@sem,@pos)";
        var parms = new SqlParameter[] {
            new SqlParameter("@username", u.Username),
            new SqlParameter("@email", u.Email),
            new SqlParameter("@ph", u.PasswordHash),
            new SqlParameter("@type", u.UserType),
      
        };
        return DbHelper.ExecuteNonQuery(sql, parms);
    }
}
