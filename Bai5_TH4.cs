
using System;
using System.Collections.Generic;
using System.Linq;

class CauThu
{
    public string HoTen { get; set; }
    public int SoAo { get; set; }

    public CauThu(string hoTen, int soAo)
    {
        HoTen = hoTen;
        SoAo = soAo;
    }
}

class HuanLuyenVien
{
    public string HoTen { get; set; }

    public HuanLuyenVien(string hoTen)
    {
        HoTen = hoTen;
    }
}

class DoiBong
{
    public string TenDoi { get; set; }
    public List<CauThu> DanhSachCauThu { get; set; }
    public HuanLuyenVien HLV { get; set; }

    public DoiBong(string tenDoi, HuanLuyenVien hlv)
    {
        TenDoi = tenDoi;
        HLV = hlv;
        DanhSachCauThu = new List<CauThu>();
    }

    public void Nhap()
    {
        Console.Write("Nhap so cau thu: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Ten cau thu: ");
            string ten = Console.ReadLine();

            Console.Write("So ao: ");
            int soAo = int.Parse(Console.ReadLine());

            DanhSachCauThu.Add(new CauThu(ten, soAo));
        }
    }

    public void Xuat()
    {
        Console.WriteLine("Doi bong: " + TenDoi);
        Console.WriteLine("HLV: " + HLV.HoTen);

        foreach (CauThu ct in DanhSachCauThu)
        {
            Console.WriteLine(ct.SoAo + " - " + ct.HoTen);
        }
    }
}

class TranDau
{
    public DoiBong Doi1 { get; set; }
    public DoiBong Doi2 { get; set; }
    public int? BanThang1 { get; set; }
    public int? BanThang2 { get; set; }

    public TranDau(DoiBong doi1, DoiBong doi2)
    {
        Doi1 = doi1;
        Doi2 = doi2;
    }

    public void NhapKetQua()
    {
        Console.WriteLine(Doi1.TenDoi + " - " + Doi2.TenDoi);

        Console.Write("Ban thang doi 1: ");
        BanThang1 = int.Parse(Console.ReadLine());

        Console.Write("Ban thang doi 2: ");
        BanThang2 = int.Parse(Console.ReadLine());
    }

    public DoiBong DoiThang()
    {
        if (BanThang1 == null || BanThang2 == null)
            return null;

        if (BanThang1 == BanThang2)
        {
            Console.WriteLine("Tran dau hoa, nhap lai ket qua!");
            return null;
        }

        return BanThang1 > BanThang2 ? Doi1 : Doi2;
    }

    public void Xuat()
    {
        if (BanThang1 == null)
            Console.WriteLine(Doi1.TenDoi + " - " + Doi2.TenDoi + " (Chua thi dau)");
        else
            Console.WriteLine(Doi1.TenDoi + " " + BanThang1 + " - " +
                              BanThang2 + " " + Doi2.TenDoi);
    }
}

class BangThiDau
{
    public string TenBang { get; set; }
    public List<DoiBong> DanhSachDoi { get; set; }

    public BangThiDau(string tenBang)
    {
        TenBang = tenBang;
        DanhSachDoi = new List<DoiBong>();
    }

    public void ThemDoi(DoiBong doi)
    {
        DanhSachDoi.Add(doi);
    }

