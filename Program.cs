//Console.WriteLine("ENTER FIRST NUMBER");
//int x=Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("ENTER second NUMBER");
//int y = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("the sum is " + (x+y));
//Console.WriteLine("=======================================");
//int[] numbers=new int[5];
//for (int i = 0; i <5; i++)
//{
//    Console.WriteLine("enter number");
//    numbers[i]=Convert.ToInt32(Console.ReadLine());
//}
//int p=numbers[0];
//for (int i = 1;i<numbers.Length;i++)
//{
//    if (numbers[i]>p)
//    {
//        p=numbers[i];
//    }
//}
//Console.WriteLine("the largest number is "+ p);
//Console.WriteLine("=======================================");
string[] names =new string[3];
double[] grades=new double[3];
for(int i=0;i<3;i++)
{
    Console.WriteLine("ENTER STUDENT NAME");
    names[i] = Console.ReadLine();
    Console.WriteLine("ENTER STUDENT GRADE");
    grades[i]=double.Parse(Console.ReadLine());
}
double sum  = 0;    
for(int i=0; i < 3; i++)
{
    sum+= grades[i];
}
double avg=sum/3;
Console.WriteLine("average grade= " + avg);
Console.WriteLine("STUDENT WITH GRADES BOVE AVERAGE :");
for(int i=0;i<3; i++)
{
    if (grades[i]>avg)
    {
        Console.WriteLine(names[i]);
    }
}