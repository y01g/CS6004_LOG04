public class ParameterDemo
{
    // Method 1: Increase using ref parameter
    public void Increase(ref int number)
    {
        number += 10;
    }

    // Method 2: GetFullName using out parameter
    public void GetFullName(out string fullname)
    {
        fullname = "Chiran Rai";
    }

    // Method 3: SumAll using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }
}
