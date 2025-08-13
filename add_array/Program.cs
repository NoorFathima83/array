using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace add_array
{
    class Program
    {
        static void Main(string[] args)
        {
            int r1, r2, c1, c2;
            Console.WriteLine("enter the r1 limit");
            r1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the c1 limit");
            c1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the r2 limit");
            r2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the c2 limit");
            c2 = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[r1,c1];
            int[,] B= new int[r2,c2];
            int[,] C = new int[r1,c1];
            if(r1==r2&&c1==c2)
            {
                Console.WriteLine("enter the first matrix");
                for (int i= 0;i<r1;i++)
                {
                      for(int j=0;j<c1;j++)
                    {
                       A[i,j]= Convert.ToInt32(Console.ReadLine());
                    }
                }
                Console.WriteLine(" the first matrix");
                for (int i = 0; i < r1; i++)
                {
                    for (int j = 0; j < c1; j++)
                    {
                        Console.WriteLine(A[i, j] + " "); 
                    }
                }
                Console.WriteLine("enter the second matrix");
                for (int i=0;i<r2;i++)
                {
                    for(int j=0;j<c2;j++)
                    {
                        B[i,j]=Convert.ToInt32(Console.ReadLine());
                    }
                }
                Console.WriteLine("the second matrix");
                for (int i = 0; i < r2; i++)
                {
                    for (int j = 0; j < c2; j++)
                    {
                        Console.WriteLine(B[i, j] + " ");
                    }
                }
                Console.WriteLine("array elements");
                for (int i = 0; i < r1; i++)
                {
                    for (int j = 0; j < c1; j++)
                    {
                        C[i, j] = A[i, j] + B[i, j];
                        Console.Write(C[i, j] + " ");
                    }
                    Console.WriteLine();
                }
                
            }
            else
            {
                Console.WriteLine("addition is not entered");
            }
            Console.ReadKey();
        }
    }
}
