using System;
using System.Configuration;

namespace Otomasyon.Fonksiyonlar
{
    public static class ConnectionHelper
    {
        public static string GetConnectionString()
        {
            var settings = Properties.Settings.Default;

            if (!string.IsNullOrWhiteSpace(settings.CustomConnectionString))
                return settings.CustomConnectionString.Trim();

            string server = TrimSetting(settings.cs_Server);
            string database = TrimSetting(settings.cs_Database);
            string userId = TrimSetting(settings.cs_UserID);
            string password = TrimSetting(settings.cs_Password);

            if (!string.IsNullOrEmpty(server) && !string.IsNullOrEmpty(database))
                return BuildConnectionString(server, database, userId, password);

            return settings.DbStokConnectionString;
        }

        public static void SaveConnectionSettings(string server, string database, string userId, string password)
        {
            var settings = Properties.Settings.Default;

            settings.cs_Server = server + ";";
            settings.cs_Database = database + ";";
            settings.cs_UserID = userId + ";";
            settings.cs_Password = password + ";";
            settings.Database = database;

            string connectionString = BuildConnectionString(server, database, userId, password);
            settings.CustomConnectionString = connectionString;
            settings.Save();

            UpdateRuntimeConnectionString(connectionString);
        }

        public static string BuildDisplayConnectionString()
        {
            return GetConnectionString();
        }

        private static string BuildConnectionString(string server, string database, string userId, string password)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return string.Format(
                    "Data Source={0};Initial Catalog={1};Integrated Security=True",
                    server,
                    database);
            }

            return string.Format(
                "Data Source={0};Initial Catalog={1};User Id={2};Password={3}",
                server,
                database,
                userId,
                password);
        }

        private static string TrimSetting(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return value.Trim().TrimEnd(';');
        }

        private static void UpdateRuntimeConnectionString(string connectionString)
        {
            try
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
                var section = config.ConnectionStrings;
                if (section.ConnectionStrings["Otomasyon.Properties.Settings.DbStokConnectionString"] != null)
                {
                    section.ConnectionStrings["Otomasyon.Properties.Settings.DbStokConnectionString"].ConnectionString = connectionString;
                    config.Save(ConfigurationSaveMode.Modified);
                    ConfigurationManager.RefreshSection("connectionStrings");
                }
            }
            catch
            {
                // Kullanici config dosyasi olusmadiysa CustomConnectionString yeterlidir.
            }
        }
    }
}
