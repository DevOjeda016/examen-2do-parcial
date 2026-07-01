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
        new() { Id = 1, Name = "Audífonos Inalámbricos NovaBeat X2", Description = "Audífonos inalámbricos con cancelación de ruido activa y 30 horas de batería.", Price = 899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-1/600/400", CategoryId = 1 },
        new() { Id = 2, Name = "Bocina Portátil PulseWave Mini", Description = "Bocina Bluetooth resistente al agua (IPX6) con 12 horas de batería.", Price = 549.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-2/600/400", CategoryId = 1 },
        new() { Id = 3, Name = "Micrófono USB StreamCast Pro", Description = "Micrófono de condensador USB con soporte antivibración incluido.", Price = 1299.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-3/600/400", CategoryId = 1 },
        new() { Id = 4, Name = "Audífonos Gamer SonicPulse GX", Description = "Audífonos con sonido envolvente 7.1 y micrófono retráctil.", Price = 749.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-4/600/400", CategoryId = 1 },
        new() { Id = 5, Name = "Mouse Inalámbrico OrbitLite M1", Description = "Mouse ergonómico de 2.4GHz con sensor óptico de 1600 DPI.", Price = 399.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-5/600/400", CategoryId = 2 },
        new() { Id = 6, Name = "Teclado Mecánico KeyForge TKL", Description = "Teclado mecánico tamaño TKL con switches rojos e iluminación RGB.", Price = 1099.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-6/600/400", CategoryId = 2 },
        new() { Id = 7, Name = "Hub USB-C ConnectAll 7-en-1", Description = "Hub USB-C con HDMI, lector de tarjetas y 3 puertos USB 3.0.", Price = 649.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-7/600/400", CategoryId = 2 },
        new() { Id = 8, Name = "Base Enfriadora CoolBase Slim", Description = "Base enfriadora para laptop con dos ventiladores silenciosos.", Price = 499.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-8/600/400", CategoryId = 2 },
        new() { Id = 9, Name = "Control Inalámbrico GameGrip Pro", Description = "Control inalámbrico compatible con PC y consolas, doble vibración.", Price = 899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-9/600/400", CategoryId = 3 },
        new() { Id = 10, Name = "Mousepad XL ArenaGlow RGB", Description = "Mousepad extendido con iluminación RGB perimetral.", Price = 349.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-10/600/400", CategoryId = 3 },
        new() { Id = 11, Name = "Soporte para Audífonos StandUp Neo", Description = "Soporte de escritorio con base antideslizante y puerto USB.", Price = 249.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-11/600/400", CategoryId = 3 },
        new() { Id = 12, Name = "Volante para Carreras TurboWheel Lite", Description = "Volante con force feedback y pedales para juegos de carreras.", Price = 1899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-12/600/400", CategoryId = 3 },
        new() { Id = 13, Name = "Smartband FitPulse Band 2", Description = "Banda inteligente con monitor de ritmo cardiaco y notificaciones.", Price = 699.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-13/600/400", CategoryId = 4 },
        new() { Id = 14, Name = "Reloj Inteligente ChronoFit Active", Description = "Smartwatch con GPS, resistencia al agua y 7 días de batería.", Price = 1599.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-14/600/400", CategoryId = 4 },
        new() { Id = 15, Name = "Audífonos de Hueso BoneSound Run", Description = "Audífonos de conducción ósea para correr, no bloquean el oído.", Price = 999.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-15/600/400", CategoryId = 4 },
        new() { Id = 16, Name = "Anillo Inteligente PulseRing Mini", Description = "Anillo inteligente con seguimiento de sueño y actividad.", Price = 2199.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-16/600/400", CategoryId = 4 }
    ];
}
