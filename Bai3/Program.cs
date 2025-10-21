using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Bai3
{
    class Program
    {
        static bool KtrSNT(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i*i <= n; i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
        static void NhapMaTran(int[,] arr, int r, int c)
        {
            Console.WriteLine("Nhap ma tran: ");
            for (int i = 0; i < r; i++)
            {
                string[] row = Console.ReadLine().Split(' ');
                for (int j = 0; j < c; j++)
                {
                    arr[i, j] = Convert.ToInt32(row[j]);
                }
            }
        }
        static void XuatMaTran(int[,] arr, int r, int c)
        {
            Console.WriteLine("Ma tran:");
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static void TimKiemPhanTu(int[,] arr, int r, int c)
        {
            Console.Write("Nhap phan tu can tim kiem: ");
            int k = Convert.ToInt32(Console.ReadLine());
            bool check = false;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (arr[i, j] == k)
                    {
                        Console.WriteLine("Phan tu " + k + " nam o hang " + i.ToString() + " cot " + j.ToString());
                        check = true;
                    }
                }
            }
            if (!check) Console.WriteLine("Khong tim thay");
        }

        static void XuatSNT(int[,] arr, int r, int c)
        {
            Console.Write("Cac so ngyen to: ");
            bool check = false;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (KtrSNT(arr[i, j]))
                    {
                        Console.Write(arr[i, j].ToString() + " ");
                        check = true;
                    }
                }
            }
            if (!check) Console.Write("Khong tim thay");
            Console.WriteLine();
        }

        static void DongNhieuSNT(int[,] arr, int r, int c)
        {
            int maxCount = 0;
            int[] count = new int[r];
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (KtrSNT(arr[i, j])) count[i]++;
                }
                maxCount = Math.Max(maxCount, count[i]);
            }
            Console.Write("Dong co nhieu so nguyen to nhat: ");
            for (int i = 0; i < r; i++)
            {
                if (maxCount == count[i])
                {
                    Console.Write(i.ToString() + " ");
                }
            }
            Console.WriteLine();
        }
        static void Menu(int[,] arr, int r, int c)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Xuat ma tran");
            Console.WriteLine("2. Tim kiem 1 phan tu trong ma tran");
            Console.WriteLine("3. Xuat cac phan tu la so nguyen to");
            Console.WriteLine("4. Cho biet dong co nhieu so nguyen to nhat");
            Console.WriteLine("0. Thoat");
            int choice = -1;
            while (choice != 0)
            {
                Console.Write("Chon chuc nang: ");
                choice = Convert.ToInt32(Console.ReadLine());
                if (choice < 0 || choice > 4)
                {
                    Console.WriteLine("Chuc nang khong hop le. Vui long chon lai.");
                    continue;
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            XuatMaTran(arr, r, c);
                            break;
                        case 2:
                            TimKiemPhanTu(arr, r, c);
                            break;
                        case 3:
                            XuatSNT(arr, r, c);
                            break;
                        case 4:
                            DongNhieuSNT(arr, r, c);
                            break;
                        case 0:
                            Console.WriteLine("Thoat chuong trinh.");
                            return;
                    }

                }
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Nhap so hang: ");
            int r = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int c = Convert.ToInt32(Console.ReadLine());
            int[,] arr = new int[r, c];
            NhapMaTran(arr, r, c);
            Menu(arr, r, c);
        }
    }
}

