using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_Practico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir) 
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ DE DESAFÍOS C# ===");
                Console.WriteLine("1. El Validador de Seguridad");
                Console.WriteLine("2. El Clonador de Imágenes (FileStream)");
                Console.WriteLine("3. El Buscador de Archivos Pesados");
                Console.WriteLine("4. Salir");
                Console.Write("\nSelecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        EjecutarDesafio1();
                        break;
                    case "2":
                        EjecutarDesafio2();
                        break;
                    case "3":
                        EjecutarDesafio3();
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presiona una tecla para reintentar.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void EjecutarDesafio1()
        {
            Console.Clear();
            Console.WriteLine("--- Validador de Seguridad ---");
            Console.WriteLine("Ingresa los datos en formato (usuario;clave):");
            string entrada = Console.ReadLine();

            if (entrada.Contains(";"))
            {
                string[] partes = entrada.Split(';');
                string clave = partes[1];

                if (clave.Contains("123"))
                {
                    using (StreamWriter sw = new StreamWriter("seguridad.txt", true))
                    {
                        sw.WriteLine($"{DateTime.Now}: Clave Débil detectada");
                    }
                    Console.WriteLine("\n[ALERTA] Clave insegura. Registrado en seguridad.txt");
                }
                else
                {
                    Console.WriteLine("\n[OK] Clave segura.");
                }
            }
            else
            {
                Console.WriteLine("Formato incorrecto.");
            }
            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }

        static void EjecutarDesafio2()
        {
            Console.Clear();
            Console.WriteLine("--- Clonador de Imágenes (Byte a Byte) ---");

            string origen = "avatar.jpg";
            string destino = "respaldo.jpg";

            if (!File.Exists(origen))
            {
                Console.WriteLine("Error: Asegúrate de que 'avatar.jpg' esté en la carpeta del programa.");
            }
            else
            {
                try
                {
                    using (FileStream fsOrigen = new FileStream(origen, FileMode.Open, FileAccess.Read))
                    using (FileStream fsDestino = new FileStream(destino, FileMode.Create, FileAccess.Write))
                    {
                        byte[] buffer = new byte[1024]; // Buffer de 1KB
                        int bytesLeidos;

                        while ((bytesLeidos = fsOrigen.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fsDestino.Write(buffer, 0, bytesLeidos);
                        }
                    }
                    Console.WriteLine("¡Éxito! Imagen copiada byte a byte como 'respaldo.jpg'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrió un error: " + ex.Message);
                }
            }
            Console.WriteLine("\nPresiona cualquier tecla para volver...");
            Console.ReadKey();
        }

        static void EjecutarDesafio3()
        {
            Console.Clear();
            Console.WriteLine("--- Buscador de Archivos Pesados (>5KB) ---");
            Console.WriteLine("Ingresa la ruta completa de la carpeta a inspeccionar:");
            string ruta = Console.ReadLine();

            if (Directory.Exists(ruta))
            {
                string[] archivos = Directory.GetFiles(ruta);
                int eliminados = 0;

                foreach (string archivo in archivos)
                {
                    FileInfo info = new FileInfo(archivo);

                    // 5KB = 5 * 1024 bytes = 5120
                    if (info.Length > 5120)
                    {
                        try
                        {
                            Console.WriteLine($"Eliminando: {info.Name} ({info.Length / 1024} KB)");
                            info.Delete();
                            eliminados++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"No se pudo borrar {info.Name}: {ex.Message}");
                        }
                    }
                }
                Console.WriteLine($"\nProceso terminado. Archivos eliminados: {eliminados}");
            }
            else
            {
                Console.WriteLine("La ruta no existe.");
            }
            Console.WriteLine("\nPresiona cualquier tecla para volver...");
            Console.ReadKey();
        }
    }
}
