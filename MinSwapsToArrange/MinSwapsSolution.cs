using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MinSwapsToArrange
{
    public class MinSwapsSolution
    {
        public int MinSwaps(int[][] grid)
        {
            int result = 0;

            List<int> indexVals = new List<int>();


            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = grid[i].Length - 1; j >= 0; j--) {
                    if (grid[i][j] == 1)
                    {
                        indexVals.Add(j);
                        break;
                    }
                }

            }

            if (indexVals.Count==1|| indexVals.All(x => x == 0))
            {
                return 0;
            }

            if (indexVals.All(x => x == indexVals[0])) {
                return -1;
            }

            List<int> foundVals = new List<int>();
            for (int i = 0; i < indexVals.Count; i++)
            {
                bool swapped = false;
                int temp = 0;
                for (int j = i; j < indexVals.Count; j++)
                {
                    if (indexVals[j] <= i)
                    {
                        
                        if (j==i)
                        {
                            foundVals.Add(j);
                            break;
                        }
                        
                        int x = (j) - foundVals.Count;
                        if (x<0)
                        {
                            x = x * (-1);
                        }
                        result = result + x;
                        swapped = true;
                        temp = indexVals[j];
                        foundVals.Add(j);
                        indexVals.RemoveAt(j);
                        break;
                    }

                }

                if (!swapped && indexVals[i] > i)
                    return -1;

                if (swapped)
                {
                    if (i==0)
                    {
                        indexVals.Insert(i, temp);
                    }
                    else
                    {
                        indexVals.Insert(i-1, temp);
                    }
                    
                }
            }


            return result;
        }
    }
}
