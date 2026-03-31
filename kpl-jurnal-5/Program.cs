string nim = "12345678";
string angkaPertama = nim.Substring(0, 2);
string angkaKedua = nim.Substring(2, 2);
string angkaKetiga = nim.Substring(4, 2);

switch (nim[^1])
{
    case '1':
    case '2':
        var databaseFloat = new SimpleDataBase<float>();
        databaseFloat.AddNewData(float.Parse(angkaPertama));
        databaseFloat.AddNewData(float.Parse(angkaKedua));
        databaseFloat.AddNewData(float.Parse(angkaKetiga));
        databaseFloat.PrintAllData();
        break;

    case '3':
    case '4':
    case '5':
        var databaseDouble = new SimpleDataBase<double>();
        databaseDouble.AddNewData(double.Parse(angkaPertama));
        databaseDouble.AddNewData(double.Parse(angkaKedua));
        databaseDouble.AddNewData(double.Parse(angkaKetiga));
        databaseDouble.PrintAllData();
        break;

    case '6':
    case '7':
    case '8':
        var databaseInt = new SimpleDataBase<int>();
        databaseInt.AddNewData(int.Parse(angkaPertama));
        databaseInt.AddNewData(int.Parse(angkaKedua));
        databaseInt.AddNewData(int.Parse(angkaKetiga));
        databaseInt.PrintAllData();
        break;

    case '9':
    case '0':
        var databaseLong = new SimpleDataBase<long>();
        databaseLong.AddNewData(long.Parse(angkaPertama));
        databaseLong.AddNewData(long.Parse(angkaKedua));
        databaseLong.AddNewData(long.Parse(angkaKetiga));
        databaseLong.PrintAllData();
        break;

    default:
        Console.WriteLine("Digit akhir NIM tidak valid.");
        break;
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
