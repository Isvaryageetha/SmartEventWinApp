using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class DbHelper
{
    private static string ConnString => ConfigurationManager.ConnectionStrings["SmartEventDb"].ConnectionString;

    public static DataTable ExecuteSelect(string sql, params SqlParameter[] parms)
    {
        var dt = new DataTable();
        using (var conn = new SqlConnection(ConnString))
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (parms != null) cmd.Parameters.AddRange(parms);
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = new SqlConnection(ConnString))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }


    public static object ExecuteScalar(string sql, params SqlParameter[] parms)
    {
        using (var conn = new SqlConnection(ConnString))
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (parms != null) cmd.Parameters.AddRange(parms);
            conn.Open();
            return cmd.ExecuteScalar();
        }
    }
}
