using System;
using System.ComponentModel.Design;
using System.Xml;

namespace Bai4
{
    class cPhanSo
    {
        private int tuSo;
        private int mauSo;
        public cPhanSo(int tu = 0, int mau = 1)
        {
            tuSo = tu;
            mauSo = mau;
            RutGon();
        }

        public int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;
        }
        public void RutGon()
        {
            int a = Math.Abs(tuSo);
            int b = Math.Abs(mauSo);
            int k = UCLN(a, b);
            if (tuSo * mauSo < 0)
            {
                tuSo = -a / k;
                mauSo = b / k;
            }
            else
            {
                tuSo = a / k;
                mauSo = b / k;
            }
        }
        public void Nhap()
        {
            Console.Write("Nhap tu so: ");
            tuSo = int.Parse(Console.ReadLine());
            Console.Write("Nhap mau so: ");
            mauSo = int.Parse(Console.ReadLine());
            RutGon();
        }
        public void Xuat()
        {
            if (tuSo == 0)
                Console.Write("0");
            else if (mauSo == 1)
                Console.Write(tuSo);
            else
                Console.Write($"{tuSo}/{mauSo}");
        }
        public static cPhanSo operator +(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = new cPhanSo(a.tuSo * b.mauSo + b.tuSo * a.mauSo, a.mauSo * b.mauSo);
            temp.RutGon();
            return temp;
        }
        public static cPhanSo operator -(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = new cPhanSo(a.tuSo * b.mauSo - b.tuSo * a.mauSo, a.mauSo * b.mauSo);
            temp.RutGon();
            return temp;
        }
        public static cPhanSo operator *(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = new cPhanSo(a.tuSo * b.tuSo, a.mauSo * b.mauSo);
            temp.RutGon();
            return temp;
        }
        public static cPhanSo operator /(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = new cPhanSo(a.tuSo * b.mauSo, a.mauSo * b.tuSo);
            temp.RutGon();
            return temp;
        }
        public static bool operator >(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = a - b;
            if (temp.tuSo > 0) return true;
            else return false;
        }

        public static bool operator <(cPhanSo a, cPhanSo b)
        {
            cPhanSo temp = a - b;
            if (temp.tuSo < 0) return true;
            else return false;
        }
    }
    class Program
    {
        static void TongHieuTichThuong()
        {
            cPhanSo a, b;
            a = new cPhanSo();
            b = new cPhanSo();
            Console.WriteLine("Nhap phan so a");
            a.Nhap();
            Console.WriteLine("Nhap phan so b");
            b.Nhap();
            cPhanSo c = a + b;
            Console.Write("Tong 2 phan so: ");
            c.Xuat();
            Console.WriteLine();
            c = a - b;
            Console.Write("Hieu 2 phan so: ");
            c.Xuat();
            Console.WriteLine();
            c = a * b;
            Console.Write("Tich 2 phan so: ");
            c.Xuat();
            Console.WriteLine();
            c = a / b;
            Console.Write("Thuong 2 phan so: ");
            c.Xuat();
            Console.WriteLine();
        }

        static void SapXepPhanSo()
        {
            Console.WriteLine("Nhap so luong phan so: ");
            int n = Convert.ToInt32(Console.ReadLine());
            cPhanSo[] arr = new cPhanSo[n];
            for (int i = 0; i < n; i++)
            {
                arr[i] = new cPhanSo();
                Console.WriteLine($"Nhap phan so thu {i + 1}");
                arr[i].Nhap();
            }
            cPhanSo MAX = arr[0];
            for (int i = 1; i < n; i++)
            {
                if (arr[i] > MAX)
                {
                    MAX = arr[i];
                } 
            }
            Console.Write("Phan so lon nhat cua day la: ");
            MAX.Xuat();
            Console.WriteLine();

            for (int i=0; i < n-1; i++)
            {
                for (int j=1; j < n; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        cPhanSo temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
            
            Console.WriteLine("Day so sau khi sap xep: ") ;
            for (int i = 0; i < n; i++)
            {
                arr[i].Xuat();
                Console.Write("\t");
            }
            Console.WriteLine();
        }

        static void Menu()
        {
            int t = -1;
            while (t != 0)
            {
                Console.WriteLine("----MENU----");
                Console.WriteLine("1. Tinh tong hieu tich thuong 2 phan so");
                Console.WriteLine("2. Tim phan so lon nhat trong day va sap xep tang dan");
                Console.WriteLine("0. Thoat");
                Console.Write("Nhap lua chon: ");
                t = Convert.ToInt32(Console.ReadLine());
                while (t < 0 || t > 2){
                    Console.Write("Nhap sai. Vui long nhap lai: ");
                    t = Convert.ToInt32(Console.ReadLine());
                }   
                switch (t)
                {
                    case 1: TongHieuTichThuong(); break;
                    case 2: SapXepPhanSo(); break;
                }
            }
        }

        static void Main(string[] args)
        {
            Menu();
        }
    }
}
