using CelularPOO.Models;

Console.WriteLine("=== Sistema de Smartphones ===");

// Nokia
Smartphone nokia = new Nokia(
    numero: "11999999999",
    modelo: "Nokia G20",
    imei: "111111111111111",
    memoria: 64
);

nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("WhatsApp");

Console.WriteLine();

// iPhone
Smartphone iphone = new Iphone(
    numero: "11888888888",
    modelo: "iPhone 14",
    imei: "222222222222222",
    memoria: 128
);

iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");
