namespace ConsoleApp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Datalist<int> intList = new();
            intList.Add(1);
            intList.Add(2);
            intList.Add(3);

            intList.GetAll();
            Datalist<string> stringList = new();
            stringList.Add("maga");
            stringList.Add("maga");
            stringList.Add("maga");
            stringList.GetAll();

            Datalist<double> doubleList = new();
            doubleList.Add(1.5);
            doubleList.Add(2.5);
            Datalist<bool> boolList = new();
            if (true)
            {
                boolList.Add(true);
                Console.WriteLine("true added");
            }
            else
          
            {
                boolList.Add(false);
            }
        }
    }
}
public class Datalist<T>
{
    private T[] Datas;

    public Datalist()
    {
        Datas = [];
    }
    public void Add(T items)
    {
        Array.Resize(ref Datas, Datas.Length + 1);
        Datas[Datas.Length - 1] = items;
    }
    public void GetAll()
    {
        foreach (var item in Datas)
        {
            Console.WriteLine(item);
        }
    }

}

