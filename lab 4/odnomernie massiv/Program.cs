string[] binaryArray = { "101", "1100", "1111", "10010", "11011" };
int addend = Convert.ToInt32("1010", 2);

for (int i = 0; i < binaryArray.Length; i++)
{
    int value = Convert.ToInt32(binaryArray[i], 2);
    int result = value + addend;
    string resultBinary = Convert.ToString(result, 2);

    Console.WriteLine($"{binaryArray[i]} + 1010 = {resultBinary}  ({value} + {addend} = {result})");
}
