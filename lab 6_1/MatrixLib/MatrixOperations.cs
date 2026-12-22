namespace MyLibrary
{
    public class OurClassLibrary
    {
        public static int[] GetColumnWithMinSum(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int minSum = int.MaxValue;
            int minCol = 0;

            for (int j = 0; j < m; j++)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                    sum += matrix[i, j];

                if (sum < minSum)
                {
                    minSum = sum;
                    minCol = j;
                }
            }

            int[] result = new int[n];
            for (int i = 0; i < n; i++)
                result[i] = matrix[i, minCol];

            return result;
        }
    }
}
