namespace themvaomang
{
    internal class Program
    {
        static void Main()
        {
            int[] N = new int[10];
            N[0] = 3;
            N[1] = 5;
            N[2] = 6;
            N[3] = 2;
            
            Console.WriteLine("Nhap phan tu can chen: ");
            if (!int.TryParse(Console.ReadLine(), out int x))
            {
                Console.WriteLine("Gia tri khong hop le.");
                return;
            }
            
            Console.WriteLine("Nhap vi tri can chen: ");
            if (!int.TryParse(Console.ReadLine(), out int index))
            {
                Console.WriteLine("Gia tri khong hop le.");
                return;
            }

            if (index < 0 || index > N.Length - 1)
            {
                Console.WriteLine("Khong the chen phan tu vao mang");
            }
            else
            {
                for (int i = N.Length - 1; i > index; i--)
                {
                    N[i] = N[i - 1];
                }
                N[index] = x;
                Console.WriteLine("Mang sau khi chen la: ");
                for (int i = 0; i < N.Length; i++)
                {
                    Console.Write(N[i] + " ");
                }
            }
        }
    }
}
