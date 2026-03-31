string nim = "12345678";
string angkaPertama = nim.Substring(0, 2);
string angkaKedua = nim.Substring(2, 2);
string angkaKetiga = nim.Substring(4, 2);

var penjumlahan = new Penjumlahan();

switch (nim[^1])
{
    case '1':
    case '2':
        float hasilFloat = penjumlahan.JumlahTigaAngka(
            float.Parse(angkaPertama),
            float.Parse(angkaKedua),
            float.Parse(angkaKetiga));
        Console.WriteLine($"Hasil penjumlahan (float): {hasilFloat}");
        break;

    case '3':
    case '4':
    case '5':
        double hasilDouble = penjumlahan.JumlahTigaAngka(
            double.Parse(angkaPertama),
            double.Parse(angkaKedua),
            double.Parse(angkaKetiga));
        Console.WriteLine($"Hasil penjumlahan (double): {hasilDouble}");
        break;

    case '6':
    case '7':
    case '8':
        int hasilInt = penjumlahan.JumlahTigaAngka(
            int.Parse(angkaPertama),
            int.Parse(angkaKedua),
            int.Parse(angkaKetiga));
        Console.WriteLine($"Hasil penjumlahan (int): {hasilInt}");
        break;

    case '9':
    case '0':
        long hasilLong = penjumlahan.JumlahTigaAngka(
            long.Parse(angkaPertama),
            long.Parse(angkaKedua),
            long.Parse(angkaKetiga));
        Console.WriteLine($"Hasil penjumlahan (long): {hasilLong}");
        break;

    default:
        Console.WriteLine("Digit akhir NIM tidak valid.");
        break;
}

public class Penjumlahan
{
    public T JumlahTigaAngka<T>(T angka1, T angka2, T angka3)
    {
        dynamic hasil = angka1;
        hasil += (dynamic)angka2;
        hasil += (dynamic)angka3;
        return (T)hasil;
    }
}
