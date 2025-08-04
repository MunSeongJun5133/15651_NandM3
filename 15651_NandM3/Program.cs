using System;
using System.Text;

namespace _15651_NandM3
{
    internal class Program
    {
        static Int32 n;
        static Int32 m;
        static StringBuilder sb = new StringBuilder();
        static Int32[] result;
        static void Main(string[] args)
        {
            String[] nm = Console.ReadLine().Split();
            n = Int32.Parse(nm[0]);
            m = Int32.Parse(nm[1]);
            result = new Int32[m];

            DFS(0);

            Console.WriteLine(sb.ToString().TrimEnd());
        }

        static void DFS(Int32 depth)
        {
            if(depth == m)
            {
                for (Int32 i = 0; i < m; i++)
                    sb.Append(result[i] + " ");
                sb.AppendLine();
                return;
            }

            else
            {
                for(Int32 i = 1; i <= n; i++)
                {
                    result[depth] = i;
                    DFS(depth + 1);
                }
            }
        }
    }
}
