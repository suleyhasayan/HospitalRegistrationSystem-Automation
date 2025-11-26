using System;
using System.Configuration;
using System.Data.SqlClient;

public static class DbHelper
{
    // Bu özellik, Data Access sınıflarımızın (PatientDataAccess, vb.) veritabanına bağlanmak için kullandığı dizedir.
    public static string ConnectionString
    {
        get
        {
            // App.config dosyasındaki "HospitalDBConnection" adlı ayarı okuyoruz.
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["HospitalDBConnection"];

            // Eğer ayar bulunamazsa veya boşsa hata fırlatılır
            if (settings == null || string.IsNullOrEmpty(settings.ConnectionString))
            {
                throw new InvalidOperationException("Configuration Error: Connection string 'HospitalDBConnection' is missing or empty in App.config. Please check your App.config file.");
            }

            return settings.ConnectionString;
        }
    }
}