namespace D11416214_W13_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDel hander = new MyDel(MyMath.Mul);
            hander += new MyDel(MyMath.Sub);
            hander += new MyDel(MyMath.Add);
            hander += new MyDel(MyMath.Div);
            hander -= new MyDel(MyMath.Mul);
            hander -= new MyDel(MyMath.Div);
            hander(10, 20);
            Console.WriteLine(MyMath.str);
        }
    }
}
