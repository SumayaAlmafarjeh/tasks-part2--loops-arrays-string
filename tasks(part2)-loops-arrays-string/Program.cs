using System;
using System.Linq;

class Program
{

    static void Main(String[] args)
    {
        
        //loops question 1:ZigZag Numbers
        Console.WriteLine("How many rows do you want to display???");

        int n = Convert.ToInt16(Console.ReadLine());
        for (int i = 1; i <= n; i++) {//line number 
            for (int j = 1; j <= i; j++) {
                if (i % 2 == 0) {
                    continue;
                }
                else
                {
                    Console.Write(j);
                }
            }
            if (i % 2 == 0)
            {
                for (int k = i; k >= 1; k--)
                {
                    Console.Write(k);
                }
            }
            Console.WriteLine();
        }


        Console.WriteLine("**************************");
        //loops q2:Mirror Number Pattern

        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= i; j++) {
                Console.Write(j);
            }

            for (int k = i; k >= 1; k--)
            {
                Console.Write(k);

            }
            Console.WriteLine();
        }

        Console.WriteLine("**************************");

        //loops q3:Centered Number Pyramid
        for (int i = 1; i <= n; i++) {
            // Print spaces for centering
            for (int s = 1; s <= n - i; s++) {
                Console.Write(" ");
            }

            // Print increasing numbers
            for (int j = 1; j <= i; j++) {
                Console.Write(j);
            }

            // Print decreasing numbers
            for (int k = i - 1; k >= 1; k--) {
                Console.Write(k);
            }

            Console.WriteLine();
        }


        Console.WriteLine("**************************");

        //loops q4:Skip Numbers Pattern
        Console.WriteLine("**************************");
        for (int i = 1; i <= n; i++) {
            int num = 1;
            for (int j = 1; j <= i; j++) {
                Console.Write(num);
                num += 2;
            }
            Console.WriteLine();
        }

        //loops q5:Row Sum Pattern
            int rowValue = 1;
            for (int i = 1; i <= n; i++) {
                for (int j = 1; j <= i; j++) {
                    Console.Write(rowValue);
                }
                rowValue *= 2;
                Console.WriteLine();
            }

        Console.WriteLine("**************************");

        //loops q6:Alternating Direction Triangle
        for (int i = 1; i <= n; i++)
        {//line number 
            for (int j = 1; j <= i; j++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }
                else
                {
                    Console.Write(j);
                }
            }
            if (i % 2 == 0)
            {
                for (int k = i; k >= 1; k--)
                {
                    Console.Write(k);
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("**************************");

        //loops q7:Hollow Pyramid Numbers
        for (int i = 1; i <= n; i++)
        {
            for (int s = 1; s <= n - i; s++)
            {
                Console.Write(" ");
            }
            for (int j = 1; j <= (2 * i - 1); j++)
            {
                if (j == 1 || j == (2 * i - 1) || i == n)
                {
                    Console.Write("1");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }


        Console.WriteLine("**************************");

        //loops q8:Diagonal Cross Pattern
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= n; j++)
            {
                if (j == i || j == n - i + 1)
                {
                    Console.Write(i);
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("**************************");

        //loops q9:Incremental Blocks
        int count = 1;
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(count + " ");
                count++;
            }
            Console.WriteLine();
        }
        Console.WriteLine("**************************");

        //loops q10:Pattern with Gaps
        for (int i = 1; i <= n; i++)
        {
            if (i == n)
            {
                for (int j = 1; j <= n + 1; j++)
                {
                    Console.Write("1");
                }
            }
            else
            {
                Console.Write("1");

                for (int s = 1; s <= i - 1; s++)
                {
                    Console.Write(" ");
                }

                Console.Write("1");
            }


            Console.WriteLine();
        }
        Console.WriteLine("********************************arrays*********************************************");

        //q1
        int[] arr = { 1, 2, 1, 3, 4 };
        int count = 0;
        int[] arr2 = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++) {
            if (arr2.Contains(arr[i]))
            {
                break;

            }
            else {
                arr2[count] = arr[i];
                count++;
            }
        }
        Array.Resize(ref arr2, count);
        foreach (int n in arr2) {
            Console.Write(n);
        }

        //q2
        int[] q2arr = { 1, 2, 1, 2, 1, 2};
        int[] checkArr = new int[q2arr.Length];
        int count2 = 0;

        for (int i = 0; i < q2arr.Length; i++)
        {
            bool isDuplicate = false;
            for (int k = 0; k < count2; k++)
            {
                if (checkArr[k] == q2arr[i])
                {
                    isDuplicate = true;
                    break;
                }
            }

            if (isDuplicate)
            {
                continue;
            }
            else
            {
                checkArr[count2] = q2arr[i];
                count2++;
            }
        }

        Array.Resize(ref checkArr, count2);

        for (int i = 0; i < checkArr.Length; i++)
        {
            int[] indexes = new int[q2arr.Length];
            int indexCount = 0;
            for (int j = 0; j < q2arr.Length; j++)
            {
                if (checkArr[i] == q2arr[j])
                {
                    indexes[indexCount] = j;
                    indexCount++;
                }
            }
            bool isEqualDistance = true;
            if (indexCount >= 3)
            {
                int firstDiff = indexes[1] - indexes[0];
                for (int x = 1; x < indexCount - 1; x++)
                {
                    int currentDiff = indexes[x + 1] - indexes[x];
                    if (currentDiff != firstDiff)
                    {
                        isEqualDistance = false;
                        break;
                    }
                }
            }
            if (isEqualDistance)
            {
                Console.Write(checkArr[i] );
            }
        }
        Console.WriteLine("**************************");

         
        //q3
        int[] q3arr = { 1, 1, 2, 2, 3, 1,7,7,7 };
        Console.Write("[" + q3arr[0]);
        for (int i = 0; i < q3arr.Length - 1; i++)
        {
            if (q3arr[i] == q3arr[i + 1])
            {
                Console.Write("," + q3arr[i + 1]);
            }
            else
            {
                Console.Write("] [" + q3arr[i + 1]);
            }
        }
        Console.Write("]");
        
        Console.WriteLine("**q4************************");
        //q4
        int[] arrq4 = { 1, 3, 2, 4 };
        int[] sorted = new int[arrq4.Length];
        Array.Copy(arrq4, sorted, arrq4.Length);
        Array.Sort(sorted);

        bool canBeSorted = false;

        for (int i = 0; i < arrq4.Length - 1; i++)
        {
            for (int j = i + 1; j < arrq4.Length; j++)
            {
                int[] temp = new int[arrq4.Length];
                Array.Copy(arrq4, temp, arrq4.Length);

                int swapTemp = temp[i];
                temp[i] = temp[j];
                temp[j] = swapTemp;

                bool isSorted = true;
                for (int k = 0; k < arrq4.Length; k++)
                {
                    if (temp[k] != sorted[k])
                    {
                        isSorted = false;
                        break;
                    }
                }

                if (isSorted)
                {
                    canBeSorted = true;
                    break;
                }
            }
            if (canBeSorted) break;
        }

        if (canBeSorted)
        {
            Console.WriteLine("Yes");
        }
        else
        {
            Console.WriteLine("No");
        }


        
        Console.WriteLine("**q5************************");
        //q5
        int[] arrq5 = {1,2,2,3,1,2};
     
        int longestSubarray = 0;

        for (int i = 0; i < arrq5.Length; i++) { 
            int min = arrq5[0];
            int max = arrq5[1];
            for (int j = i; j < arrq5.Length; j++) {
                if (arrq5[j] > max) { 
                    max= arrq5[j];
                }
                if (arrq5[j] < min)
                {
                    min= arrq5[j];
                }
                if (max - min <= 1)
                {
                    if (j - i + 1 > longestSubarray)
                    {
                        longestSubarray = j-i+1;
                    }
                }
                
            
            }
        }
        Console.WriteLine(longestSubarray);
        

        Console.WriteLine("**q6************************");
        //q6
        int[] q6arr = { 1, 2, 3, 2, 4 };

        int minWindowSize = q6arr.Length + 1;
        int startIndex = -1;
        int endIndex = -1;

        for (int i = 0; i < q6arr.Length - 1; i++)
        {
            for (int j = i + 1; j < q6arr.Length; j++)
            {
                if (q6arr[i] == q6arr[j])
                {
                    int currentWindowSize = j - i + 1;

                    if (currentWindowSize < minWindowSize)
                    {
                        minWindowSize = currentWindowSize;
                        startIndex = i;
                        endIndex = j;
                    }
                    break;
                }
            }
        }

        if (startIndex != -1)
        {
            Console.Write("[");
            for (int k = startIndex; k <= endIndex; k++)
            {
                Console.Write(q6arr[k] + (k < endIndex ? "," : ""));
            }
            Console.WriteLine("] ");
        }        

        Console.WriteLine("**q7************************");
        //q7
        int[] q7arr = { 5, 7, 10 };
        int[] q7newArr = new int[q7arr.Length];

        q7newArr[0] = q7arr[0];

        for (int i = 1; i < q7arr.Length; i++)
        {
            q7newArr[i] = q7arr[i] - q7arr[i - 1];
        }

        Console.Write("[");
        for (int k = 0; k < q7newArr.Length; k++)
        {
            Console.Write(q7newArr[k] + (k < q7newArr.Length - 1 ? " ," : ""));


        }
        Console.WriteLine("]");
        

        Console.WriteLine("**q8************************");
        //q8
        int[] q8arr = { 1, -2, 3, -4, 5 };

        int[] pos = new int[q8arr.Length];
        int[] neg = new int[q8arr.Length];
        int posCount = 0;
        int negCount = 0;

        for (int i = 0; i < q8arr.Length; i++)
        {
            if (q8arr[i] >= 0)
            {
                pos[posCount] = q8arr[i];
                posCount++;
            }
            else
            {
                neg[negCount] = q8arr[i];
                negCount++;
            }
        }

        int[] q8result = new int[q8arr.Length];
        int pIndex = 0;
        int nIndex = 0;
        int resIndex = 0;

        while (pIndex < posCount && nIndex < negCount)
        {
            q8result[resIndex++] = pos[pIndex++];
            q8result[resIndex++] = neg[nIndex++];
        }

        while (pIndex < posCount)
        {
            q8result[resIndex++] = pos[pIndex++];
        }

        while (nIndex < negCount)
        {
            q8result[resIndex++] = neg[nIndex++];
        }

        Console.Write("[");
        for (int k = 0; k < q8result.Length; k++)
        {
            Console.Write(q8result[k] + (k < q8result.Length - 1 ? " ," : ""));
        }
        Console.WriteLine("]");
        

        Console.WriteLine("**q9************************");
        //q9
        int[] q9arr = { 1, 2, 3, 3 };

        int totalSum = 0;
        for (int i = 0; i < q9arr.Length; i++)
        {
            totalSum += q9arr[i];
        }

        int prefixSum = 0;
        int balanceIndex = -1;

        for (int i = 0; i < q9arr.Length; i++)
        {
            int suffixSum = totalSum - prefixSum - q9arr[i];

            if (prefixSum == suffixSum)
            {
                balanceIndex = i;
                break;
            }

            prefixSum += q9arr[i];
        }

        Console.WriteLine(balanceIndex);
        

        Console.WriteLine("**q10************************");
        //q10
        int[] q10arr = { 3, 1, 2, 5, 4, 6 };

        int[] lis = new int[q10arr.Length];

        for (int i = 0; i < q10arr.Length; i++)
        {
            lis[i] = 1;
        }

        for (int i = 1; i < q10arr.Length; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (q10arr[i] > q10arr[j] && lis[i] < lis[j] + 1)
                {
                    lis[i] = lis[j] + 1;
                }
            }
        }

        int maxLength = 0;
        for (int i = 0; i < lis.Length; i++)
        {
            if (lis[i] > maxLength)
            {
                maxLength = lis[i];
            }
        }

        Console.WriteLine(maxLength);

        Console.WriteLine("********************************string  *********************************************");
        //q1
        string strq1 = "aAbBcC";

        for (int i = 0; i < strq1.Length; i++)
        {
            if (char.ToLower(strq1[i]) == char.ToLower(strq1[i + 1]) && strq1[i] != strq1[i + 1])
            {
                strq1 = strq1.Remove(i, 2);
                i = Math.Max(-1, i - 2);
            }
        }

        Console.WriteLine("\"" + strq1 + "\"");

        Console.WriteLine("**q2************************");
        //q2
        string strq2 = "banana";
        string strq2Result = "";

        for (int i = 0; i < strq2.Length; i++)
        {
            bool alreadyChecked = false;
            for (int k = 0; k < i; k++)
            {
                if (strq2[k] == strq2[i])
                {
                    alreadyChecked = true;
                    break;
                }
            }

            if (alreadyChecked)
            {
                continue;
            }

            int count = 0;
            for (int j = 0; j < strq2.Length; j++)
            {
                if (strq2[j] == strq2[i])
                {
                    count++;
                }
            }

            strq2Result += strq2[i] + count.ToString();



        }

        Console.WriteLine(strq2Result);
     



















    }
}