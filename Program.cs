// See https://aka.ms/new-console-template for more information
String name = "Shuai";

String skylineWord = skylineConvert(name);

Console.WriteLine(name + " spelled in skyline format is " + skylineWord);

Console.WriteLine();
string skylineConvert(string name)
{
    String x = "";
    for (int i = 0; i< name.Length; i++)
    {
        if (i % 2 == 0)
        {
            x += name[i].ToString().ToUpper();
        }
        else
        {
            x += name[i].ToString().ToLower();
        }
    }
    return x;
}