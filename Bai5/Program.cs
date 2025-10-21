using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Bai5
{
    class KhuDat
    {
        protected string diaDiem;
        protected long giaBan;
        protected double dienTich;
        public KhuDat(string diaDiem = "", long giaBan = 0, double dienTich = 0)
        {
            this.diaDiem = diaDiem;
            this.giaBan = giaBan;
            this.dienTich = dienTich;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap dia diem: ");
            diaDiem = Console.ReadLine();
            Console.Write("Nhap gia ban: ");
            giaBan = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap dien tich: ");
            dienTich = Convert.ToDouble(Console.ReadLine());
        }
        public virtual void Xuat()
        {
            Console.Write($"Dia diem: {diaDiem}, Gia ban: {giaBan}, Dien tich: {dienTich}, " );
        }
        public long GetGiaBan()
        {
            return giaBan;
        }
        public double GetDienTich()
        {
            return dienTich;
        }
        public string GetDiaDiem()
        {
            return diaDiem;
        }
    }

    class NhaPho: KhuDat
    {
        private int namXD;
        private int soTang;
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap nam xay dung: ");
            namXD = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so tang: ");
            soTang = Convert.ToInt32(Console.ReadLine());
        }
        public override void Xuat()
        {
            Console.Write("Nha pho - ");
            base.Xuat();
            Console.WriteLine($"Nam xay dung: {namXD}, So tang: {soTang}");
        }
        public int GetNamXD()
        {
            return namXD;
        }
    }
    class ChungCu: KhuDat
    {
        private int tang;
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap tang: ");
            tang = Convert.ToInt32(Console.ReadLine());
        }
        public override void Xuat()
        {
            Console.Write("Chung cu - ");
            base.Xuat();
            Console.WriteLine($"Tang: {tang}");
        }
    }

    class QLy
    {
        private List<KhuDat> khuDats = new List<KhuDat>();
        public void Nhap()
        {
            Console.Write("Nhap so luong khu dat: ");
            int n = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                KhuDat newKhuDat = null;
                Console.WriteLine("1. Nha pho");
                Console.WriteLine("2. Chung cu");
                Console.Write("Nhap lua chon: ");
                int t = Convert.ToInt32(Console.ReadLine());
                if (t != 1 && t != 2)
                {
                    Console.Write("Khong hop le. Vui long nhap lai: ");
                    t = Convert.ToInt32(Console.ReadLine());
                } else if (t == 1)
                {
                    newKhuDat = new NhaPho();
                    newKhuDat.Nhap();
                } else if (t == 2)
                {
                    newKhuDat = new ChungCu();
                    newKhuDat.Nhap();
                }
                khuDats.Add(newKhuDat);
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Danh sach khu dat:");
            foreach (var khuDat in khuDats)
            {
                khuDat.Xuat();
            }
        }

        public void TongGiaBan()
        {
            long tongKhuDat = 0;
            foreach (var khuDat in khuDats)
            {
                tongKhuDat += khuDat.GetGiaBan();
            }
            Console.WriteLine($"Tong gia ban: {tongKhuDat}");
            long tongNhaPho = 0;
            foreach (var khuDat in khuDats)
            {
                if (khuDat is NhaPho)
                {
                    tongNhaPho += khuDat.GetGiaBan();
                }
            }
            Console.WriteLine($"Tong gia ban nha pho: {tongNhaPho}");
            long tongChungCu = 0;
            foreach (var khuDat in khuDats)
            {
                if (khuDat is ChungCu)
                {
                    tongChungCu += khuDat.GetGiaBan();
                }
            }
            Console.WriteLine($"Tong gia ban chung cu: {tongChungCu}");
        }
        public void DieuKienKhuDat()
        {
            Console.WriteLine("Khu dat co dien tich tren 100m2 hoac nha pho co dien tich tren 60m2 va nam xay dung >= 2019:");
            foreach (var khuDat in khuDats)
            {
                if (khuDat.GetDienTich() > 100)
                {
                    khuDat.Xuat();
                }
                else if (khuDat is NhaPho && khuDat.GetDienTich() > 60)
                {
                    NhaPho np = (NhaPho)khuDat;
                    if (np != null && np.GetNamXD() >= 2019)
                    {
                        khuDat.Xuat();
                    }
                }
            }
        }
        public void TimKiem()
        {
            Console.Write("Nhap dia diem can tim: ");
            string diaDiemTim = Console.ReadLine();
            Console.Write("Nhap gia ban toi da: ");
            long giaBanTim = Convert.ToInt64(Console.ReadLine());
            Console.Write("Nhap dien tich toi thieu: ");
            double dienTichTim = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Danh sach khu dat phu hop:");
            foreach (var khuDat in khuDats)
            {
                bool diaDiemPhuHop = khuDat.GetDiaDiem().IndexOf(diaDiemTim, StringComparison.OrdinalIgnoreCase) >= 0;
                bool giaPhuHop = khuDat.GetGiaBan() <= giaBanTim;
                bool dienTichPhuHop = khuDat.GetDienTich() >= dienTichTim;

                if (diaDiemPhuHop && giaPhuHop && dienTichPhuHop)
                {
                    khuDat.Xuat();
                }
            }
        }
        public void Menu()
        {
            int t = -1;
            Console.WriteLine("----Menu----");
            Console.WriteLine("1. Nhap khu dat");
            Console.WriteLine("2. Xuat khu dat");
            Console.WriteLine("3. Tong gia ban cho 3 loai (khu dat, nha pho, chung cu)");
            Console.WriteLine("4. Danh sach khu dat co dien tich tren 100m2 hoac nha pho co dien tich tren 60m2 va nam xay dung >= 2019");
            Console.WriteLine("5. Tim kiem khu dat");
            Console.WriteLine("0. Thoat");
            while (t != 0)
            {
                Console.Write("Nhap lua chon: ");
                t = Convert.ToInt32(Console.ReadLine());
                switch (t)
                {
                    case 1:
                        Nhap();
                        break;
                    case 2:
                        Xuat();
                        break;
                    case 3:
                        TongGiaBan();
                        break;
                    case 4:
                        DieuKienKhuDat();
                        break;
                    case 5:
                        TimKiem();
                        break;
                    case 0:
                        Console.WriteLine("Thoat chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long thu lai.");
                        break;
                }
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            QLy run = new QLy();
            run.Menu();
        }
    }
}
