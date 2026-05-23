using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_LINQ_CI;

public static class ProductoData
{
    public static List<Producto> ObtenerProductos()
    {
        return new List<Producto>
        {
            new Producto { Id = 1,  Nombre = "Dell XPS 15",            Descripcion = "Laptop de alta gama con pantalla 4K",          Precio = 1299.99m, Stock = 15,  Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 2,  Nombre = "Logitech MX Master 3",   Descripcion = "Mouse ergonómico con receptor USB",            Precio = 29.99m,   Stock = 80,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 2, 20) },
            new Producto { Id = 3,  Nombre = "Keychron K2 Pro",        Descripcion = "Teclado con switches Cherry MX Blue",          Precio = 89.99m,   Stock = 40,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 1, 5) },
            new Producto { Id = 4,  Nombre = "LG 27UK850 4K",          Descripcion = "Monitor con pantalla UHD de 27 pulgadas",      Precio = 549.99m,  Stock = 12,  Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 5,  Nombre = "Sony WH-1000XM5",        Descripcion = "Auriculares inalámbricos con cancelación",     Precio = 199.99m,  Stock = 3,   Categoria = "Audio",          FechaCreacion = new DateTime(2025, 5, 18) },
            new Producto { Id = 6,  Nombre = "Logitech C920 Pro",      Descripcion = "Cámara web 1080p con micrófono integrado",     Precio = 74.99m,   Stock = 25,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 5, 20) },
            new Producto { Id = 7,  Nombre = "Samsung 970 EVO 1TB",    Descripcion = "Disco sólido de alta velocidad NVMe",          Precio = 119.99m,  Stock = 50,  Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 3, 22) },
            new Producto { Id = 8,  Nombre = "Samsung Galaxy Tab S9",  Descripcion = "Tablet con pantalla AMOLED 10 pulgadas",       Precio = 349.99m,  Stock = 7,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 3, 1) },
            new Producto { Id = 9,  Nombre = "HP LaserJet Pro",        Descripcion = "Impresora monocromática de alta velocidad",    Precio = 249.99m,  Stock = 18,  Categoria = "General",        FechaCreacion = new DateTime(2026, 4, 30) },
            new Producto { Id = 10, Nombre = "TP-Link Archer AX73",    Descripcion = "Router con soporte para WiFi 6 y 4 antenas",   Precio = 149.99m,  Stock = 22,  Categoria = "Electronica",          FechaCreacion = new DateTime(2026, 4, 10) },
            new Producto { Id = 11, Nombre = "Lenovo ThinkPad X1",     Descripcion = "Laptop delgada con pantalla táctil Full HD",   Precio = 899.99m,  Stock = 9,   Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 1, 14) },
            new Producto { Id = 12, Nombre = "JBL Flip 6",             Descripcion = "Bocina portátil resistente al agua",           Precio = 59.99m,   Stock = 60,  Categoria = "Audio",          FechaCreacion = new DateTime(2026, 5, 10) },
            new Producto { Id = 13, Nombre = "Seagate Backup Plus 2TB",Descripcion = "Disco duro externo USB 3.0",                   Precio = 89.99m,   Stock = 35,  Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 2, 11) },
            new Producto { Id = 14, Nombre = "Samsung Galaxy S23",     Descripcion = "Teléfono con pantalla OLED 6.5 pulgadas",      Precio = 699.00m,  Stock = 4,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 15, Nombre = "Cable HDMI Belkin 4K",   Descripcion = "Cable compatible con resolución 4K 60Hz",      Precio = 14.99m,   Stock = 200, Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 4, 19) },
            new Producto { Id = 16, Nombre = "Ergotron LX Monitor",    Descripcion = "Brazo articulado para monitor de escritorio",  Precio = 49.99m,   Stock = 30,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 2, 28) },
            new Producto { Id = 17, Nombre = "Blue Yeti USB Pro",      Descripcion = "Micrófono de condensador para streaming",      Precio = 139.99m,  Stock = 11,  Categoria = "Audio",          FechaCreacion = new DateTime(2026, 2, 20) },
            new Producto { Id = 18, Nombre = "ASUS ROG Zephyrus",      Descripcion = "Laptop gamer con GPU RTX 4060",                Precio = 1499.00m, Stock = 6,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 19, Nombre = "Herman Miller Aeron",    Descripcion = "Silla de oficina con soporte lumbar ajustable",Precio = 299.99m,  Stock = 20,  Categoria = "General",        FechaCreacion = new DateTime(2026, 1, 5) },
            new Producto { Id = 20, Nombre = "Anker USB-C Hub 7en1",   Descripcion = "Concentrador USB 3.0 con alimentación",        Precio = 34.99m,   Stock = 45,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 3, 15) },
            new Producto { Id = 21, Nombre = "Corsair Vengeance 16GB", Descripcion = "Módulo DDR5 5200MHz para laptop",              Precio = 79.99m,   Stock = 55,  Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 2, 1) },
            new Producto { Id = 22, Nombre = "NVIDIA RTX 4070 Ti",     Descripcion = "GPU de alto rendimiento para gaming",          Precio = 799.99m,  Stock = 2,   Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 1, 20) },
            new Producto { Id = 23, Nombre = "Corsair RM750x Gold",    Descripcion = "PSU modular certificada 80+ Gold",             Precio = 109.99m,  Stock = 17,  Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 1, 8) },
            new Producto { Id = 24, Nombre = "Intel Core i9-13900K",   Descripcion = "CPU de décima generación 12 núcleos",          Precio = 589.99m,  Stock = 5,   Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 4, 22) },
            new Producto { Id = 25, Nombre = "Acer Aspire 5",          Descripcion = "Laptop económica para estudiantes",            Precio = 450.00m,  Stock = 14,  Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 26, Nombre = "HyperX Cloud Alpha Pro", Descripcion = "Headset con sonido surround 7.1",              Precio = 89.75m,   Stock = 8,   Categoria = "Audio",          FechaCreacion = new DateTime(2026, 2, 14) },
            new Producto { Id = 27, Nombre = "Synology DS423+",        Descripcion = "Servidor de almacenamiento en red",            Precio = 379.99m,  Stock = 3,   Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 5, 18) },
            new Producto { Id = 28, Nombre = "Epson EF-100 Full HD",   Descripcion = "Proyector con pantalla de 1080p nativo",       Precio = 599.00m,  Stock = 7,   Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 3, 30) },
            new Producto { Id = 29, Nombre = "Cisco SG350 Switch",     Descripcion = "Switch de red con 24 puertos Gigabit",         Precio = 199.99m,  Stock = 10,  Categoria = "Electronica",          FechaCreacion = new DateTime(2026, 1, 31) },
            new Producto { Id = 30, Nombre = "Focusrite Scarlett Solo",Descripcion = "Interfaz de audio USB de 24 bits",             Precio = 119.51m,  Stock = 13,  Categoria = "Audio",          FechaCreacion = new DateTime(2026, 4, 7) },
            new Producto { Id = 31, Nombre = "LG Grabadora Bluray",    Descripcion = "Grabadora Blu-ray externa USB",                Precio = 79.00m,   Stock = 20,  Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 32, Nombre = "Reolink RLC-810A 4K",    Descripcion = "Cámara de seguridad con visión nocturna",      Precio = 129.99m,  Stock = 25,  Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 3, 9) },
            new Producto { Id = 33, Nombre = "SteelSeries QcK XXL",    Descripcion = "Pad de escritorio 900x400mm con RGB",          Precio = 39.99m,   Stock = 70,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 4, 5) },
            new Producto { Id = 34, Nombre = "Limpiador de Pantallas", Descripcion = "Kit de limpieza para monitores",               Precio = 12.99m,   Stock = 150, Categoria = "General",        FechaCreacion = new DateTime(2026, 2, 20) },
            new Producto { Id = 35, Nombre = "Lámpara LED BenQ",       Descripcion = "Luz de escritorio con cuello flexible",        Precio = 19.99m,   Stock = 90,  Categoria = "General",        FechaCreacion = new DateTime(2026, 5, 17) },
            new Producto { Id = 36, Nombre = "HP EliteBook 840 Pro",   Descripcion = "Laptop empresarial con lector de huellas",     Precio = 1099.99m, Stock = 8,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 37, Nombre = "Kingston DataTraveler",  Descripcion = "USB 3.2 de alta velocidad lectura 400MB/s",    Precio = 24.99m,   Stock = 100, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 2, 14) },
            new Producto { Id = 38, Nombre = "Cable de Red Cat6",      Descripcion = "Cable ethernet de 10 metros apantallado",      Precio = 9.99m,    Stock = 300, Categoria = "General",          FechaCreacion = new DateTime(2026, 4, 28) },
            new Producto { Id = 39, Nombre = "Anker PowerCore 20000",  Descripcion = "Power bank de alta capacidad carga rápida",    Precio = 49.99m,   Stock = 40,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 1, 9) },
            new Producto { Id = 40, Nombre = "Satechi Slim Hub Pro",   Descripcion = "Hub 7 en 1 con HDMI, USB y lector SD",         Precio = 44.99m,   Stock = 35,  Categoria = "Accesorios",     FechaCreacion = new DateTime(2026, 1, 22) },
            new Producto { Id = 41, Nombre = "Raspberry Pi 4 8GB",     Descripcion = "Computadora de placa única 8GB RAM",           Precio = 85.00m,   Stock = 15,  Categoria = "Electronica",    FechaCreacion = new DateTime(2026, 2, 9) },
            new Producto { Id = 42, Nombre = "Samsung G65B Curvo 34",  Descripcion = "Monitor ultrawide curvo con pantalla VA",      Precio = 749.99m,  Stock = 6,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 43, Nombre = "Yamaha AG06 MK2",        Descripcion = "Amplificador estéreo clase D 50W",             Precio = 159.99m,  Stock = 9,   Categoria = "Audio",          FechaCreacion = new DateTime(2026, 1, 13) },
            new Producto { Id = 44, Nombre = "Samsung Duo USB-C",      Descripcion = "Pendrive dual con doble conector USB-C",       Precio = 19.99m,   Stock = 85,  Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 3, 30) },
            new Producto { Id = 45, Nombre = "iFixit Pro Tech Kit",    Descripcion = "Set de destornilladores y herramientas",       Precio = 29.00m,   Stock = 50,  Categoria = "General",        FechaCreacion = new DateTime(2026, 1, 20) },
            new Producto { Id = 46, Nombre = "Ubiquiti UniFi AP Pro",  Descripcion = "Access point con doble banda 2.4 y 5GHz",      Precio = 89.99m,   Stock = 20,  Categoria = "Electronica",          FechaCreacion = new DateTime(2026, 4, 17) },
            new Producto { Id = 47, Nombre = "Apple MacBook Pro 14",   Descripcion = "Laptop con pantalla de alta fidelidad color",  Precio = 1350.75m, Stock = 5,   Categoria = "Electronica",    FechaCreacion = new DateTime(2022, 12, 20) },
            new Producto { Id = 48, Nombre = "Arturia MiniLab MK3",    Descripcion = "Teclado MIDI 49 teclas con pads",              Precio = 179.99m,  Stock = 7,   Categoria = "Audio",          FechaCreacion = new DateTime(2026, 5, 01) },
            new Producto { Id = 49, Nombre = "APC Back-UPS 1500VA",    Descripcion = "Sistema de alimentación ininterrumpida",       Precio = 189.00m,  Stock = 12,  Categoria = "General",        FechaCreacion = new DateTime(2026, 1, 3) },
            new Producto { Id = 50, Nombre = "QNAP TS-233 NAS",        Descripcion = "NAS para almacenamiento doméstico 2 bahías",   Precio = 239.99m,  Stock = 4,   Categoria = "Almacenamiento", FechaCreacion = new DateTime(2026, 2, 24) },

        };
    }

}
