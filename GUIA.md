# Guía: monta el proyecto y practica Allure

Son autotests de [the-internet.herokuapp.com](https://the-internet.herokuapp.com), una web pública de práctica, hechos con C#, Playwright y NUnit. Generan resultados para Allure. Los comandos son para PowerShell en Windows.

## 1. Instala las herramientas

```powershell
winget install Microsoft.DotNet.SDK.10
winget install Git.Git
winget install OpenJS.NodeJS.LTS
```

Cierra y vuelve a abrir la terminal. Comprueba que los tres responden: `dotnet` debe mostrar un SDK 10.x y Node.js debe ser 22.18 o superior.

```powershell
dotnet --list-sdks
git --version
node --version
```

Como editor sirve Visual Studio Code con la extensión **C# Dev Kit**, Rider o Visual Studio 2026.

## 2. Descarga el proyecto

```powershell
git clone https://github.com/Axorum/pperdomo-C--Playwright.git allure-practice
cd allure-practice
```

Ejecuta el resto de los comandos desde esta carpeta.

## 3. Compila e instala el navegador

```powershell
dotnet build
powershell -ExecutionPolicy Bypass -File tests/UiTests/bin/Debug/net10.0/playwright.ps1 install chromium
```

## 4. Configura las credenciales

```powershell
Copy-Item .env.example .env
```

Abre `.env` y rellena `TEST_USER` y `TEST_PASSWORD` con el usuario y la contraseña que aparecen en la [página de login](https://the-internet.herokuapp.com/login) de la web. Son públicos. Deja `BASIC_AUTH_*` vacío: ningún test lo usa todavía.

## 5. Ejecuta los tests

```powershell
dotnet test
```

Deben pasar los 5. Para ver el navegador mientras corren:

```powershell
$env:BROWSER = 'local-headed'; dotnet test; $env:BROWSER = $null
```

## 6. Abre el informe de Allure

```powershell
npx allure@3 open allure-results
```

La primera vez, `npx` pide permiso para descargar Allure: responde `y`. El informe se abre en el navegador. Para cerrarlo, pulsa `Ctrl+C` en la terminal.

Cada ejecución **añade** resultados a `allure-results`. Para empezar de cero:

```powershell
Remove-Item -Recurse -Force allure-results, test-results -ErrorAction SilentlyContinue
```

## 7. Ejercicios

Crea una rama para tus cambios: `git switch -c practica-allure`. Después de cada ejercicio, borra los resultados, ejecuta los tests y vuelve a abrir el informe.

### Ejercicio 1: explora el informe

Abre `CheckboxCanBeSetToTrue` y encuentra sus pasos, su severidad y su *feature*. Después, localiza en el código de dónde sale cada dato:

- `tests/UiTests/CheckboxTests.cs`: atributos y pasos escritos en el test.
- `src/Framework/UI/Elements/BaseElement.cs`: pasos que cada elemento registra automáticamente.

### Ejercicio 2: añade metadatos

`SuccessfulLogin`, en `tests/UiTests/DemoTests.cs`, no tiene ninguno. Añade `using Allure.Net.Commons;` y `using Allure.NUnit.Attributes;` al principio del archivo, y estos atributos encima del método:

```csharp
[AllureSeverity(SeverityLevel.blocker)]
[AllureEpic("The Internet")]
[AllureFeature("Login")]
[AllureStory("Login correcto")]
[AllureOwner("Tu nombre")]
[AllureDescription("Un usuario válido entra en el área segura y cierra la sesión.")]
```

¿Qué cambia en el informe?

### Ejercicio 3: agrupa acciones en un paso

En el mismo test, agrupa las tres acciones del login:

```csharp
await AllureApi.Step("Iniciar sesión con un usuario válido", async () =>
{
    await loginPage.TypeUsernameAsync(EnvProvider.TestUser);
    await loginPage.TypePasswordAsync(EnvProvider.TestPassword);
    await loginPage.ClickLoginButtonAsync();
});
```

Fíjate en que los pasos automáticos quedan dentro del tuyo, y en que el informe muestra la contraseña escrita. Aquí es pública, pero con credenciales reales sería un problema. ¿Cómo lo evitarías?

### Ejercicio 4: investiga un fallo

En `src/Framework/Config/testdata.json`, cambia el texto de `IncorrectUsername` por otro y ejecuta los tests. En el informe del test que falla, busca:

- el mensaje de error, con el valor esperado y el recibido;
- la captura de pantalla;
- el archivo `trace.zip`: descárgalo y arrástralo a [trace.playwright.dev](https://trace.playwright.dev) para ver la ejecución paso a paso.

Al terminar, deshaz el cambio: `git restore src/Framework/Config/testdata.json`.

### Ejercicio 5: escribe tu propio test

Automatiza la página **Dropdown** de la web: una clase `DropdownPage` en `tests/UiTests/Pages/` y un test `DropdownTests` con severidad, *feature* y pasos. Sigue las reglas de Page Object del [README](README.md) y usa `CheckPage.cs` y `CheckboxTests.cs` como modelo.

## Problemas frecuentes

| Síntoma | Solución |
| --- | --- |
| `No .NET SDKs were found` | Instala el SDK de .NET 10 (no solo el runtime) y abre otra terminal. |
| `Executable doesn't exist` | Falta el navegador: repite el paso 3. |
| `Environment variable "TEST_USER" is missing` | Crea `.env` en la raíz del proyecto y rellénalo (paso 4). |
| PowerShell no permite ejecutar `npx` | Usa `npx.cmd` en lugar de `npx`. |
| El informe mezcla ejecuciones anteriores | Borra `allure-results` (paso 6). |