    public List<DoiBong> ThiDauVongBang()
    {
        List<TranDau> lich = new List<TranDau>();

        for (int i = 0; i < DanhSachDoi.Count; i++)
        {
            for (int j = i + 1; j < DanhSachDoi.Count; j++)
            {
                lich.Add(new TranDau(DanhSachDoi[i], DanhSachDoi[j]));
            }
        }

        Console.WriteLine("\nLICH THI DAU BANG " + TenBang);

        List<DoiBong> doiDuocChon = new List<DoiBong>();

        foreach (TranDau tran in lich)
        {
            tran.NhapKetQua();
        }

        foreach (DoiBong doi in DanhSachDoi)
        {
            int diem = 0;
            int hieuSo = 0;

            foreach (TranDau tran in lich)
            {
                if (tran.Doi1 == doi)
                {
                    diem += tran.BanThang1 > tran.BanThang2 ? 3 :
                            tran.BanThang1 == tran.BanThang2 ? 1 : 0;

                    hieuSo += tran.BanThang1.Value - tran.BanThang2.Value;
                }
                else if (tran.Doi2 == doi)
                {
                    diem += tran.BanThang2 > tran.BanThang1 ? 3 :
                            tran.BanThang2 == tran.BanThang1 ? 1 : 0;

                    hieuSo += tran.BanThang2.Value - tran.BanThang1.Value;
                }
            }

            Console.WriteLine(doi.TenDoi + " - Diem: " + diem +
                              " - Hieu so: " + hieuSo);

            doiDuocChon.Add(doi);
        }

        var xepHang = DanhSachDoi.Select(doi =>
        {
            int diem = 0;
            int hieuSo = 0;

            foreach (TranDau tran in lich)
            {
                if (tran.Doi1 == doi)
                {
                    diem += tran.BanThang1 > tran.BanThang2 ? 3 :
                            tran.BanThang1 == tran.BanThang2 ? 1 : 0;
                    hieuSo += tran.BanThang1.Value - tran.BanThang2.Value;
                }
                else if (tran.Doi2 == doi)
                {
                    diem += tran.BanThang2 > tran.BanThang1 ? 3 :
                            tran.BanThang2 == tran.BanThang1 ? 1 : 0;
                    hieuSo += tran.BanThang2.Value - tran.BanThang1.Value;
                }
            }

            return new { Doi = doi, Diem = diem, HieuSo = hieuSo };
        })
        .OrderByDescending(x => x.Diem)
        .ThenByDescending(x => x.HieuSo)
        .ToList();

        return xepHang.Take(2).Select(x => x.Doi).ToList();
    }
}

class GiaiDau
{
    public List<BangThiDau> DanhSachBang { get; set; }

    public GiaiDau()
    {
        DanhSachBang = new List<BangThiDau>();
    }

    public void NhapDuLieu()
    {
        for (int i = 0; i < 32; i++)
        {
            Console.WriteLine("\nNHAP DOI BONG " + (i + 1));

            Console.Write("Ten doi bong: ");
            string tenDoi = Console.ReadLine();

            Console.Write("Ten HLV: ");
            string tenHLV = Console.ReadLine();

            DoiBong doi = new DoiBong(
                tenDoi,
                new HuanLuyenVien(tenHLV)
            );

            doi.Nhap();

            int soBang = i / 4;

            if (DanhSachBang.Count <= soBang)
            {
                DanhSachBang.Add(
                    new BangThiDau("Bang " + (char)('A' + soBang))
                );
            }

            DanhSachBang[soBang].ThemDoi(doi);
        }
    }

    public void ThiDau()
    {
        List<DoiBong> vongTiepTheo = new List<DoiBong>();

        foreach (BangThiDau bang in DanhSachBang)
        {
            Console.WriteLine("\n========== " + bang.TenBang + " ==========");

            vongTiepTheo.AddRange(bang.ThiDauVongBang());
        }

        int vong = 1;

        while (vongTiepTheo.Count > 1)
        {
            Console.WriteLine("\n========== VONG " + vong + " ==========");

            List<DoiBong> doiThang = new List<DoiBong>();

            for (int i = 0; i < vongTiepTheo.Count; i += 2)
            {
                TranDau tran = new TranDau(
                    vongTiepTheo[i],
                    vongTiepTheo[i + 1]
                );

                tran.NhapKetQua();

                DoiBong thang = tran.DoiThang();

                while (thang == null)
                {
                    tran.NhapKetQua();
                    thang = tran.DoiThang();
                }

                doiThang.Add(thang);
            }

            vongTiepTheo = doiThang;
            vong++;
        }

        Console.WriteLine("\n========== VO DICH ==========");
        Console.WriteLine("Doi vo dich: " + vongTiepTheo[0].TenDoi);
    }

    public void XuatThongTin()
    {
        foreach (BangThiDau bang in DanhSachBang)
        {
            Console.WriteLine("\n" + bang.TenBang);

            foreach (DoiBong doi in bang.DanhSachDoi)
            {
                Console.WriteLine(doi.TenDoi);
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        GiaiDau giai = new GiaiDau();

        int chon;

        do
        {
            Console.WriteLine("\n===== QUAN LY GIAI DAU WORLD CUP =====");
            Console.WriteLine("1. Nhap thong tin 32 doi bong");
            Console.WriteLine("2. Xem danh sach cac bang");
            Console.WriteLine("3. Bat dau thi dau");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");

            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    giai = new GiaiDau();
                    giai.NhapDuLieu();
                    break;

                case 2:
                    giai.XuatThongTin();
                    break;

                case 3:
                    giai.ThiDau();
                    break;

                case 0:
                    Console.WriteLine("Ket thuc chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (chon != 0);
    }
}
