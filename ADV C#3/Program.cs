static void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine(title);
    Console.WriteLine(new string('=', 60));
}

Section("Exercise 1: Student Grade Manager");

List<int> grades = [85, 92, 78, 95, 88, 70, 100, 65];

Console.WriteLine("Grades: " + string.Join(", ", grades));
Console.WriteLine($"Count: {grades.Count}");
Console.WriteLine($"First grade: {grades[0]}, Last grade: {grades[^1]}");

grades.Sort();
Console.WriteLine("Sorted (ascending): " + string.Join(", ", grades));

var firstAbove90 = grades.FirstOrDefault(g => g > 90);
Console.WriteLine($"First grade above 90: {(grades.Any(g => g > 90) ? firstAbove90.ToString() : "none")}");

var failing = grades.Where(g => g < 75).ToList();
Console.WriteLine("Grades below 75: " + (failing.Count == 0 ? "(none)" : string.Join(", ", failing)));

grades.RemoveAll(g => g < 75);
Console.WriteLine("After removing failing (<75): " + string.Join(", ", grades));

Console.WriteLine($"Any grade equals 100: {grades.Contains(100)}");

List<string> gradeLabels = grades.Select(g => $"Grade: {g}").ToList();
Console.WriteLine("List<string>: " + string.Join(" | ", gradeLabels));

Section("Exercise 2: Leaderboard");

SortedDictionary<int, string> leaderboard = new()
{
    [500] = "Ahmed",
    [200] = "Sara",
    [800] = "Ali",
    [350] = "Mona"
};

Console.WriteLine("Entries (sorted by score / key ascending):");
foreach (var kv in leaderboard)
    Console.WriteLine($"  {kv.Key} = \"{kv.Value}\"");

var firstEntry = leaderboard.First();
Console.WriteLine($"First key: {firstEntry.Key}, First value: {firstEntry.Value}");

Console.WriteLine($"Score 500 exists: {leaderboard.ContainsKey(500)}");

if (leaderboard.TryGetValue(999, out var player999))
    Console.WriteLine($"Player with score 999: {player999}");
else
    Console.WriteLine("Player with score 999: (not found — safe lookup)");

leaderboard.Remove(200);
Console.WriteLine("After removing score 200:");
foreach (var kv in leaderboard)
    Console.WriteLine($"  {kv.Key} = \"{kv.Value}\"");

Section("Exercise 3: Phone Book");

Dictionary<string, string> phoneBook = new()
{
    ["Omar"] = "01011112222",
    ["Layla"] = "01033334444",
    ["Youssef"] = "01055556666",
    ["Nour"] = "01077778888"
};

phoneBook["Karim"] = "01099990000";
phoneBook["Omar"] = "01000001111";

try
{
    phoneBook.Add("Layla", "duplicate");
}
catch (Exception ex)
{
    Console.WriteLine($".Add() duplicate error: {ex.Message}");
}

bool tryAddOk = phoneBook.TryAdd("Layla", "another");
Console.WriteLine($"TryAdd duplicate 'Layla': succeeded = {tryAddOk}");

string missing = "Nobody";
if (phoneBook.TryGetValue(missing, out var num))
    Console.WriteLine($"Search '{missing}': {num}");
else
    Console.WriteLine($"Search '{missing}': not in phone book");

string withFallback = phoneBook.GetValueOrDefault("Ghost", "Not Found");
Console.WriteLine($"Get with fallback: {withFallback}");

Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));

Section("Exercise 4: Unique Email Validator");

HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase);
emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");

Console.WriteLine($"Email set Count: {emails.Count}");
Console.WriteLine("Why: HashSet with StringComparer.OrdinalIgnoreCase treats addresses that differ only by case as the same key, so ahmed/AHMED and sara/Sara collapse to two distinct emails.");

HashSet<int> setA = [1, 2, 3, 4, 5];
HashSet<int> setB = [4, 5, 6, 7, 8];

var union = new HashSet<int>(setA);
union.UnionWith(setB);
Console.WriteLine("A UnionWith B: " + string.Join(", ", union.OrderBy(x => x)));

var inter = new HashSet<int>(setA);
inter.IntersectWith(setB);
Console.WriteLine("A IntersectWith B: " + string.Join(", ", inter.OrderBy(x => x)));

var except = new HashSet<int>(setA);
except.ExceptWith(setB);
Console.WriteLine("A ExceptWith B: " + string.Join(", ", except.OrderBy(x => x)));

var small = new HashSet<int> { 1, 2 };
Console.WriteLine($"{{1,2}} IsSubsetOf Set A: {small.IsSubsetOf(setA)}");

Section("Exercise 5: Print Queue Simulator");

Queue<string> printQueue = new();
foreach (var doc in new[] { "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg" })
    printQueue.Enqueue(doc);

Console.WriteLine("Queue contents: " + string.Join(" | ", printQueue));
Console.WriteLine($"Count: {printQueue.Count}");
Console.WriteLine($"Next to print (Peek): {printQueue.Peek()}");

while (printQueue.Count > 0)
{
    var doc = printQueue.Dequeue();
    Console.WriteLine($"Printing: {doc}");
}

bool dequeued = printQueue.TryDequeue(out var leftover);
Console.WriteLine($"TryDequeue on empty queue: success={dequeued}, item='{leftover}'");

Section("Exercise 6: Browser History (Undo)");

Stack<string> history = new();
foreach (var url in new[] { "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai" })
    history.Push(url);

Console.WriteLine($"Current page (Peek): {history.Peek()}");

for (int i = 0; i < 3; i++)
{
    var left = history.Pop();
    Console.WriteLine($"Back — left page: {left}");
}

Console.WriteLine($"Current page after 3 backs: {history.Peek()}");

while (history.Count > 0)
    history.Pop();

bool tryOnEmpty = history.TryPop(out var unused);
Console.WriteLine($"TryPop on empty stack: success={tryOnEmpty} (returns false, no exception)");
