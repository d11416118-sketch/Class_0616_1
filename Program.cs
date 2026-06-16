namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDel hander = new MyDel(MyMath.Add);
            hander += new MyDel(MyMath.Sub);
            hander += new MyDel(MyMath.Mul);
            hander += new MyDel(MyMath.Div);

            hander(20, 30);

            Console.WriteLine(MyMath.str);

            //Student s1 = new Student();

        }
    }
}
