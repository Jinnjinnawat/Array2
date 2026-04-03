using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // array ไม่ประกาศค่าเริ่มต้น
            /*
            int[] number = new int[4];

            number[0] = 10;
            number[1] = 20;
            number[2] = 30;
            number[3] = 50;

            //แสดงค่า array
            Console.Write("Index {0} ", number[0]);//Index 10
            */


            // array แบบประกาศค่าเริ่มต้น
            /*
            int[] number ={10,20,30,40};
            //แสดงค่า array
            Console.Write("Index {0}", number[0]);
            */

            //นับจำนวนสมาชิก array
            /*
            string[] products = new string[] { "ปากกา", "ดินสอ", "ไม้บรรทัด" };
            int[] stock = new int[] { 100, 150, 200 };
            */


            //for
            /*
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine("Product {0}={1}", i, products[i]);
            }
            */

            // ใช้ ForEach ลูปใน array  type ต้องตรงกันกับ array
            /*
            foreach (string i in products)
            {
                Console.WriteLine("Product {0}", i);
            }
            */


            // Array 2 มิติ แบบกำหนดค่าเริ่มต้น 
            int[,] number = {
            { 1, 2 }, { 3, 4 }, { 5, 6 }
                // 3 แถว 3 คอลัมน์
            };
            Console.WriteLine(number[0, 0]);
        }

    }
}