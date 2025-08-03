int[] arr = [1,2,3,4,5,6,7,8,9,10];

var t1 = Task.Run(() => Iterate(arr));
var t2= Task.Run(() => Iterate(arr));
await Task.WhenAll(t1, t2);

void Iterate(int[] x)
{
    lock (x.SyncRoot)
    {
        foreach (var i in x)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();
        for (int i = 0; i < x.Length / 2; i++)
        {
            (x[i], x[x.Length - 1 - i]) = (x[x.Length - 1 - i], x[i]);
        }
    }
} 
