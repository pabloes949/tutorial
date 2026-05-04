using System;
using System.IO;

// =====================================================
// FILE / DIRECTORY / PATH / FILEINFO / DIRECTORYINFO
// Mini tutorial pracy z plikami i folderami
// =====================================================


// =====================================================
// 1. PATH — bezpieczne budowanie ścieżek
// =====================================================
{
    Console.WriteLine("=== 1. PATH ===");

    // Environment.CurrentDirectory oznacza katalog, z którego uruchamiany jest program.
    // W Riderze będzie to zwykle folder bin/Debug/netX.X.
    string currentDir = Environment.CurrentDirectory;

    // Path.Combine bezpiecznie łączy fragmenty ścieżki.
    // Nie musimy ręcznie pisać "/" albo "\\".
    string workspaceDir = Path.Combine(currentDir, "TutorialWorkspace");

    string filePath = Path.Combine(workspaceDir, "example.txt");

    Console.WriteLine($"Current directory: {currentDir}");
    Console.WriteLine($"Workspace path: {workspaceDir}");
    Console.WriteLine($"File path: {filePath}");

    // Path.GetFileName zwraca nazwę pliku z rozszerzeniem.
    Console.WriteLine($"File name: {Path.GetFileName(filePath)}");

    // Path.GetFileNameWithoutExtension zwraca nazwę bez rozszerzenia.
    Console.WriteLine($"File name without extension: {Path.GetFileNameWithoutExtension(filePath)}");

    // Path.GetExtension zwraca rozszerzenie pliku.
    Console.WriteLine($"Extension: {Path.GetExtension(filePath)}");

    // Path.GetDirectoryName zwraca katalog zawierający plik.
    Console.WriteLine($"Directory name: {Path.GetDirectoryName(filePath)}");

    Console.WriteLine();
}


// =====================================================
// 2. Przygotowanie folderu roboczego
// =====================================================
{
    Console.WriteLine("=== 2. PRZYGOTOWANIE FOLDERU ROBOCZEGO ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");

    // Jeśli folder istnieje po poprzednim uruchomieniu, usuwamy go z całą zawartością.
    if (Directory.Exists(workspaceDir))
    {
        // Drugi argument true oznacza usuwanie rekurencyjne:
        // folder + wszystkie pliki + wszystkie podfoldery.
        Directory.Delete(workspaceDir, recursive: true);
    }

    // Tworzymy nowy folder.
    Directory.CreateDirectory(workspaceDir);

    Console.WriteLine($"Utworzono folder roboczy: {workspaceDir}");
    Console.WriteLine();
}


// =====================================================
// 3. FILE — tworzenie, nadpisywanie, dopisywanie, odczyt, usuwanie
// =====================================================
{
    Console.WriteLine("=== 3. FILE ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");
    string filePath = Path.Combine(workspaceDir, "example.txt");

    // ---------------------------------------------
    // Tworzenie pliku
    // ---------------------------------------------

    // WriteAllText:
    // - jeśli plik nie istnieje -> tworzy go
    // - jeśli plik istnieje -> nadpisuje całą zawartość
    File.WriteAllText(filePath, "Pierwsza zawartość pliku.");

    Console.WriteLine("Utworzono plik.");
    Console.WriteLine(File.ReadAllText(filePath));

    // ---------------------------------------------
    // Nadpisywanie pliku
    // ---------------------------------------------

    File.WriteAllText(filePath, "Nowa zawartość - poprzednia została nadpisana.");

    Console.WriteLine("\nPo nadpisaniu:");
    Console.WriteLine(File.ReadAllText(filePath));

    // ---------------------------------------------
    // Dopisywanie do pliku
    // ---------------------------------------------

    // AppendAllText dopisuje tekst na końcu pliku.
    // Nie usuwa poprzedniej zawartości.
    File.AppendAllText(filePath, "\nDopisano drugą linię.");
    File.AppendAllText(filePath, "\nDopisano trzecią linię.");

    Console.WriteLine("\nPo dopisaniu:");
    Console.WriteLine(File.ReadAllText(filePath));

    // ---------------------------------------------
    // Sprawdzanie istnienia pliku
    // ---------------------------------------------

    bool existsBeforeDelete = File.Exists(filePath);

    Console.WriteLine($"\nCzy plik istnieje przed usunięciem? {existsBeforeDelete}");

    // ---------------------------------------------
    // Usuwanie pliku
    // ---------------------------------------------

    File.Delete(filePath);

    bool existsAfterDelete = File.Exists(filePath);

    Console.WriteLine($"Czy plik istnieje po usunięciu? {existsAfterDelete}");

    // ---------------------------------------------
    // Ponowne utworzenie pliku z określoną treścią
    // ---------------------------------------------

    string[] lines =
    {
        "ID;Name;Price",
        "1;Laptop;5000",
        "2;Mouse;150",
        "3;Keyboard;300"
    };

    // WriteAllLines zapisuje tablicę stringów jako osobne linie.
    File.WriteAllLines(filePath, lines);

    Console.WriteLine("\nPonownie utworzono plik z liniami:");
    Console.WriteLine(File.ReadAllText(filePath));

    // ---------------------------------------------
    // Odczyt jako tablica linii
    // ---------------------------------------------

    string[] readLines = File.ReadAllLines(filePath);

    Console.WriteLine("\nOdczyt liniami:");
    foreach (string line in readLines)
    {
        Console.WriteLine($"LINE: {line}");
    }

    Console.WriteLine();
}


