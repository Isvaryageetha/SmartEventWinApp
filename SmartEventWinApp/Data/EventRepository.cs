using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public static class EventRepository
{
    public static List<EventModel> GetAll()
    {
        string sql = "SELECT * FROM Events ORDER BY EventDate";
        var dt = DbHelper.ExecuteSelect(sql);
        var list = new List<EventModel>();
        foreach (DataRow r in dt.Rows)
        {
            list.Add(new EventModel
            {
                EventId = (int)r["EventId"],
                Title = r["Title"].ToString(),
                Description = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
                EventDate = (DateTime)r["EventDate"],
                VenueName = r["VenueName"].ToString(),
                VenueCapacity = (int)r["VenueCapacity"],
                Status = (byte)r["Status"],
                Budget = (decimal)r["Budget"],
                MaxParticipants = (int)r["MaxParticipants"],
                OrganizerId = r["OrganizerId"] == DBNull.Value ? (int?)null : (int)r["OrganizerId"]
            });
        }
        return list;
    }

    public static EventModel GetById(int id)
    {
        string sql = "SELECT * FROM Events WHERE EventId=@id";
        var dt = DbHelper.ExecuteSelect(sql, new SqlParameter("@id", id));
        if (dt.Rows.Count == 0) return null;
        var r = dt.Rows[0];
        return new EventModel
        {
            EventId = (int)r["EventId"],
            Title = r["Title"].ToString(),
            Description = r["Description"] == DBNull.Value ? "" : r["Description"].ToString(),
            EventDate = (DateTime)r["EventDate"],
            VenueName = r["VenueName"].ToString(),
            VenueCapacity = (int)r["VenueCapacity"],
            Status = (byte)r["Status"],
            Budget = (decimal)r["Budget"],
            MaxParticipants = (int)r["MaxParticipants"],
            OrganizerId = r["OrganizerId"] == DBNull.Value ? (int?)null : (int)r["OrganizerId"]
        };
    }

    public static int Create(EventModel e)
    {
        string sql = @"INSERT INTO Events (Title,Description,EventDate,VenueName,VenueCapacity,Status,Budget,MaxParticipants,OrganizerId)
                       VALUES(@Title,@Desc,@Date,@Venue,@VCap,@Status,@Budget,@MaxP,@OrgId)";
        var parms = new SqlParameter[] {
            new SqlParameter("@Title", e.Title),
            new SqlParameter("@Desc", (object)e.Description ?? DBNull.Value),
            new SqlParameter("@Date", e.EventDate),
            new SqlParameter("@Venue", e.VenueName),
            new SqlParameter("@VCap", e.VenueCapacity),
            new SqlParameter("@Status", e.Status),
            new SqlParameter("@Budget", e.Budget),
            new SqlParameter("@MaxP", e.MaxParticipants),
            new SqlParameter("@OrgId", (object)e.OrganizerId ?? DBNull.Value)
        };
        return DbHelper.ExecuteNonQuery(sql, parms);
    }

    public static int Update(EventModel e)
    {
        string sql = @"UPDATE Events SET Title=@Title, Description=@Desc, EventDate=@Date, VenueName=@Venue,
                       VenueCapacity=@VCap, Status=@Status, Budget=@Budget, MaxParticipants=@MaxP WHERE EventId=@Id";
        var parms = new SqlParameter[] {
            new SqlParameter("@Title", e.Title),
            new SqlParameter("@Desc", (object)e.Description ?? DBNull.Value),
            new SqlParameter("@Date", e.EventDate),
            new SqlParameter("@Venue", e.VenueName),
            new SqlParameter("@VCap", e.VenueCapacity),
            new SqlParameter("@Status", e.Status),
            new SqlParameter("@Budget", e.Budget),
            new SqlParameter("@MaxP", e.MaxParticipants),
            new SqlParameter("@Id", e.EventId)
        };
        return DbHelper.ExecuteNonQuery(sql, parms);
    }

    public static int Delete(int id)
    {
        string sql = "DELETE FROM Events WHERE EventId=@id";
        return DbHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));
    }
}
