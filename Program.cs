namespace _22_10_2025
{
    internal class Program
    {
        static bool Special(int s) { 

            if(s % 2==0 && s % 3 == 0)
            {
                return true; 
        
            }
            else 
            {                 
                return false;
            }
        }
        static int Specialsum()
        {
            int sum = 0;
            for(int i = 1; i <= 50; i++)
            {
               if(Special(i)==true)
               {
                    sum=sum+ i;
               }
            }
            return sum;

        }
        static void Main(string[] args)
        {
            Console.WriteLine(Specialsum());
        }
    }
}
