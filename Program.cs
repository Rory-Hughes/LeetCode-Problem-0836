using System.Numerics;

/*
 *  public class Solution
 *  {
 *      public double LargestTriangleArea(int[][] points)
 *      {
 *          double maxArea = 0;
 *          var arrayLen = points.Length;
 *          for (int i = 0; i < arrayLen - 2; i++)
 *          {
 *              for (int j = i + 1; j < arrayLen; j++)
 *              {
 *                  for (int k = j + 1; k < arrayLen; k++)
 *                  {
 *                      var currentArea = GetArea(points[i], points[j], points[k]);
 *                      if (currentArea > maxArea)
 *                      {
 *                          maxArea = currentArea;
 *                      }
 *                  }
 *              }
 *          }
 *          
 *          return maxArea;
 *      }
 *      
 *      
 *      public double GetArea(int[] pointA, int[] pointB, int[] pointC)
 *      {
 *          return Math.Abs((double)(pointA[0] * (pointB[1] - pointC[1]) + pointB[0] * (pointC[1] - pointA[1]) + pointC[0] * (pointA[1] - pointB[1]))) / 2;
 *      }
 *  }

public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        int[][] points = new int[][]
        {
            new int[] {0, 0},
            new int[] {0, 1},
            new int[] {1, 0},
            new int[] {0, 2},
            new int[] {2, 0}
        };
        double result = solution.LargestTriangleArea(points);
        Console.WriteLine($"The largest triangle area is: {result}");
    }
}
*/





/*
An axis-aligned rectangle is represented as a list [x1, y1, x2, y2], where(x1, y1) is the coordinate of its bottom-left corner, and (x2, y2) is the coordinate of its top-right corner. Its top and bottom edges are parallel to the X-axis, and its left and right edges are parallel to the Y-axis.

Two rectangles overlap if the area of their intersection is positive. To be clear, two rectangles that only touch at the corner or edges do not overlap.

Given two axis-aligned rectangles rec1 and rec2, return true if they overlap, otherwise return false.

 

Example 1:

Input: rec1 = [0, 0, 2, 2], rec2 = [1, 1, 3, 3]
Output: true
Example 2:

Input: rec1 = [0, 0, 1, 1], rec2 = [1, 0, 2, 1]
Output: false
Example 3:

Input: rec1 = [0, 0, 1, 1], rec2 = [2, 2, 3, 3]
Output: false



Constraints:

rec1.length == 4
rec2.length == 4
- 109 <= rec1[i], rec2[i] <= 109
rec1 and rec2 represent a valid rectangle with a non-zero area.*/

/*
public class Solution
{
    public bool IsRectangleOverlap(int[] rec1, int[] rec2)
    {
        int x1 = rec1[0];
        int y1 = rec1[1];
        int x2 = rec1[2];
        int y2 = rec1[3];
        int x3 = rec2[0];
        int y3 = rec2[1];
        int x4 = rec2[2];
        int y4 = rec2[3];

        if (y3 >= y2 || y4 <= y1 || x3 >= x2 || x4 <= x1)
        {
            return false;
        } else
        {
            return true;
        }
    }
}*/

public class Solution
{
    public bool IsRectangleOverlap(int[] rec1, int[] rec2)
    {
        if (rec2[1] >= rec1[3] || rec2[3] <= rec1[1] || rec2[0] >= rec1[2] || rec2[2] <= rec1[0])
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        int[] rec1 = new int[] { 0, 0, 2, 2 };
        int[] rec2 = new int[] { 1, 1, 3, 3 };

        int[] rec3 = new int[] { 0, 0, 2, 2 };
        int[] rec4 = new int[] { 5, 5, 8, 8 };

        bool result = solution.IsRectangleOverlap(rec3, rec4);

        Console.WriteLine(result);

    }
}