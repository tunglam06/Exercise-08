using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== MENU STRING EXERCISES (1 → 68) ===");
            for (int i = 1; i <= 68; i++) Console.WriteLine($"{i}. Bài {i}");
            Console.WriteLine("99. Chạy tất cả (lần lượt)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn (số): ");
            if (!int.TryParse(Console.ReadLine(), out int choice)) { Console.WriteLine("Nhập số hợp lệ."); continue; }
            if (choice == 0) break;
            Console.WriteLine();

            if (choice == 99)
            {
                for (int i = 1; i <= 68; i++) { CallExercise(i); Pause(); }
            }
            else CallExercise(choice);

            Console.WriteLine("\nNhấn Enter để về menu...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    static void CallExercise(int n)
    {
        try
        {
            var method = typeof(Program).GetMethod($"Ex{n}", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            if (method != null) method.Invoke(null, null);
            else Console.WriteLine($"Bài {n}: Chưa implement.");
        }
        catch (Exception ex) { Console.WriteLine($"Lỗi khi chạy bài {n}: {ex.Message}"); }
    }

    static void Pause() { Console.WriteLine("\n--- Nhấn Enter để tiếp ---"); Console.ReadLine(); }

    // ============= Helpers =============
    static string ReadLinePrompt(string p = "")
    {
        if (!string.IsNullOrEmpty(p)) Console.Write(p);
        return Console.ReadLine() ?? "";
    }

    static int ReadIntPrompt(string p = "")
    {
        while (true)
        {
            string s = ReadLinePrompt(p);
            if (int.TryParse(s, out int x)) return x;
            Console.Write("Nhập số hợp lệ: ");
        }
    }

    static void PrintHeader(int n, string title)
    {
        Console.WriteLine($"=== Bài {n}: {title} ===");
    }

    // ============= Exercises =============
    // 1
    static void Ex1()
    {
        PrintHeader(1, "Nhập 1 chuỗi và in ra");
        string s = ReadLinePrompt("Input the string: ");
        Console.WriteLine("\nThe string you entered is : " + s);
    }

    // 2
    static void Ex2()
    {
        PrintHeader(2, "Đếm độ dài chuỗi không dùng hàm thư viện");
        string s = ReadLinePrompt("Input the string: ");
        int len = 0;
        foreach (char c in s) len++;
        Console.WriteLine($"\nLength of the string is : {len}");
    }

    // 3
    static void Ex3()
    {
        PrintHeader(3, "Tách từng kí tự");
        string s = ReadLinePrompt("Input the string: ");
        Console.WriteLine("\nThe characters of the string are :");
        foreach (char c in s) Console.Write(c + "  ");
        Console.WriteLine();
    }

    // 4
    static void Ex4()
    {
        PrintHeader(4, "In kí tự ngược lại");
        string s = ReadLinePrompt("Input the string: ");
        Console.WriteLine("\nThe characters of the string in reverse are :");
        for (int i = s.Length - 1; i >= 0; i--) Console.Write(s[i] + "  ");
        Console.WriteLine();
    }

    // 5
    static void Ex5()
    {
        PrintHeader(5, "Đếm số từ");
        string s = ReadLinePrompt("Input the string: ");
        var words = s.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"\nTotal number of words in the string is : {words.Length}");
    }

    // 6
    static void Ex6()
    {
        PrintHeader(6, "So sánh hai chuỗi không dùng hàm so sánh sẵn");
        string a = ReadLinePrompt("Input the 1st string: ");
        string b = ReadLinePrompt("Input the 2nd string: ");
        int la = 0, lb = 0;
        foreach (var c in a) la++;
        foreach (var c in b) lb++;
        if (la == lb)
        {
            Console.WriteLine("The length of both strings are equal and");
            bool eq = true;
            if (la != lb) eq = false;
            else
            {
                for (int i = 0; i < la; i++)
                    if (a[i] != b[i]) { eq = false; break; }
            }
            if (eq) Console.WriteLine("also, both strings are equal.");
            else Console.WriteLine("but values differ.");
        }
        else Console.WriteLine("Lengths are different.");
    }

    // 7
    static void Ex7()
    {
        PrintHeader(7, "Đếm chữ, chữ số, kí tự đặc biệt");
        string s = ReadLinePrompt("Input the string: ");
        int alph = 0, dig = 0, sp = 0;
        foreach (char c in s)
        {
            if (char.IsLetter(c)) alph++;
            else if (char.IsDigit(c)) dig++;
            else if (!char.IsWhiteSpace(c)) sp++;
        }
        Console.WriteLine($"\nNumber of Alphabets in the string is : {alph}");
        Console.WriteLine($"Number of Digits in the string is : {dig}");
        Console.WriteLine($"Number of Special characters in the string is : {sp}");
    }

    // 8
    static void Ex8()
    {
        PrintHeader(8, "Copy string");
        string s = ReadLinePrompt("Input the string: ");
        string t = string.Copy(s);
        Console.WriteLine($"\nThe First string is : {s}\n\nThe Second string is : {t}\n\nNumber of characters copied : {s.Length}");
    }

    // 9
    static void Ex9()
    {
        PrintHeader(9, "Đếm nguyên âm & phụ âm");
        string s = ReadLinePrompt("Input the string: ");
        int vowels = 0, consonants = 0;
        foreach (char c in s)
        {
            if (char.IsLetter(c))
            {
                char l = char.ToLower(c);
                if ("aeiou".Contains(l)) vowels++;
                else consonants++;
            }
        }
        Console.WriteLine($"\nThe total number of vowel in the string is : {vowels}");
        Console.WriteLine($"The total number of consonant in the string is : {consonants}");
    }

    // 10
    static void Ex10()
    {
        PrintHeader(10, "Ký tự xuất hiện nhiều nhất");
        string s = ReadLinePrompt("Input the string: ");
        var dict = new Dictionary<char, int>();
        foreach (char c in s)
        {
            if (char.IsWhiteSpace(c)) continue;
            if (!dict.ContainsKey(c)) dict[c] = 0;
            dict[c]++;
        }
        if (dict.Count == 0) { Console.WriteLine("Empty."); return; }
        int max = dict.Values.Max();
        var keys = dict.Where(kv => kv.Value == max).Select(kv => kv.Key);
        Console.WriteLine($"\nThe Highest frequency character(s): {string.Join(", ", keys)} appears number of times : {max}");
    }

    // 11
    static void Ex11()
    {
        PrintHeader(11, "Sắp xếp ký tự của chuỗi tăng dần");
        string s = ReadLinePrompt("Input the string: ");
        var arr = s.Where(ch => !char.IsWhiteSpace(ch)).OrderBy(ch => ch).ToArray();
        Console.WriteLine("\nAfter sorting the string appears like :");
        Console.WriteLine(string.Join(" ", arr));
    }

    // 12
    static void Ex12()
    {
        PrintHeader(12, "Sắp xếp mảng chuỗi (bubble sort)");
        int n = ReadIntPrompt("Input number of strings: ");
        string[] a = new string[n];
        Console.WriteLine("Input strings:");
        for (int i = 0; i < n; i++) a[i] = ReadLinePrompt("");
        // bubble
        for (int i = 0; i < n - 1; i++)
            for (int j = 0; j < n - 1 - i; j++)
                if (string.Compare(a[j], a[j + 1]) > 0)
                {
                    var tmp = a[j]; a[j] = a[j + 1]; a[j + 1] = tmp;
                }
        Console.WriteLine("\nAfter sorting the array appears like :");
        foreach (var x in a) Console.WriteLine(x);
    }

    // 13
    static void Ex13()
    {
        PrintHeader(13, "Trích substring không dùng thư viện");
        string s = ReadLinePrompt("Input the string: ");
        int pos = ReadIntPrompt("Input the position to start extraction (0-based): ");
        int len = ReadIntPrompt("Input the length of substring: ");
        if (pos < 0 || pos >= s.Length) { Console.WriteLine("Pos out of range."); return; }
        StringBuilder sb = new StringBuilder();
        for (int i = pos; i < pos + len && i < s.Length; i++) sb.Append(s[i]);
        Console.WriteLine($"\nThe substring retrieve from the string is : {sb.ToString()}");
    }

    // 14
    static void Ex14()
    {
        PrintHeader(14, "Kiểm tra substring có xuất hiện");
        string s = ReadLinePrompt("Input the string: ");
        string sub = ReadLinePrompt("Input the substring to search: ");
        bool exists = s.IndexOf(sub, StringComparison.CurrentCulture) >= 0;
        Console.WriteLine(exists ? "\nThe substring exists in the string" : "\nNot found.");
    }

    // 15
    static void Ex15()
    {
        PrintHeader(15, "Đổi chữ hoa↔thường");
        string s = ReadLinePrompt("Input the string: ");
        StringBuilder sb = new StringBuilder();
        foreach (char c in s)
        {
            if (char.IsUpper(c)) sb.Append(char.ToLower(c));
            else if (char.IsLower(c)) sb.Append(char.ToUpper(c));
            else sb.Append(c);
        }
        Console.WriteLine($"\nAfter conversion, the string is : {sb.ToString()}");
    }

    // 16
    static void Ex16()
    {
        PrintHeader(16, "Kiểm tra username/password (ví dụ: hardcoded)");
        string user = ReadLinePrompt("Input a username: ");
        string pass = ReadLinePrompt("Input a password: ");
        // Simple demo: if user=="abcd" && pass=="1234" => success
        if (user == "abcd" && pass == "1234") Console.WriteLine("\nPassword entered successfully!");
        else Console.WriteLine("\nInvalid credentials (demo).");
    }

    // 17
    static void Ex17()
    {
        PrintHeader(17, "Tìm vị trí substring");
        string s = ReadLinePrompt("Input a String: ");
        string sub = ReadLinePrompt("Input a substring to be found in the string: ");
        int pos = s.IndexOf(sub, StringComparison.CurrentCulture);
        if (pos >= 0) Console.WriteLine($"\nFound '{sub}' in '{s}' at position {pos + 1}");
        else Console.WriteLine("Not found.");
    }

    // 18
    static void Ex18()
    {
        PrintHeader(18, "Kiểm tra ký tự có phải alphabet và là upper/lower");
        string t = ReadLinePrompt("Input a character: ");
        if (string.IsNullOrEmpty(t)) { Console.WriteLine("No input."); return; }
        char c = t[0];
        if (!char.IsLetter(c)) { Console.WriteLine("The character is not an alphabet."); return; }
        Console.WriteLine(char.IsUpper(c) ? "The character is uppercase." : "The character is lowercase.");
    }

    // 19
    static void Ex19()
    {
        PrintHeader(19, "Đếm số lần substring xuất hiện");
        string s = ReadLinePrompt("Input the original string: ");
        string sub = ReadLinePrompt("Input the string to be searched for: ");
        int count = 0;
        int idx = 0;
        while ((idx = s.IndexOf(sub, idx, StringComparison.CurrentCulture)) != -1)
        {
            count++; idx = idx + sub.Length;
        }
        Console.WriteLine($"\nThe string '{sub}' occurs {count} times");
    }

    // 20
    static void Ex20()
    {
        PrintHeader(20, "Chèn substring trước occurrence đầu tiên");
        string s = ReadLinePrompt("Input the original string: ");
        string find = ReadLinePrompt("Input the string to be searched for: ");
        string ins = ReadLinePrompt("Input the string to be inserted: ");
        int idx = s.IndexOf(find, StringComparison.CurrentCulture);
        if (idx == -1) Console.WriteLine("\nNot found.");
        else
        {
            string res = s.Substring(0, idx) + ins + s.Substring(idx);
            Console.WriteLine($"\nThe modified string is : {res}");
        }
    }

    // 21 (simplified comparision of substrings)
    static void Ex21()
    {
        PrintHeader(21, "So sánh hai substrings (less/greater/equal)");
        string s1 = "computer", s2 = "system";
        string sub1 = s1.Substring(2, 2); // "mp"
        string sub2 = s2.Substring(0, 2); // "sy"
        int cmp = string.Compare(sub1, sub2, StringComparison.CurrentCulture);
        string rel = cmp < 0 ? "less than" : cmp > 0 ? "greater than" : "equal to";
        Console.WriteLine($"\nstr1 = '{s1}', str2 = '{s2}'");
        Console.WriteLine($"Substring '{sub1}' in '{s1}' is {rel} substring '{sub2}' in '{s2}'.");
    }

    // 22 simplified
    static void Ex22()
    {
        PrintHeader(22, "Compare substrings ignore/consider case");
        string s1 = "COMPUTER", s2 = "computer";
        string sub1 = s1.Substring(2, 2), sub2 = s2.Substring(2, 2); // "MP"/"mp"
        Console.WriteLine($"str1 = '{s1}', str2 = '{s2}'\n");
        Console.WriteLine("Ignore case:");
        Console.WriteLine(string.Compare(sub1, sub2, true, CultureInfo.CurrentCulture) == 0
            ? $"Substring '{sub1}' in '{s1}' is equal to substring '{sub2}' in '{s2}'."
            : "Not equal");
        Console.WriteLine("\nHonor case:");
        Console.WriteLine(string.Compare(sub1, sub2, false, CultureInfo.CurrentCulture) > 0
            ? $"Substring '{sub1}' in '{s1}' is greater than substring '{sub2}' in '{s2}'."
            : "Not greater");
    }

    // 23 (use culture)
    static void Ex23()
    {
        PrintHeader(23, "Compare with cultures (Turkish vs Invariant) ignore case example");
        string s1 = "COMPUTER", s2 = "computer";
        string sub1 = s1.Substring(2, 2), sub2 = s2.Substring(2, 2); // "MP"/"mp"
        Console.WriteLine($"str1 = '{s1}', str2 = '{s2}'\n");
        Console.WriteLine("Ignore case, Turkish culture:");
        Console.WriteLine(string.Equals(sub1, sub2, StringComparison.Create(CultureInfo.GetCultureInfo("tr-TR"), true)) ? "equal" : "not equal");
        Console.WriteLine("\nIgnore case, invariant culture:");
        Console.WriteLine(string.Equals(sub1, sub2, StringComparison.OrdinalIgnoreCase) ? "equal" : "not equal");
    }

    // 24 compare last names
    static void Ex24()
    {
        PrintHeader(24, "So sánh họ và sắp theo thứ tự ABC (ví dụ 2 người)");
        var names = new List<string> { "Michel Jhonson", "John Peterson" };
        var sorted = names.OrderBy(n => n.Split(' ').Last()).ToList();
        Console.WriteLine("Sorted alphabetically by last name:\n");
        foreach (var n in sorted) Console.WriteLine(n);
    }

    // 25: simplified multiple comparisons demonstration
    static void Ex25()
    {
        PrintHeader(25, "So sánh theo các StringComparison (demo)");
        string a = "encyclopedia", b = "encyclopedia";
        Console.WriteLine($"Comparisons for '{a}' and '{b}':");
        Console.WriteLine($"Case (CurrentCulture): {string.Equals(a, b, StringComparison.CurrentCulture)}");
        Console.WriteLine($"CaseIgnore (CurrentCultureIgnoreCase): {string.Equals(a, b, StringComparison.CurrentCultureIgnoreCase)}");
        Console.WriteLine($"InvariantCulture: {string.Equals(a, b, StringComparison.InvariantCulture)}");
        Console.WriteLine($"OrdinalIgnoreCase: {string.Equals(a, b, StringComparison.OrdinalIgnoreCase)}");
    }

    // 26
    static void Ex26()
    {
        PrintHeader(26, "Compare using ToUpper/ToLower equivalence");
        string s1 = "QRS", s2 = "qrs";
        bool eqUpper = s1.ToUpper() == s2.ToUpper();
        bool eqIgnore = string.Equals(s1, s2, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Comparing '{s1}' and '{s2}':");
        Console.WriteLine($"The Strings are equal when capitalized? {eqUpper}");
        Console.WriteLine($"The Strings are equal when case is ignored? {eqIgnore}");
    }

    // 27 culture affects comparisons (demo)
    static void Ex27()
    {
        PrintHeader(27, "Culture affects comparisons (cs-CZ example simplified)");
        var en = CultureInfo.GetCultureInfo("en-US");
        var cz = CultureInfo.GetCultureInfo("cs-CZ");
        Console.WriteLine("For en-US: change < dollar ? " + (string.Compare("change", "dollar", false, en) < 0));
        Console.WriteLine("For cs-CZ: change > dollar ? " + (string.Compare("change", "dollar", false, cz) > 0));
    }

    // 28 three different comparisons
    static void Ex28()
    {
        PrintHeader(28, "Three ways produce different results (sister/Sister)");
        string a = "sister", b = "Sister";
        Console.WriteLine(string.Compare(a, b, CultureInfo.GetCultureInfo("en-US"), CompareOptions.None) < 0 ? "'sister' comes before 'Sister'." : "");
        Console.WriteLine(string.Compare(a, b, StringComparison.CurrentCultureIgnoreCase) == 0 ? "'sister' is the same as 'Sister'." : "");
        Console.WriteLine(string.CompareOrdinal(a, b) > 0 ? "'sister' comes after 'Sister'." : "");
    }

    // 29 compare three versions of 'I' (simplified)
    static void Ex29()
    {
        PrintHeader(29, "Compare three 'I' versions (demo)");
        Console.WriteLine("Compare three versions of the letter I using different values of StringComparison.");
        Console.WriteLine($"Current culture: {CultureInfo.CurrentCulture.Name}");
        // For brevity, show sample comparisons:
        char a = '\u0069'; // i
        char dotless = '\u0131'; // dotless i
        char A = 'I';
        Console.WriteLine($"i vs dotless i: {string.Compare(a.ToString(), dotless.ToString(), CultureInfo.CurrentCulture, CompareOptions.None)}");
        Console.WriteLine($"i vs I: {string.Compare(a.ToString(), A.ToString(), CultureInfo.CurrentCulture, CompareOptions.None)}");
    }

    // 30 ordinal vs linguistic example
    static void Ex30()
    {
        PrintHeader(30, "CompareOrdinal vs Compare");
        char y = "xyz"[1], Y = "XYZ"[1];
        Console.WriteLine($"CompareOrdinal: {(y > Y ? "'y' is greater than 'Y'" : "'y' is not greater than 'Y'")}");
        Console.WriteLine($"Compare (culture): {(string.Compare(y.ToString(), Y.ToString(), false, CultureInfo.CurrentCulture) < 0 ? "'y' is less than 'Y'" : "'y' is not less than Y'")}");
    }

    // 31 ordinal comparison of strings
    static void Ex31()
    {
        PrintHeader(31, "Ordinal comparison of two strings");
        string s1 = "JAVA", s2 = "python";
        Console.WriteLine($"String '{s1}' is {(string.CompareOrdinal(s1, s2) < 0 ? "less than" : "not less than")} String '{s2}'.");
    }

    // 32 compare with set (simplified)
    static void Ex32()
    {
        PrintHeader(32, "Compare a string with a set of strings (demo)");
        string target = "some text";
        object[] items = { "TestClass", 123, "some text", "Some Text" };
        foreach (var item in items)
        {
            Console.WriteLine($"Comparing '{target}' with '{item}': {Comparer(target, item)}");
        }
    }

    static int Comparer(string a, object b)
    {
        if (!(b is string bs)) return -1; // simplified: non-string -> -1
        return string.Compare(a, bs, StringComparison.CurrentCulture);
    }

    // 33 compare current instance with another (demo)
    static void Ex33()
    {
        PrintHeader(33, "Compare current string instance with another (demo)");
        string a = "apple", b = "banana";
        int r = string.Compare(a, b, StringComparison.CurrentCulture);
        Console.WriteLine(r == 0 ? "same position" : r > 0 ? "first follows second" : "first precedes second");
    }

    // 34 concatenate objects (demo)
    static void Ex34()
    {
        PrintHeader(34, "Concatenate objects & search demo");
        string target = "Å";
        string text = "abcЙ ࠉ";
        Console.WriteLine($"Search for the target string \"{target}\" in the string \"{text}\".");
        Console.WriteLine("Using en-GB culture (case sensitive):");
        Console.WriteLine($"EndsWith: {text.EndsWith(target, StringComparison.Create(CultureInfo.GetCultureInfo("en-GB"), false))}");
    }

    // 35 concat variable params demo
    static void Ex35()
    {
        PrintHeader(35, "Concatenate variable parameters (demo)");
        string[] samples = { "abcd", "efgh", "ijkl", "mnop" };
        foreach (var s in samples)
        {
            Console.WriteLine($"{s} --> {new string(s.Reverse().ToArray())}");
        }
    }

    // 36 concat three strings demo
    static void Ex36()
    {
        PrintHeader(36, "Concatenate three strings");
        string a = "Don't count your chickens, ", b = "before the eggs, ", c = "have hatched.";
        Console.WriteLine(a + b + c);
    }

    // 37 concat array values
    static void Ex37()
    {
        PrintHeader(37, "Concatenate string array values");
        string[] arr = { "hello", "welcome", "to", "C#", "Sharp", "create", "Windows", "client", "applications" };
        Console.WriteLine(string.Join(" ", arr));
    }

    // 38 substring 'birds' demo
    static void Ex38()
    {
        PrintHeader(38, "Kiểm tra 'birds' là substring");
        string text = "Kill two birds with one stone";
        string target = "birds";
        bool present = text.Contains(target);
        Console.WriteLine($"'{target}' is in the string '{text}': {present}");
        if (present) Console.WriteLine($"'{target}' begins at character position {text.IndexOf(target) + 1}");
    }

    // 39 copy and reference demo
    static void Ex39()
    {
        PrintHeader(39, "Demo Copy vs assign (reference/values)");
        string s1 = "JAVA";
        string s2 = "Python";
        Console.WriteLine($"s1 = '{s1}'\ns2 = '{s2}'");
        s2 = string.Copy(s1);
        Console.WriteLine($"\nAfter Copy: s1 = '{s1}', s2 = '{s2}' (values equal, reference may differ)");
    }

    // 40 CopyTo demo
    static void Ex40()
    {
        PrintHeader(40, "Demo CopyTo");
        string s = "w3resource CSharp Tutoral";
        char[] arr = new char[s.Length + 6];
        s.CopyTo(0, arr, 0, s.Length);
        Console.WriteLine(new string(arr).TrimEnd('\0'));
    }

    // 41 ends with period
    static void Ex41()
    {
        PrintHeader(41, "Kiểm tra chuỗi kết thúc bằng '.'");
        string[] arr = { "Actions speak louder than words", "Hello!", "Python.", "PHP.", "random" };
        foreach (var t in arr)
            Console.WriteLine($"'{t}' ends in a period: {t.EndsWith(".")}");
    }

    // 42 ends with (culture demo)
    static void Ex42()
    {
        PrintHeader(42, "Check ends with under cultures (demo)");
        string target = "Å"; string text = "abcЙ ࠉ";
        var cultures = new[] { "en-GB", "en-AU" };
        foreach (var c in cultures)
        {
            var ci = CultureInfo.GetCultureInfo(c);
            Console.WriteLine($"\nUsing the {c} culture:");
            Console.WriteLine($"Case sensitive: {text.EndsWith(target, false, ci)}");
            Console.WriteLine($"Case insensitive: {text.EndsWith(target, true, ci)}");
        }
    }

    // 43 ends with using different StringComparison (demo)
    static void Ex43()
    {
        PrintHeader(43, "Determine whether a string ends with another string (different comparisons)");
        string s = "xyzPQR", t = "PQR";
        Console.WriteLine($"StringComparison.CurrentCulture: \"{s}\" ends with \"{t}\": {s.EndsWith(t, StringComparison.CurrentCulture)}");
        Console.WriteLine($"StringComparison.Ordinal: {s.EndsWith(t, StringComparison.Ordinal)}");
    }

    // 44 longest palindromic substring (center expand)
    static void Ex44()
    {
        PrintHeader(44, "Longest palindromic substring");
        string s = ReadLinePrompt("Input the string: ");
        if (string.IsNullOrEmpty(s)) { Console.WriteLine("Empty"); return; }
        int start = 0, maxLen = 1;
        for (int i = 0; i < s.Length; i++)
        {
            // odd
            Expand(s, i, i, ref start, ref maxLen);
            // even
            Expand(s, i, i + 1, ref start, ref maxLen);
        }
        Console.WriteLine($"\nLongest palindromic substring: {s.Substring(start, maxLen)}");
    }
    static void Expand(string s, int l, int r, ref int start, ref int maxLen)
    {
        while (l >= 0 && r < s.Length && s[l] == s[r]) { l--; r++; }
        int len = r - l - 1;
        if (len > maxLen) { maxLen = len; start = l + 1; }
    }

    // 45 reverse string to uppercase
    static void Ex45()
    {
        PrintHeader(45, "Reverse and uppercase");
        string s = ReadLinePrompt("Original string: ");
        var rev = new string(s.Reverse().ToArray()).ToUpper();
        Console.WriteLine($"\nSaid string in uppercase: {rev}");
    }

    // 46 remove duplicate characters (preserve order of first occurrence)
    static void Ex46()
    {
        PrintHeader(46, "Remove duplicate characters");
        string s = ReadLinePrompt("Original string: ");
        var seen = new HashSet<char>();
        var sb = new StringBuilder();
        foreach (char c in s)
        {
            if (!seen.Contains(c)) { seen.Add(c); sb.Append(c); }
        }
        Console.WriteLine($"\nAfter removing duplicates characters: {sb.ToString()}");
    }

    // 47 length of longest substring without repeating characters (sliding window)
    static void Ex47()
    {
        PrintHeader(47, "Length of longest substring without repeating chars");
        string s = ReadLinePrompt("Original string: ");
        var dict = new Dictionary<char, int>();
        int l = 0, best = 0;
        for (int r = 0; r < s.Length; r++)
        {
            if (dict.ContainsKey(s[r])) l = Math.Max(l, dict[s[r]] + 1);
            dict[s[r]] = r;
            best = Math.Max(best, r - l + 1);
        }
        Console.WriteLine($"\nLength = {best}");
    }

    // 48 reverse case
    static void Ex48()
    {
        PrintHeader(48, "Reverse case of all characters");
        string s = ReadLinePrompt("Original string: ");
        var sb = new StringBuilder();
        foreach (char c in s)
        {
            if (char.IsUpper(c)) sb.Append(char.ToLower(c));
            else if (char.IsLower(c)) sb.Append(char.ToUpper(c));
            else sb.Append(c);
        }
        Console.WriteLine($"\nAfter reversing the case: {sb}");
    }

    // 49 middle character(s)
    static void Ex49()
    {
        PrintHeader(49, "Middle character(s)");
        string s = ReadLinePrompt("Original string: ");
        if (s.Length % 2 == 1) Console.WriteLine($"\nMiddle character(s): {s[s.Length / 2]}");
        else Console.WriteLine($"\nMiddle character(s): {s.Substring(s.Length / 2 - 1, 2)}");
    }

    // 50 max/min from space-separated numbers
    static void Ex50()
    {
        PrintHeader(50, "Max & Min from space-separated numbers");
        string s = ReadLinePrompt("Original string of numbers: ");
        var nums = s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        Console.WriteLine($"\nMaximum and minimum number: {nums.Max()}, {nums.Min()}");
    }

    // 51 isogram?
    static void Ex51()
    {
        PrintHeader(51, "Check isogram (no repeating letters)");
        string s = ReadLinePrompt("Original string: ");
        var letters = s.Where(char.IsLetter).Select(char.ToLower).ToArray();
        bool iso = letters.Distinct().Count() == letters.Length;
        Console.WriteLine($"\nCheck isograms? {iso}");
    }

    // 52 Title Case first char of each word
    static void Ex52()
    {
        PrintHeader(52, "Capitalize first char of each word");
        string s = ReadLinePrompt("Original string: ");
        var words = s.Split(' ').Select(w => w.Length > 0 ? char.ToUpper(w[0]) + w.Substring(1) : w);
        Console.WriteLine("\n" + string.Join(" ", words));
    }

    // 53 find position of specified word (1-based index among words)
    static void Ex53()
    {
        PrintHeader(53, "Position of a specified word");
        string s = ReadLinePrompt("Original string: ");
        string w = ReadLinePrompt("Word to find: ");
        var words = s.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        int pos = Array.FindIndex(words, x => string.Equals(x.Trim('.', ','), w, StringComparison.CurrentCultureIgnoreCase));
        if (pos >= 0) Console.WriteLine($"\nPosition of the word '{w}' in the said string: {pos + 1}");
        else Console.WriteLine("Not found.");
    }

    // 54 alternate case starting uppercase
    static void Ex54()
    {
        PrintHeader(54, "Alternate case of each letter; first uppercase");
        string s = ReadLinePrompt("Original string: ");
        var sb = new StringBuilder();
        bool makeUpper = true;
        foreach (char c in s)
        {
            if (char.IsLetter(c))
            {
                sb.Append(makeUpper ? char.ToUpper(c) : char.ToLower(c));
                makeUpper = !makeUpper;
            }
            else sb.Append(c);
        }
        Console.WriteLine("\n" + sb.ToString());
    }

    // 55 reverse words of even length
    static void Ex55()
    {
        PrintHeader(55, "Reverse words that have even length");
        string s = ReadLinePrompt("Original string: ");
        var words = s.Split(' ');
        for (int i = 0; i < words.Length; i++)
            if (words[i].Length % 2 == 0) words[i] = new string(words[i].Reverse().ToArray());
        Console.WriteLine("\n" + string.Join(" ", words));
    }

    // 56 longest common ending
    static void Ex56()
    {
        PrintHeader(56, "Longest common ending between two strings");
        string a = ReadLinePrompt("String 1: "), b = ReadLinePrompt("String 2: ");
        int i = a.Length - 1, j = b.Length - 1;
        var sb = new StringBuilder();
        while (i >= 0 && j >= 0 && a[i] == b[j]) { sb.Insert(0, a[i]); i--; j--; }
        Console.WriteLine($"\nCommon ending: {sb.ToString()}");
    }

    // 57 reverse words length >=3
    static void Ex57()
    {
        PrintHeader(57, "Reverse words of length >= 3 (letters & spaces only)");
        string s = ReadLinePrompt("Input: ");
        var words = s.Split(' ');
        for (int i = 0; i < words.Length; i++)
            if (words[i].Length >= 3) words[i] = new string(words[i].Reverse().ToArray());
        Console.WriteLine("\nResult: " + string.Join(" ", words));
    }

    // 58 anagram check
    static void Ex58()
    {
        PrintHeader(58, "Check anagrams");
        string a = ReadLinePrompt("First string: "), b = ReadLinePrompt("Second string: ");
        string sa = String.Concat(a.OrderBy(c => c));
        string sb = String.Concat(b.OrderBy(c => c));
        Console.WriteLine($"\nAre anagrams? {sa == sb}");
    }

    // 59 reverse integer and add
    static void Ex59()
    {
        PrintHeader(59, "Reverse positive integer and append");
        long n = ReadIntPrompt("Input number (positive): ");
        if (n < 0) { Console.WriteLine("Input a positive number."); return; }
        string rev = new string(n.ToString().Reverse().ToArray());
        Console.WriteLine($"\nResult: {n}{rev}");
    }

    // 60 count duplicate characters (case sensitive, include spaces)
    static void Ex60()
    {
        PrintHeader(60, "Count duplicate characters (case sensitive, include spaces)");
        string s = ReadLinePrompt("Input: ");
        var dict = new Dictionary<char, int>();
        foreach (char c in s)
            dict[c] = dict.ContainsKey(c) ? dict[c] + 1 : 1;
        int duplicates = dict.Values.Count(v => v > 1);
        Console.WriteLine($"\nNumber of duplicate characters: {duplicates}");
    }

    // 61 count specific string (case sensitive)
    static void Ex61()
    {
        PrintHeader(61, "Count specific substring occurrences (case sensitive)");
        string text = ReadLinePrompt("Text: ");
        string target = ReadLinePrompt("Substring to count: ");
        int cnt = 0, idx = 0;
        while ((idx = text.IndexOf(target, idx, StringComparison.Ordinal)) != -1) { cnt++; idx += target.Length; }
        Console.WriteLine($"\nCount = {cnt}");
    }

    // 62 display characters with their positions (A=1 style)
    static void Ex62()
    {
        PrintHeader(62, "Display characters with their respective numbers (A=1)");
        string s = ReadLinePrompt("Input: ");
        var nums = new List<string>();
        foreach (char c in s.ToUpper())
        {
            if (char.IsLetter(c)) nums.Add(((int)c - (int)'A' + 1).ToString());
            else if (char.IsWhiteSpace(c)) nums.Add(" ");
            else nums.Add(((int)c).ToString());
        }
        Console.WriteLine(string.Join(" ", nums));
    }

    // 63 count repeating substring when string is repetition
    static void Ex63()
    {
        PrintHeader(63, "Count repeats when string repeats substring");
        string s = ReadLinePrompt("Input: ");
        // Find minimal repeating unit length
        int count = 0;
        for (int len = 1; len <= s.Length; len++)
        {
            if (s.Length % len != 0) continue;
            string unit = s.Substring(0, len);
            bool ok = true;
            for (int i = 0; i < s.Length; i += len)
                if (s.Substring(i, len) != unit) { ok = false; break; }
            if (ok) { count = s.Length / len; break; }
        }
        Console.WriteLine($"\nCount = {count}");
    }

    // 64 longest abecedarian word
    static void Ex64()
    {
        PrintHeader(64, "Find longest abecedarian word in array");
        Console.WriteLine("Enter words separated by comma (or empty for none):");
        string input = ReadLinePrompt("");
        if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine("\"Empty array!\""); return; }
        var arr = input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray();
        string best = "";
        foreach (var w in arr)
        {
            bool ok = true;
            for (int i = 1; i < w.Length; i++) if (w[i] < w[i - 1]) { ok = false; break; }
            if (ok && w.Length > best.Length) best = w;
        }
        Console.WriteLine($"\nResult: {best}");
    }

    // 65 century of year
    static void Ex65()
    {
        PrintHeader(65, "Find century of a year");
        int y = ReadIntPrompt("Year: ");
        int century = (y + 99) / 100;
        string suffix = century % 10 == 1 && century % 100 != 11 ? "st" :
                        century % 10 == 2 && century % 100 != 12 ? "nd" :
                        century % 10 == 3 && century % 100 != 13 ? "rd" : "th";
        Console.WriteLine($"\n{century}{suffix} century");
    }

    // 66 highest frequency characters in words of a given string
    static void Ex66()
    {
        PrintHeader(66, "Highest frequency of character(s) in words of string");
        string s = ReadLinePrompt("Input: ");
        var freq = new Dictionary<char, int>();
        foreach (char c in s)
        {
            if (char.IsLetter(c))
            {
                char lc = char.ToLower(c);
                freq[lc] = freq.ContainsKey(lc) ? freq[lc] + 1 : 1;
            }
        }
        if (freq.Count == 0) { Console.WriteLine("\n\"\""); return; }
        int max = freq.Values.Max();
        var chars = freq.Where(kv => kv.Value == max).Select(kv => kv.Key).OrderBy(x => x);
        Console.WriteLine("\nHighest frequency character(s): " + string.Join(", ", chars));
    }

    // 67 ASCII to hex
    static void Ex67()
    {
        PrintHeader(67, "Convert ASCII characters to hexadecimal values");
        string s = ReadLinePrompt("Input: ");
        var bytes = Encoding.ASCII.GetBytes(s);
        Console.WriteLine("\n" + string.Join(" ", bytes.Select(b => b.ToString("X2").ToLower())));
    }

    // 68 check all unique, if not display first duplicate and positions
    static void Ex68()
    {
        PrintHeader(68, "Check whether all characters unique; if not show first duplicate & positions");
        string s = ReadLinePrompt("Input: ");
        var dict = new Dictionary<char, List<int>>();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (!dict.ContainsKey(c)) dict[c] = new List<int>();
            dict[c].Add(i);
        }
        var dup = dict.FirstOrDefault(kv => kv.Value.Count > 1);
        if (dup.Key == 0)
        {
            Console.WriteLine("There is no similarity between any of the characters!");
        }
        else
        {
            Console.WriteLine($"Character '{dup.Key}' is duplicated at positions: {string.Join(", ", dup.Value.Select(i => i + 1))}");
        }
    }
}

