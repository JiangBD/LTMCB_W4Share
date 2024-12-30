using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using static System.Data.Entity.Infrastructure.Design.Executor;
namespace W4Share
{
    internal class DatabaseAccessor
    {
        private static string connectionString = @$"Data Source=w4share.db;Version=3;";
        public static DatabaseAccessor Accessor { get; private set; }        
        private SQLiteConnection sqliteConn;
        private DatabaseAccessor() { }

        public static void CreateDatabaseAccessor()
        {
            if (Accessor == null)
            {
                Accessor = new DatabaseAccessor();
                Accessor.sqliteConn = new SQLiteConnection(connectionString);
                try { Accessor.sqliteConn.Open(); } catch (Exception e) { MessageBox.Show("Lỗi SQLite"); return; }                
            }
        }
        public static void CloseDatabaseAccessor()
        { if (Accessor != null) { Accessor.sqliteConn.Close(); Accessor = null; } }

        public static int GetRowCount(string tableName)
        {
            // Validate the table name to avoid SQL injection
            if (string.IsNullOrEmpty(tableName) || tableName.Contains(" "))
            {
                throw new ArgumentException("Invalid table name.");
            }

            // Define the query to count rows in the specified table
            string query = $"SELECT COUNT(*) FROM {tableName}";
            
                
                using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                {   
                    // Execute the query and get the result
                    return Convert.ToInt32(command.ExecuteScalar());
                }            
        }
        public static void InsertThisDevice(W4ShareMemberInfo thisDeviceInfo) 
        {
            Task.Run(() =>
            {
                string query =
                "INSERT INTO thisdevice (MEMBERID, FULLNAME, DETAILS) VALUES (@MemberId, @FullName, @Details)";
                using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                {

                    command.Parameters.AddWithValue("@MemberId", thisDeviceInfo.MemberID);
                    command.Parameters.AddWithValue("@FullName", thisDeviceInfo.FullName);
                    command.Parameters.AddWithValue("@Details", thisDeviceInfo.Details);

                    command.ExecuteNonQuery();
                }
            });
        }
        public static void DeleteThisDevice()
        {
            if (GetRowCount("thisdevice") > 0)
            {
                
                        Task.Run(() =>
                        {
                        string query = "DELETE FROM thisdevice";
                            
                        // Create the command with parameterized query
                         using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                            {                                    
                              int rowsAffected = command.ExecuteNonQuery();
                            }                            
                        });
            }
        }
        public static void InsertPartner(W4ShareMemberInfo partnerInfo)
        {
            Task.Run(() =>
            {
                string query =
                "INSERT INTO partner (MEMBERID, FULLNAME, DETAILS) VALUES (@MemberId, @FullName, @Details)";
                using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                {

                    command.Parameters.AddWithValue("@MemberId", partnerInfo.MemberID);
                    command.Parameters.AddWithValue("@FullName", partnerInfo.FullName);
                    command.Parameters.AddWithValue("@Details", partnerInfo.Details);
                    
                    command.ExecuteNonQuery();
                }
            });

        }
        public static void InsertPartners(List<W4ShareMemberInfo> partnerInfos)
        {
            Task.Run(() =>
            {   foreach (var partnerInfo in partnerInfos)
                {
                    string query =
                    "INSERT INTO partner (MEMBERID, FULLNAME, DETAILS) VALUES (@MemberId, @FullName, @Details)";
                    using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                    {

                        command.Parameters.AddWithValue("@MemberId", partnerInfo.MemberID);
                        command.Parameters.AddWithValue("@FullName", partnerInfo.FullName);
                        command.Parameters.AddWithValue("@Details", partnerInfo.Details);

                        command.ExecuteNonQuery();
                    }
                }
            });

        }
        public static void InsertHistory(History h)
        {
            Task.Run(() =>
            {
                string query =
                "INSERT INTO history (PARTNERID, TIME, DETAILS, SEND, DIRECTORY) VALUES (@PartnerId, @Time, @Details, @Send, @Directory)";
                using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                {
                    command.Parameters.AddWithValue("@PartnerId", h.PartnerId);
                    command.Parameters.AddWithValue("@Time", h.Time);
                    command.Parameters.AddWithValue("@Details", h.Details);
                    command.Parameters.AddWithValue("@Send", h.Send);
                    command.Parameters.AddWithValue("@Directory", h.Directory);
                    command.ExecuteNonQuery();
                }
            });
        }
        public static void InsertHistories(List<History> histories)
        {
            Task.Run(() =>
            {   foreach (History h in histories)
                {
                    string query =
                    "INSERT INTO history (PARTNERID, TIME, DETAILS, SEND, DIRECTORY) VALUES (@PartnerId, @Time, @Details, @Send, @Directory)";
                    using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                    {
                        command.Parameters.AddWithValue("@PartnerId", h.PartnerId);
                        command.Parameters.AddWithValue("@Time", h.Time);
                        command.Parameters.AddWithValue("@Details", h.Details);
                        command.Parameters.AddWithValue("@Send", h.Send);
                        command.Parameters.AddWithValue("@Directory", h.Directory);
                        command.ExecuteNonQuery();
                    }
                }
            });
        }
/*        public void UpdateThisDevice(string columnName, string newValue)
        {            Task.Run(() =>
            {                
                    string query = $"UPDATE student SET {columnName} = @name WHERE  = @";

                using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
                    {
                        command.Parameters.AddWithValue("@")
                        command.ExecuteNonQuery();
                    }                
            });
        }*/
        public static W4ShareMemberInfo LoadThisDevice()
        {       
            W4ShareMemberInfo thisDevice = new W4ShareMemberInfo();
            thisDevice.FullName = null ; thisDevice.MemberID = null;
            thisDevice.Details = null;
            string query = "SELECT MEMBERID, FULLNAME, DETAILS FROM thisdevice";
            using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
               {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            thisDevice.MemberID = reader.GetString(0);
                            thisDevice.FullName= reader.GetString(1);
                            thisDevice.Details = reader.GetString(2);
                        }
                    }
                }
            
                return thisDevice ;
        }
        public static List<W4ShareMemberInfo> LoadAllPartners()
        {   
            List<W4ShareMemberInfo> partners = new List<W4ShareMemberInfo>();
            string query = "SELECT MEMBERID, FULLNAME, DETAILS FROM partner";
            using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
            {
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        W4ShareMemberInfo partner = new W4ShareMemberInfo();
                        partner.MemberID = reader.GetString(0);
                        partner.FullName = reader.GetString(1);
                        partner.Details = reader.GetString(2);
                        partners.Add(partner);
                    }
                }
            }
            return partners ;
        }
        public static List<History> LoadHistories()
        {
            List<History> histories = new List<History>();
            string query = "SELECT * FROM history";
            using (SQLiteCommand command = new SQLiteCommand(query, Accessor.sqliteConn))
            {
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        History historyItem = new History();
                        historyItem.PartnerId = reader.GetString(1);
                        historyItem.Time = reader.GetString(2);
                        historyItem.Details = reader.GetString(3);
                        historyItem.Send = reader.GetInt32(4);
                        historyItem.Directory = reader.GetString(5);
                        histories.Add(historyItem);
                    }
                }
            }
            return histories;
        }
    }
}
