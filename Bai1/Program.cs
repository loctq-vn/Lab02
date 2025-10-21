using System;
using System.Security.Authentication;

namespace Bai1
{
    class Program
    {

        static void Menu(int thang, int nam)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Cho biet lich cua thang");
            Console.WriteLine("0. Thoat");
            int choice = -1;
            while (choice != 0)
            {
                Console.Write("Chon chuc nang: ");
                choice = Convert.ToInt32(Console.ReadLine());
                if (choice < 0 || choice > 1)
                {
                    Console.WriteLine("Chuc nang khong hop le. Vui long chon lai.");
                    continue;
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            Lich(thang, nam);
                            break;
                        case 0:
                            Console.WriteLine("Thoat chuong trinh.");
                            return;
                    }

                }
            }
        }

        static bool NamNhuan(int nam)
        {
            return (nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0);
        }

        static int SoNgayTrongThang(int thang, int nam)
        {
            switch (thang)
            {
                case 1: case 3: case 5: case 7: case 8: case 10: case 12:
                    return 31;
                case 4: case 6: case 9: case 11:
                    return 30;
                case 2:
                    return NamNhuan(nam) ? 29 : 28;
            }
            return 0;
        }
        
        static void Lich(int thang, int nam)
        {
            Console.WriteLine("Sun\tMon\tTue\tWed\tThu\tFri\tSat");
            int SoNgay = SoNgayTrongThang(thang, nam);
            DateTime Ngay_1 = new DateTime(nam, thang, 1);
            int startDay = (int)Ngay_1.DayOfWeek;
            int currentDay = 1;
            while (currentDay <= SoNgay)
            {
                for (int i = 0; i < 7; i++)
                {
                    if (currentDay == 1 && i < startDay)
                    {
                        Console.Write("   \t");
                    }
                    else if (currentDay <= SoNgay)
                    {
                        string s = currentDay.ToString();
                        while (s.Length < 3) s = " " + s;
                        Console.Write(s + "\t");
                        currentDay++;
                    }
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap vao thang: ");
            int thang = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap vao nam: ");
            int nam = Convert.ToInt32(Console.ReadLine());
            Menu(thang, nam);

        }
    }
}