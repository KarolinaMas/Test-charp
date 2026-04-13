// 1. Parašykite programą, kuri suranda temperatūrų anomaliją. Temperatūros anomalija
// nustatoma tada, kai dienos temperatūra skiriasi 8 ar daugiau laipsnių nuo vidurkio.
// Užpildykite masyvą 30 dienos temperatūrų (atsitiktiniai double skaičiai nuo -10 iki
// 35°C). Atspausdinkite į ekraną pradini masyvą, suraskite visas dienas kai buvo
// anomali temperatūra ir juos atspausdinkite į ekraną. Viso: 2 tšk.

static double[] FormTempArray()
{
    var tempArray = new double[30];
    var rand = new Random();

    for (int i = 0; i < tempArray.Length; i++)
    {
        tempArray[i] = rand.Next(-10, 35);
    }

    return tempArray;
}

static List<double> FindAnomalyTemp(double avgTemp, double[] tempArray) 
{
    var result = new List<double>();

    foreach (var num in tempArray)
    {
        if (Math.Abs(Math.Abs(avgTemp) - Math.Abs(num)) >= 8)
            result.Add(num);
    }

    return result;
}

static void PrintArray(double[] array, string message)
{
    Console.WriteLine($"{message}: {string.Join(", ", array)}"); 
}

static void PrintList(List<double> list, string message)
{
    Console.WriteLine($"{message}: {string.Join(", ", list)}"); 
}

// test methods and print results:

double[] tempArray = FormTempArray();
List<double> anomalyList = FindAnomalyTemp(0, tempArray);

// PrintArray(tempArray, "Original array");
// PrintList(anomalyList, "Anomaly temperature list");

//2. Sugeneruokite 1000 elementų masyvą su atsitiktiniais reikšmėmis (reikšmės nuo 1 iki
// 100). Sugrupuokite juos į grupes po 10 (1–10, 11–20, … 91–100) ir parodykite kiek
// procentaliai kiekvienai grupei priklauso elementų (2 tšk). Pvz.:
// 1-10 -&gt; 12%
// 11-20 -&gt; 3%
// ir .t.t
// Viso: 2 tšk.

static double[] FormRandArray()
{
    var array = new double[100];
    var rand = new Random();

    for (int i = 0; i < array.Length; i++)
    {
        array[i] = rand.Next(1, 100);
    }

    return array;
}

// static List<double>[] FormNumberGroups(double[] array)
// {
//     var groupsList = new List<double>[10];

//     foreach (var num in array)
//     {
//         if (num > 0 && num < 11)
//         {
//             groupsList[0].Add(num); // ?????
//         }
//     }

//     return groupsList;
// }

static void PrintListOfLists(List<double>[] listArr, string message)
{
    foreach (var item in listArr)
    {
        Console.WriteLine($"{message}: {string.Join(", ", item)}");
    }

}


var testArr = FormRandArray();
// var groupedList = FormNumberGroups(testArr);

// PrintArray(testArr, "random array");

// PrintListOfLists(groupedList, "list of lists");


// 3. Parašykite programą, kuri leidžia vartotojui įvesti mokinių vardus ir jų balus (1 tšk).
// Išsaugo visus įrašus į failą students.txt (vienas įrašas eilutėje, pvz., Aldona,95) (1 tšk).
// Perskaito failą, apdoroja duomenis ir parodo mokinius surūšiuotus pagal balą
// mažėjančia tvarka (1 tšk). Viso: 3 tšk.

static int ReadNumber(string title)
{
    int number;
    string value;

    do
    {
        Console.Write(title);
        value = Console.ReadLine();

        if (!int.TryParse(value, out number))
            Console.WriteLine("Entered value is not a number, please enter a number between 1 and 100.");
    } while (!int.TryParse(value, out number));

    return number;
}

static string ReadName(string title)
{
    Console.Write(title);
    string value = Console.ReadLine();

    return value;
}

static string FormData() {
    return $"{ReadName("enter student name: ")}, {ReadNumber("enter student grade: ")}";
}


var filePath = "students.txt";

static void WriteFileLine(string path)
{
    var data = FormData();

    using (var writer = new StreamWriter(path, true))
    {
        writer.WriteLine(data);
    }
}

// WriteFileLine(filePath);

static void ReadFileLine(string path)
{
    if (!File.Exists(path))
    {
        Console.WriteLine("Please enter valid file path.");
        return;
    }

    var studentDict = new Dictionary<string, string>();

    using (var reader = new StreamReader(path))
    {
        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            var parts = line.Split(",");
            studentDict[parts[0]] = parts[1];
        }
    }

    var sortedDict = studentDict.OrderBy(entry => entry.Value).ToList();

    foreach (var entry in sortedDict)
    {
        Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
    }
}

// ReadFileLine(filePath);


// 4. Sudoku Validatorius.
// Nuskaitykite 9×9 sudoku iš failo (sudoku.txt, skaitmenys atskirti tarpais) (1 tšk).
// Parašykite programą, kuri patikrina, ar nuskaitytas Sudoku yra teisingai išspręstas.
// Sudoku išspręstas kai:
// a. Kiekvienoje eilutėje yra skaitmenys 1–9 be pasikartojimų (1 tšk)
// b. Kiekviename stulpelyje yra skaitmenys 1–9 be pasikartojimų (1 tšk)
// c. Kiekvienas iš devynių 3×3 potinklelių turi skaitmenis 1–9 be pasikartojimų (2
// tšk)
// Atspausdinkite &quot;Teisingas&quot; jei visos trys sąlygos yra išpildytos. Viso: 5 tšk

var filePathTwo = "sudoku.txt";

static List<string> ReadSudokuFile(string filePath) {
    if (!File.Exists(path))
    {
        Console.WriteLine("Please enter valid file path.");
        return;
    }

    var sudokuList = new List<string>();

    using (var reader = new StreamReader(path))
    {
        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            System.Console.WriteLine(line);
            sudokuList.Add(line);
        }
    }

    return sudokuList;
}

static void ValidateSudoku(List<string> list) 
{
    var sudokuNumList = new List<int>();
    var sudokuHashSet = new HashSet<int>();


    foreach (var item in list)
    {
       var numArr = item.Split(",");

       foreach (var item in numArr)
       {
            var itemNum = Int32.TryParse(number);
            sudokuNumList.Add(itemNum);
       }
       
        foreach (var nuber in sudokuNumList)
        {
            if (number > 0 && number < 10)
            {
                sudokuHashSet.Add(number);
            }
        }

        sudokuHashSet.Count = 9 ? Console.WriteLine("line is valid") : Console.WriteLine("line is invalid");
    }
}

