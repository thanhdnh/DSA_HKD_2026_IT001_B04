class Program
{
    static int SeqSearch(int[] arr, int value)
    {
        int i = 0;
        while (arr[i]!=value)
            i++;
        return i;
    }
    static int RecuSearch(int[] arr, int from, int value)
    {
        if(arr[from]==value)
            return from;
        else
            return RecuSearch(arr, from+1, value);
    }
    //Bài 1. Cài RecuSearch2(Array arr, int value)
    static int SentSearch(int[] arr, int value)
    {
        int temp = arr[arr.Length-1];
        arr[arr.Length-1] = value;

        int found = SeqSearch(arr, value);

        arr[arr.Length-1] = temp;

        if(found<arr.Length-1)
            return found;
        else
        {
            if(arr[arr.Length-1]==value)
                return found;
            else
                return -1;
        }
    }
    static int BinSearch(int[] arr, int value)
    {
        int left = 0, right = arr.Length-1;

        while(left<=right){
            int mid = (left+right)/2;
            if(value==arr[mid])
                return mid;
            else if(value>arr[mid])
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1;
    }
    //Bài 2. Cài đặt BinSearchRecu(int[] arr, int from, int value)
    //Bài 3. Cài đặt BinSearchRecu2(Array arr, int value)
    static void Main(string[] args)
    {
        int[] arr = new int[5]{2, 4, 3, 7, 9};
        int value = 3;
        int found_seqsearch = SeqSearch(arr, value);
        int found_recusearch = RecuSearch(arr, 0, value);

        int value2 = 10;
        int found_sentsearch = SentSearch(arr, value2);
        Console.WriteLine($"{found_seqsearch}, {found_recusearch}, {found_sentsearch}");

        int[] sarr = new int[]{1, 3, 4, 7, 9};
        int value3 = 7;
        int found_binsearch = BinSearch(sarr, value3);
        Console.WriteLine($"{found_binsearch}");
    }
}