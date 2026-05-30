public class Solution {
    public bool IsAnagram(string s, string t) {
Dictionary<char, int> charFrequency1 = new Dictionary<char, int>();
            foreach (char ch in s)
            {
                int current;
                charFrequency1.TryGetValue(ch, out current);
                if (current > 0)
                {
                    charFrequency1[ch] = current + 1;
                }
                else
                {
                    charFrequency1.Add(ch, 1);
                }

            }
            Dictionary<char, int> charFrequency2 = new Dictionary<char, int>();
            

            foreach (char ch in t)
            {
                int current;
                charFrequency2.TryGetValue(ch, out current);
                if (current > 0)
                {
                    charFrequency2[ch] = current + 1;
                }
                else
                {
                    charFrequency2.Add(ch, 1);
                }

            }
            var keys1 = charFrequency1.Keys.ToArray();
            var keys2 = charFrequency2.Keys.ToArray();
            Array.Sort(keys1);
            Array.Sort(keys2);
            String str1 = new string(keys1);
            String str2 = new string(keys2);
            if (!str1.Equals(str2))
            {
                return false;
            }
            //checking equality
            foreach(char key in charFrequency1.Keys)
            {
                if(charFrequency2.ContainsKey(key) && charFrequency1[key] == charFrequency2[key])
                {
                    continue;
                }
                return false;
            }

            return true;
    }
}
