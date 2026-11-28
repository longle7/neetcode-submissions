public class Solution {
    public int NumRescueBoats(int[] people, int limit) {
        int left = 0;
        int right = people.Length - 1;
        int boats = 0;

        Array.Sort(people);

        while (left <= right)
        {
            int curWeight = people[left] + people[right];

            if (curWeight <= limit) left++;
            
            boats++;
            right--;
        }

        return boats;
    }
}