// =====================================================
// 4. FILEINFO — obiektowe informacje o pliku
// =====================================================
{
    Console.WriteLine("=== 4. FILEINFO ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");
    string filePath = Path.Combine(workspaceDir, "example.txt");

    // FileInfo to obiektowa reprezentacja pliku.
    // File jest klasą statyczną, a FileInfo tworzymy przez new.
    FileInfo fileInfo = new FileInfo(filePath);

    Console.WriteLine($"FullName: {fileInfo.FullName}");
    Console.WriteLine($"Name: {fileInfo.Name}");
    Console.WriteLine($"Extension: {fileInfo.Extension}");
    Console.WriteLine($"DirectoryName: {fileInfo.DirectoryName}");
    Console.WriteLine($"Length: {fileInfo.Length} bytes");
    Console.WriteLine($"Exists: {fileInfo.Exists}");
    Console.WriteLine($"CreationTime: {fileInfo.CreationTime}");
    Console.WriteLine($"LastWriteTime: {fileInfo.LastWriteTime}");

    // Możemy też używać FileInfo do operacji.
    string copyPath = Path.Combine(workspaceDir, "example_copy.txt");

    // CopyTo kopiuje plik.
    // Drugi argument true oznacza: nadpisz jeśli istnieje.
    fileInfo.CopyTo(copyPath, overwrite: true);

    Console.WriteLine($"\nSkopiowano plik do: {copyPath}");

    // MoveTo przenosi lub zmienia nazwę pliku.
    string movedPath = Path.Combine(workspaceDir, "example_moved.txt");

    FileInfo copiedFile = new FileInfo(copyPath);
    copiedFile.MoveTo(movedPath);

    Console.WriteLine($"Przeniesiono / zmieniono nazwę na: {movedPath}");

    Console.WriteLine();
}


// =====================================================
// 5. DIRECTORY — tworzenie, sprawdzanie, listowanie, usuwanie
// =====================================================
{
    Console.WriteLine("=== 5. DIRECTORY ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");

    string reportsDir = Path.Combine(workspaceDir, "Reports");
    string archiveDir = Path.Combine(workspaceDir, "Archive");

    // CreateDirectory:
    // - jeśli folder nie istnieje -> tworzy go
    // - jeśli folder istnieje -> nic złego się nie dzieje
    // Nie ma tu "nadpisania" folderu jak przy pliku.
    Directory.CreateDirectory(reportsDir);

    Console.WriteLine($"Utworzono folder: {reportsDir}");

    // Ponowne CreateDirectory na istniejącym folderze jest bezpieczne.
    Directory.CreateDirectory(reportsDir);

    Console.WriteLine("Ponowne CreateDirectory na tym samym folderze nie wyrzuca błędu.");

    // Tworzymy pliki w folderze Reports.
    File.WriteAllText(Path.Combine(reportsDir, "report_2026_01.txt"), "Raport styczeń");
    File.WriteAllText(Path.Combine(reportsDir, "report_2026_02.txt"), "Raport luty");

    // Tworzymy podfolder.
    string tempDir = Path.Combine(reportsDir, "Temp");
    Directory.CreateDirectory(tempDir);

    File.WriteAllText(Path.Combine(tempDir, "temp.txt"), "Plik tymczasowy");

    // Sprawdzanie istnienia folderu.
    Console.WriteLine($"Czy Reports istnieje? {Directory.Exists(reportsDir)}");

    // Listowanie plików.
    string[] files = Directory.GetFiles(reportsDir);

    Console.WriteLine("\nPliki bezpośrednio w Reports:");
    foreach (string file in files)
    {
        Console.WriteLine(Path.GetFileName(file));
    }

    // Listowanie folderów.
    string[] dirs = Directory.GetDirectories(reportsDir);

    Console.WriteLine("\nFoldery bezpośrednio w Reports:");
    foreach (string dir in dirs)
    {
        Console.WriteLine(Path.GetFileName(dir));
    }

    // Listowanie wszystkich elementów: pliki + foldery.
    string[] entries = Directory.GetFileSystemEntries(reportsDir);

    Console.WriteLine("\nWszystkie elementy w Reports:");
    foreach (string entry in entries)
    {
        Console.WriteLine(Path.GetFileName(entry));
    }

    // Przeniesienie folderu.
    Directory.Move(reportsDir, archiveDir);

    Console.WriteLine($"\nPrzeniesiono Reports do Archive:");
    Console.WriteLine($"Reports exists? {Directory.Exists(reportsDir)}");
    Console.WriteLine($"Archive exists? {Directory.Exists(archiveDir)}");

    Console.WriteLine();
}


