using System.Runtime.CompilerServices;

Console.WriteLine("Hello, IntReverse!");

void intReverse()
{
    int number = 1234567890;

    string str = number.ToString();

    char[] cha = str.ToArray();
   // Console.WriteLine(cha);
    char temp;

    for (int i = 0; i < cha.Count()/2; i++)
    {
        temp = cha[i];  //
        cha[i] = cha[cha.Count() -i-1];
        cha[cha.Count() -i-1] = temp;

    }
    Console.WriteLine(cha);
    bool newCha = int.TryParse(cha, out int num);

    //Console.WriteLine(newCha);
    Console.WriteLine(num);

    Console.WriteLine(1234%100000/10000);

    // foreach (char c in cha)
    // {
    //     Console.WriteLine(c);
    // }

}

//intReverse();

void StringToInt()
{
    string str = "14789";

    // int res = Convert.ToInt32(str);
    // Console.WriteLine(res);

    int result = 0;
    foreach (char c in str)
    {
        int i = c - '0';  // from char to int
        result = result * 10 + i;  
       // Console.WriteLine((int) c);  
    }
    Console.WriteLine(result);
   // Console.WriteLine(8|9);
}

StringToInt();

//0*10 + 1 - 0; => 1
//1*10 + 4 - 0; => 14
//14*10 + 7 - 0 => 147
//147*10 + 8-0 => 1478
//1478*10 + 9 => 14789
