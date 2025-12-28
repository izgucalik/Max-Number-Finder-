using System;

public class Program
{
    static public void Main (string[] args)
    {
        
      int[] num = { 6, 33, 23, 98, 456, 3};
      int maxNum = num[0];
      for (int i = 0; i < num.Length; i++)
      {
          if (num[i] > maxNum)
          {
              maxNum = num[i];
          }
          
      }
      Console.WriteLine(maxNum);
      
        
        
        
        
       Console.Read();

    }

}
