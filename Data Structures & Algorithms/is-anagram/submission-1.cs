public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length){
            return false;
        }

        string sortedS = String.Concat(s.OrderBy(c => c));
        string sortedT = String.Concat(t.OrderBy(c => c));

        if(sortedS == sortedT){
            return true;
        }
        return false;
    }
}
