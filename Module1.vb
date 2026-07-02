Imports System.IO
Module Module1

    Sub Main()

        ' Displays the program title
        Console.WriteLine("=== Aurora Folder Maker ===")
        Console.WriteLine()

        ' Asks the user to enter a project name
        Console.Write("Enter the project name: ")
        Dim projectName As String = Console.ReadLine()

        ' Makes sure the project name is not empty
        If projectName = "" Then
            Console.WriteLine("Project name cannot be empty.")
            Console.WriteLine("Press any key to exit...")
            Console.ReadKey()
            Exit Sub
        End If

        Console.WriteLine()
        Console.WriteLine("You typed: " & projectName)

        ' Creates the main project folder
        Dim projectPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), projectName)

        Directory.CreateDirectory(projectPath)

        ' Creates the project subfolders
        Directory.CreateDirectory(Path.Combine(projectPath, "Assets"))
        Directory.CreateDirectory(Path.Combine(projectPath, "Docs"))
        Directory.CreateDirectory(Path.Combine(projectPath, "Images"))
        Directory.CreateDirectory(Path.Combine(projectPath, "Source"))
        Directory.CreateDirectory(Path.Combine(projectPath, "Testing"))

        'Creates the README.txt file
        Dim readmePath As String = Path.Combine(projectPath, "README.txt")

        Dim readmeText As String =
        "# Week 6 Folder Maker App" & Environment.NewLine &
        Environment.NewLine &
        "## Purpose" & Environment.NewLine &
        "This app creates a project folder with organized subfolders for the Aurora music project." & Environment.NewLine &
        Environment.NewLine &
        "## How To Run" & Environment.NewLine &
        "Open the Console App in Visual Studio, run the program, enter a project name, and press Enter." & Environment.NewLine &
        Environment.NewLine &
        "## Folder Structure Created" & Environment.NewLine &
        "- Assets" & Environment.NewLine &
        "- Docs" & Environment.NewLine &
        "- Images" & Environment.NewLine &
        "- Source" & Environment.NewLine &
        "- Testing" & Environment.NewLine &
        "- README.txt" & Environment.NewLine &
        Environment.NewLine &
        "## Story to App Connection" & Environment.NewLine &
        "George created Aurora to help musicians organize songs, album artwork, documents, and project files into a consistent folder structure." & Environment.NewLine &
        Environment.NewLine &
        "## Team Members" & Environment.NewLine &
        "Individual Project" & Environment.NewLine &
        Environment.NewLine &
        "## Screenshots" & Environment.NewLine &
        "Include screenshots of the Console App, generated folders, README.txt, GitHub repository, and Discord post."

        File.WriteAllText(readmePath, readmeText)

        'Displays a success message and creates a folder structure for the project
        Console.WriteLine()
        Console.WriteLine("====================================")
        Console.WriteLine("Aurora project created successfully!")
        Console.WriteLine("Location: " & projectPath)
        Console.WriteLine()
        Console.WriteLine("Folders created:")
        Console.WriteLine("- Assets")
        Console.WriteLine("- Docs")
        Console.WriteLine("- Images")
        Console.WriteLine("- Source")
        Console.WriteLine("- Testing")
        Console.WriteLine()
        Console.WriteLine("README.txt created successfully!")
        Console.WriteLine("====================================")

        Console.WriteLine()
        Console.WriteLine("Press any key to exit...")
        Console.ReadKey()



    End Sub

End Module
