# CSVSplitter v2

Aplicación de escritorio (Windows Forms, .NET 8) para **exportar registros de un archivo CSV divididos por períodos de tiempo**.

Permite seleccionar la columna de fecha, validar el rango de fechas del archivo y generar archivos CSV separados por día, semana, quincena, mes, trimestre, semestre o año, con opciones de nombre de salida y creación de subcarpetas.

## Estructura del proyecto

```
csharp/
├── assets/              Recursos compartidos (icon.ico)
├── src/                 Código fuente C#
│   ├── CSVSplitter.csproj
│   ├── Program.cs       Punto de entrada
│   ├── MainForm.cs      Interfaz y lógica de la aplicación
│   └── CsvHelpers.cs    Utilidades de lectura/escritura de CSV
├── installer/           Script de Inno Setup (installer.iss)
├── dist/                Entregables generados (no versionado)
│   ├── portable/        Build portable (CSVSplitter.exe + dependencias)
│   └── setup/           Instalador generado (CSVSplitter_v2_CSharp_Setup.exe)
├── .gitignore
└── README.md
```

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (para compilar)
- Windows x64
- [Inno Setup](https://jrsoftware.org/isinfo.php) (solo para generar el instalador)

## Compilar y ejecutar

Desde la carpeta `src/`:

```powershell
dotnet run --project src\CSVSplitter.csproj
```

## Generar la build portable

Publicación autocontenida en `dist\portable`:

```powershell
dotnet publish src\CSVSplitter.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -o dist\portable
```

## Generar el instalador

Con la build portable ya presente en `dist\portable`, compilar el script de Inno Setup:

```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\installer.iss
```

El instalador resultante queda en `dist\setup\CSVSplitter_v2_CSharp_Setup.exe`.

## Notas

- El icono `assets\icon.ico` es la única fuente del icono: se incrusta en el `.exe`, se copia junto al ejecutable (lo carga `MainForm` en tiempo de ejecución) y lo usa el instalador.
- La carpeta `dist/` y los artefactos de compilación (`bin/`, `obj/`) están excluidos del control de versiones.
