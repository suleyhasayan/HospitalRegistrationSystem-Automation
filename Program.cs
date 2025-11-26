using System;
using System.Collections.Generic;
using System.Linq; // Listelerle çalışmak için (opsiyonel)
using HospitalRegistrationSystem.Models;
using HospitalRegistrationSystem; // Data Access sınıflarınızın bulunduğu namespace

static class Program
{
    // [STAThread] WinForms için gereklidir, konsol için kaldırabiliriz.
    static void Main(string[] args)
    {
        Console.WriteLine("--- HASTANE OTOMASYONU TEST MODU ---");

        TestDataAccess();

        Console.WriteLine("\nÇıkmak için bir tuşa basın...");
        Console.ReadKey();
    }

    static void TestDataAccess()
    {
        // Test edilecek sınıfları tanımlayalım.
        DoctorDataAccess doctorDB = new DoctorDataAccess();
        PatientDataAccess patientDB = new PatientDataAccess();

        try
        {
            // 1. DOKTOR LİSTESİ TESTİ: Bağlantının kurulduğunu doğrular.
            List<Doctor> doctors = doctorDB.GetDoctors();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] DoctorDataAccess test edildi. Toplam doktor sayısı: {doctors.Count}");
            Console.ResetColor();

            // Sadece ilk doktorun adını gösterelim
            if (doctors.Any())
            {
                Console.WriteLine($"  -> İlk doktor: {doctors.First().FullName}, Uzmanlık: {doctors.First().Specialization}");
            }

            // 2. YENİ HASTA EKLEME TESTİ (Opsiyonel, SQL'e kayıt yapar)
            // Patient testPatient = new Patient { FirstName = "Test", LastName = "User", DateOfBirth = DateTime.Today, ContactNumber = "5551234567" };
            // int patientId = patientDB.AddPatient(testPatient);
            // Console.WriteLine($"  -> Yeni Test Hasta ID: {patientId} başarıyla eklendi.");

        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[FATAL ERROR] Veritabanı bağlantısı veya veri erişimi başarısız oldu.");
            Console.WriteLine($"Hata Detayı: {ex.Message}");
            Console.WriteLine("Lütfen App.config dosyasındaki ConnectionString'i kontrol edin.");
            Console.ResetColor();
        }
    }
}