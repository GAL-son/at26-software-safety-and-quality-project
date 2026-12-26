# SOFTWARE SAFETY AND QUALITY PROJECT

This coding project is a part of Software safety and quality course at Akademia Tarnowska.
The goal of this project is to learn how to apply modern code quality and safety standards in an actual coding project.

## About the project
**Course**: Bezpieczeństwo i jakość oprogramowania<br>
**Developer**: Bartłomiej Gala<br>
**Application**: Multi user chat with encryption<br>
**Techstack**: 
* **Programming Language**: C#
* **Application Framework** .NET ASP CORE MVC
* **Testing suite**: xUnit

### AI coding disclosure
No agentic coding was used for this project. All code was either written by me or copied from stack overflow ;P.

## Building and launching the project

### 1. Build the project
Compile both application and testing suite:
```bash
dotnet build
```

and for clean rebuild:
```bash
dotnet clean
dotnet build
```

### 2. Run the application
For simple launching application use command:
```bash
dotnet run --project Web
```

### 3. Testing and developement
For developement run the application in live preview mode
```bash
dotnet watch --project Web
```

For running tests use
```bash
dotnet test
```

