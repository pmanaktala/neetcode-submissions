public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++){
            map[nums[i]] = i;
        }

        for(int i = 0; i < nums.Length; i++){
            int valueToFind = target - nums[i];

            if(map.ContainsKey(valueToFind) && map[valueToFind]!= i){
                return new int[]{i, map[valueToFind]};
            }
        }

        return new int[0];
    }
}
