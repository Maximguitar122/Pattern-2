using System;
using System.IO;
using System.Threading.Tasks;
class Program
{
  static void Main()
  {
    Console.WriteLine("Введіть розташування");
    string folder = Console.ReadLine();
    int count = 0;
    object locker = new object();

    Task t1 = Task.Run(() =>
    {
      try
      {
        foreach (var file in Directory.EnumerateFiles(folder, "*.txt", SearchOption.AllDirectories))
        {
          lock (locker)
          {
            Console.WriteLine(file);
            count++;
          }
          lock (locker) {
            Console.WriteLine("Пошук завершено");
          }

        }
      }
      catch (Exception erorr)
      {
        Console.WriteLine(erorr.Message);
      }
    });

    Task t2 = Task.Run(() =>
    {

      try
      {
        foreach (var file in Directory.EnumerateFiles(folder, "*.mp3", SearchOption.AllDirectories))
        {
          lock (locker)
          {
            Console.WriteLine(file);
            count++;
          }
          lock (locker)
          {
            Console.WriteLine("Пошук завершено");
          }
        }
      }
      catch (Exception erorr)
      {
        Console.WriteLine(erorr.Message);
      }
    });
    Task t3 = Task.Run(() =>
    {

      try
      {
        foreach (var file in Directory.EnumerateFiles(folder, "*.jpg", SearchOption.AllDirectories))
        {
          lock (locker)
          {
            Console.WriteLine(file);
            count++;
          }
          lock (locker)
          {
            Console.WriteLine("Пошук завершено");
          }
        }
      }
      catch (Exception erorr)
      {
        Console.WriteLine(erorr.Message);
      }

    });
    Task.WaitAll(t1, t2, t3);
    Console.WriteLine($"Знайдено файлів {count}");
  }
  
  

}
