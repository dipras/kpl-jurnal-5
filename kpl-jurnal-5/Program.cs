string nim = "12345678";
string angkaPertama = nim.Substring(0, 2);
string angkaKedua = nim.Substring(2, 2);
string angkaKetiga = nim.Substring(4, 2);

var penjumlahan = new Penjumlahan();

switch (nim[^1])
{
    case '1':
    case '2':
        float aFloat = float.Parse(angkaPertama);
        float bFloat = float.Parse(angkaKedua);
        float cFloat = float.Parse(angkaKetiga);
        float hasilFloat = penjumlahan.JumlahTigaAngka(aFloat, bFloat, cFloat);
        Console.WriteLine($"Hasil penjumlahan (float): {hasilFloat}");
        var databaseFloat = new SimpleDataBase<float>();
        databaseFloat.AddNewData(aFloat);
        databaseFloat.AddNewData(bFloat);
        databaseFloat.AddNewData(cFloat);
        databaseFloat.PrintAllData();
        break;

    case '3':
    case '4':
    case '5':
        double aDouble = double.Parse(angkaPertama);
        double bDouble = double.Parse(angkaKedua);
        double cDouble = double.Parse(angkaKetiga);
        double hasilDouble = penjumlahan.JumlahTigaAngka(aDouble, bDouble, cDouble);
        Console.WriteLine($"Hasil penjumlahan (double): {hasilDouble}");
        var databaseDouble = new SimpleDataBase<double>();
        databaseDouble.AddNewData(aDouble);
        databaseDouble.AddNewData(bDouble);
        databaseDouble.AddNewData(cDouble);
        databaseDouble.PrintAllData();
        break;

    case '6':
    case '7':
    case '8':
        int aInt = int.Parse(angkaPertama);
        int bInt = int.Parse(angkaKedua);
        int cInt = int.Parse(angkaKetiga);
        int hasilInt = penjumlahan.JumlahTigaAngka(aInt, bInt, cInt);
        Console.WriteLine($"Hasil penjumlahan (int): {hasilInt}");
        var databaseInt = new SimpleDataBase<int>();
        databaseInt.AddNewData(aInt);
        databaseInt.AddNewData(bInt);
        databaseInt.AddNewData(cInt);
        databaseInt.PrintAllData();
        break;

    case '9':
    case '0':
        long aLong = long.Parse(angkaPertama);
        long bLong = long.Parse(angkaKedua);
        long cLong = long.Parse(angkaKetiga);
        long hasilLong = penjumlahan.JumlahTigaAngka(aLong, bLong, cLong);
        Console.WriteLine($"Hasil penjumlahan (long): {hasilLong}");
        var databaseLong = new SimpleDataBase<long>();
        databaseLong.AddNewData(aLong);
        databaseLong.AddNewData(bLong);
        databaseLong.AddNewData(cLong);
        databaseLong.PrintAllData();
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

public class SimpleDataBase<T>
{
    public List<T> storedData { get; set; }
    public List<DateTime> inputDates { get; set; }

    public SimpleDataBase()
    {
        storedData = [];
        inputDates = [];
    }

    public void AddNewData(T data)
    {
        storedData.Add(data);
        inputDates.Add(DateTime.UtcNow);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
        }
    }
}
