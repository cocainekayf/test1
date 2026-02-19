using System;

//int son;


//do
//{
//    Console.WriteLine("Son kiriting \n Agar 0 raqamini kiritsangiz dastur to'xtaydi");
//    son = int.Parse(Console.ReadLine());

//    if (son > 0)
//    {
//        int i = 0;
//        while (i < son)
//        {
//            i++;
//            Console.WriteLine(i + " ");
//        }
//    }
//    else if (son < 0)
//    {
//        int i = son;
//        while (i < 0)
//        {
//            i++;
//            Console.WriteLine(i + " ");
//        }
//    }
//} while (son != 0);
//Console.WriteLine(" Tamom");

int son;

do
{
    Console.WriteLine("SOn kirit");
    son = int.Parse(Console.ReadLine());

    if (son > 0)
    {
        for (int i = 0; i < son; i++)
        {
            Console.WriteLine(i + " ");
        }


    }
    else if (son < 0)
    {
        for (int i = son; i < 0; i++)
        {
            Console.WriteLine(i + " ");
        }
    }
}
while (son != 0);

