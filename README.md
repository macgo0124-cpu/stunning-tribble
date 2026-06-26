# XboxDetect (Xbox)

## Descripción
`XboxDetect` es una clase en C# diseñada para detectar si una aplicación está ejecutándose en una consola Xbox mediante APIs de Windows (WinRT).

Está pensada para aplicaciones UWP o Windows App SDK que se ejecutan en Xbox.

---

## Funcionamiento

El código detecta la plataforma usando:

- `AnalyticsInfo.VersionInfo.DeviceFamily`
  - Identifica la familia del dispositivo
  - En Xbox devuelve: `Windows.Xbox`

- `EasClientDeviceInformation.SystemProductName`
  - Devuelve información del sistema o modelo (si está disponible)

---

## Código

```csharp
using Windows.System.Profile;
using Windows.Security.ExchangeActiveSyncProvisioning;

public class XboxDetect
{
    public static void Check()
    {
        var deviceInfo = new EasClientDeviceInformation();

        string family = AnalyticsInfo.VersionInfo.DeviceFamily;
        string product = deviceInfo.SystemProductName;

        System.Console.WriteLine($"Family: {family}");
        System.Console.WriteLine($"Product: {product}");

        if (family == "Windows.Xbox")
        {
            System.Console.WriteLine("Running on Xbox");
        }
    }
}