// =====================================================
// 6. DIRECTORYINFO — obiektowe informacje o folderze
// =====================================================
{
    Console.WriteLine("=== 6. DIRECTORYINFO ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");
    string archiveDir = Path.Combine(workspaceDir, "Archive");

    // DirectoryInfo to obiektowa reprezentacja folderu.
    DirectoryInfo directoryInfo = new DirectoryInfo(archiveDir);

    Console.WriteLine($"FullName: {directoryInfo.FullName}");
    Console.WriteLine($"Name: {directoryInfo.Name}");
    Console.WriteLine($"Exists: {directoryInfo.Exists}");
    Console.WriteLine($"CreationTime: {directoryInfo.CreationTime}");
    Console.WriteLine($"LastWriteTime: {directoryInfo.LastWriteTime}");

    Console.WriteLine("\nPliki w Archive:");

    // GetFiles zwraca FileInfo[], czyli obiekty z informacjami o plikach.
    FileInfo[] files = directoryInfo.GetFiles();

    foreach (FileInfo file in files)
    {
        Console.WriteLine($"{file.Name}, {file.Length} bytes");
    }

    Console.WriteLine("\nPodfoldery w Archive:");

    // GetDirectories zwraca DirectoryInfo[].
    DirectoryInfo[] dirs = directoryInfo.GetDirectories();

    foreach (DirectoryInfo dir in dirs)
    {
        Console.WriteLine(dir.Name);
    }

    Console.WriteLine();
}


// =====================================================
// 7. CZYSZCZENIE ZAWARTOŚCI FOLDERU
// =====================================================
{
    Console.WriteLine("=== 7. CZYSZCZENIE ZAWARTOŚCI FOLDERU ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");
    string archiveDir = Path.Combine(workspaceDir, "Archive");

    // Chcemy wyczyścić zawartość folderu Archive,
    // ale zostawić sam folder Archive.

    // Najpierw usuwamy pliki.
    foreach (string file in Directory.GetFiles(archiveDir))
    {
        File.Delete(file);
        Console.WriteLine($"Usunięto plik: {Path.GetFileName(file)}");
    }

    // Potem usuwamy podfoldery.
    foreach (string dir in Directory.GetDirectories(archiveDir))
    {
        Directory.Delete(dir, recursive: true);
        Console.WriteLine($"Usunięto folder: {Path.GetFileName(dir)}");
    }

    Console.WriteLine($"Archive nadal istnieje? {Directory.Exists(archiveDir)}");
    Console.WriteLine($"Liczba elementów w Archive: {Directory.GetFileSystemEntries(archiveDir).Length}");

    Console.WriteLine();
}


// =====================================================
// 8. USUWANIE CAŁEGO FOLDERU ROBOCZEGO
// =====================================================
{
    Console.WriteLine("=== 8. USUWANIE CAŁEGO FOLDERU ROBOCZEGO ===");

    string workspaceDir = Path.Combine(Environment.CurrentDirectory, "TutorialWorkspace");

    Console.WriteLine($"Workspace exists before delete? {Directory.Exists(workspaceDir)}");

    // Usuwamy cały folder roboczy z całą zawartością.
    Directory.Delete(workspaceDir, recursive: true);

    Console.WriteLine($"Workspace exists after delete? {Directory.Exists(workspaceDir)}");

    Console.WriteLine();
}


// =====================================================
// PODSUMOWANIE
// =====================================================

Console.WriteLine("=== PODSUMOWANIE ===");
Console.WriteLine("File        -> szybkie operacje na plikach");
Console.WriteLine("Directory   -> szybkie operacje na folderach");
Console.WriteLine("Path        -> bezpieczne budowanie i analiza ścieżek");
Console.WriteLine("FileInfo    -> obiektowa reprezentacja pliku");
Console.WriteLine("DirectoryInfo -> obiektowa reprezentacja folderu");