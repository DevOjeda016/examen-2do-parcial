using CircuitoMX.Api.Models;

namespace CircuitoMX.Api.Data;

public static class CircuitoMXSeedData
{
    public static readonly Category[] Categories =
    [
        new() { Id = 1, Name = "Audio" },
        new() { Id = 2, Name = "Cómputo" },
        new() { Id = 3, Name = "Gaming" },
        new() { Id = 4, Name = "Wearables" }
    ];

    public static readonly Product[] Products =
    [
        new() { Id = 1, Name = "Audífonos Inalámbricos NovaBeat X2", Description = "Audífonos inalámbricos con cancelación de ruido activa y 30 horas de batería.", Price = 899.00m, ImageUrl = "/Audífonos%20Inalámbricos%20NovaBeat%20X2.webp", CategoryId = 1 },
        new() { Id = 2, Name = "Bocina Portátil PulseWave Mini", Description = "Bocina Bluetooth resistente al agua (IPX6) con 12 horas de batería.", Price = 549.00m, ImageUrl = "/Bocina%20Portátil%20PulseWave%20Mini.webp", CategoryId = 1 },
        new() { Id = 3, Name = "Micrófono USB StreamCast Pro", Description = "Micrófono de condensador USB con soporte antivibración incluido.", Price = 1299.00m, ImageUrl = "/Micrófono%20USB%20StreamCast%20Pro.webp", CategoryId = 1 },
        new() { Id = 4, Name = "Audífonos Gamer SonicPulse GX", Description = "Audífonos con sonido envolvente 7.1 y micrófono retráctil.", Price = 749.00m, ImageUrl = "/Audífonos%20Gamer%20SonicPulse%20GX.webp", CategoryId = 1 },
        new() { Id = 5, Name = "Mouse Inalámbrico OrbitLite M1", Description = "Mouse ergonómico de 2.4GHz con sensor óptico de 1600 DPI.", Price = 399.00m, ImageUrl = "/Mouse%20Inalámbrico%20OrbitLite%20M1.webp", CategoryId = 2 },
        new() { Id = 6, Name = "Teclado Mecánico KeyForge TKL", Description = "Teclado mecánico tamaño TKL con switches rojos e iluminación RGB.", Price = 1099.00m, ImageUrl = "/Teclado%20Mecánico%20KeyForge%20TKL.webp", CategoryId = 2 },
        new() { Id = 7, Name = "Hub USB-C ConnectAll 7-en-1", Description = "Hub USB-C con HDMI, lector de tarjetas y 3 puertos USB 3.0.", Price = 649.00m, ImageUrl = "/Hub%20USB-C%20ConnectAll%207-en-1.webp", CategoryId = 2 },
        new() { Id = 8, Name = "Base Enfriadora CoolBase Slim", Description = "Base enfriadora para laptop con dos ventiladores silenciosos.", Price = 499.00m, ImageUrl = "/Base%20Enfriadora%20CoolBase%20Slim.webp", CategoryId = 2 },
        new() { Id = 9, Name = "Control Inalámbrico GameGrip Pro", Description = "Control inalámbrico compatible con PC y consolas, doble vibración.", Price = 899.00m, ImageUrl = "/Control%20Inalámbrico%20GameGrip%20Pro.webp", CategoryId = 3 },
        new() { Id = 10, Name = "Mousepad XL ArenaGlow RGB", Description = "Mousepad extendido con iluminación RGB perimetral.", Price = 349.00m, ImageUrl = "/Mousepad%20XL%20ArenaGlow%20RGB.webp", CategoryId = 3 },
        new() { Id = 11, Name = "Soporte para Audífonos StandUp Neo", Description = "Soporte de escritorio con base antideslizante y puerto USB.", Price = 249.00m, ImageUrl = "/Soporte%20para%20Audífonos%20StandUp%20Neo.webp", CategoryId = 3 },
        new() { Id = 12, Name = "Volante para Carreras TurboWheel Lite", Description = "Volante con force feedback y pedales para juegos de carreras.", Price = 1899.00m, ImageUrl = "/Volante%20para%20Carreras%20TurboWheel%20Lite.webp", CategoryId = 3 },
        new() { Id = 13, Name = "Smartband FitPulse Band 2", Description = "Banda inteligente con monitor de ritmo cardiaco y notificaciones.", Price = 699.00m, ImageUrl = "/Smartband%20FitPulse%20Band%202.webp", CategoryId = 4 },
        new() { Id = 14, Name = "Reloj Inteligente ChronoFit Active", Description = "Smartwatch con GPS, resistencia al agua y 7 días de batería.", Price = 1599.00m, ImageUrl = "/Reloj%20Inteligente%20ChronoFit%20Active.webp", CategoryId = 4 },
        new() { Id = 15, Name = "Audífonos de Hueso BoneSound Run", Description = "Audífonos de conducción ósea para correr, no bloquean el oído.", Price = 999.00m, ImageUrl = "/Audífonos%20de%20Hueso%20BoneSound%20Run.webp", CategoryId = 4 },
        new() { Id = 16, Name = "Anillo Inteligente PulseRing Mini", Description = "Anillo inteligente con seguimiento de sueño y actividad.", Price = 2199.00m, ImageUrl = "/Anillo%20Inteligente%20PulseRing%20Mini.webp", CategoryId = 4 }
    ];
}
