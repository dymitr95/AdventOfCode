var dir = new DirectoryInfo(AppContext.BaseDirectory);
while (dir?.Name != "AdventOfCode")
{
    dir = dir?.Parent;
}

const string year = "2026";
const int dayNumber = 11;

var day = dayNumber < 10 ? $"Day0{dayNumber}" : $"Day{dayNumber}";
var classDayPart = $"Day{dayNumber}";
var inputFileName = $"day{dayNumber}.txt";

var yearPath = Path.Combine(Path.Combine(dir.FullName, year), year);
var testsPath = Path.Combine(Path.Combine(dir.FullName, year), $"{year}.UnitTests");
var daysPath = Path.Combine(yearPath, "Days");
var inputsPath = Path.Combine(yearPath, "Inputs");

GenerateDayStructure();
CreateDayInputFile();
GenerateTests();

return;

void GenerateDayStructure()
{
    var path = Path.Combine(dir.FullName, $"{daysPath}");
    var targetDir = Path.Combine(path, day);
    Directory.CreateDirectory(targetDir);
    CreatePart("Part1", targetDir);
    CreatePart("Part2", targetDir);
}

void GenerateTests()
{
    var targetDir = Path.Combine(testsPath, classDayPart);
    Directory.CreateDirectory(targetDir);
    CreateTests(targetDir);
}

void CreatePart(string part, string path)
{
    var code = $$"""
                    using _{{year}}.Structure;
                    namespace _{{year}}.Days.{{day}};

                    public class {{classDayPart}}{{part}} : Part
                    {
                        public override string Run(string input)
                        {
                            return string.Empty;
                        }
                    }
                    """;
    var filePath = Path.Combine(path, $"{classDayPart}{part}.cs");
    CreateFile(code, filePath);
}

void CreateTests(string path)
{
    var code = $$"""
                 using _{{year}}.Days.{{day}};
                 using _{{year}}.Structure;
                 namespace _{{year}}.UnitTests.{{classDayPart}};

                 public class {{classDayPart}}Tests
                 {
                    private Part _part1;
                    private Part _part2;
                    
                    [SetUp]
                    public void Setup()
                    {
                        _part1 = new {{classDayPart}}Part1();
                        _part2 = new {{classDayPart}}Part2();
                    }
                    
                    [TestCase("", "")]
                    public void Part1Tests(string input, string expected)
                    {
                        var result = _part1.Run(input);
                        Assert.That(result, Is.EqualTo(expected));
                    }
                 
                    [TestCase("", "")]
                    public void Part2Tests(string input, string expected)
                    {
                        var result = _part2.Run(input);
                        Assert.That(result, Is.EqualTo(expected));
                    }
                 }
                 """;
    
    var filePath = Path.Combine(path, $"{classDayPart}Tests.cs");
    CreateFile(code, filePath);
}

void CreateDayInputFile()
{
    var filePath = Path.Combine(inputsPath, inputFileName);
    CreateFile("", filePath);
}

void CreateFile(string content, string path)
{
    if (File.Exists(path))
    {
        Console.WriteLine($"File already exists, skipping: {path}");
        return;
    }
    File.WriteAllText(path, content);
    Console.WriteLine($"Created: {path}");
}