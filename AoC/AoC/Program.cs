
string[] input = File.ReadAllLines("input.txt");
var parsedInput = input.Select(int.Parse).ToList();
//parsedInput.GroupBy(x => x)
//    .Select(x => new { Number = x.Key, Count = x.Count() })
//    .OrderByDescending(x => x.Count).ToList().ForEach(x => Console.WriteLine($"Number: {x.Number}, Count: {x.Count}"));

var result1 = parsedInput
    .GroupBy(x => x)
    .Select(x => new { Number = x.Key, Count = x.Count() })
    .OrderByDescending(x => x.Count)
    .ToList()
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x.Number);

Console.WriteLine(result1);



var result2 = parsedInput
    .GroupBy(x => x)
    .Select(x => new { Number = x.Key, Count = x.Count() })
    .OrderBy(x => x.Count)
    .ToList()
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x.Number);

Console.WriteLine(result2);

