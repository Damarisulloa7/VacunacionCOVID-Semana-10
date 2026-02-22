using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCOVID
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE VACUNACIÓN COVID-19 ===\n");

            // 1. Crear conjunto de 500 ciudadanos (usando HashSet)
            HashSet<int> todosCiudadanos = new HashSet<int>();
            for (int i = 1; i <= 500; i++)
            {
                todosCiudadanos.Add(i);
            }

            // 2. Crear conjunto de 75 vacunados con Pfizer (IDs aleatorios)
            HashSet<int> vacunadosPfizer = new HashSet<int>();
            Random random = new Random();
            while (vacunadosPfizer.Count < 75)
            {
                int id = random.Next(1, 501);
                vacunadosPfizer.Add(id);
            }

            // 3. Crear conjunto de 75 vacunados con AstraZeneca (IDs aleatorios, diferentes de Pfizer)
            HashSet<int> vacunadosAstraZeneca = new HashSet<int>();
            while (vacunadosAstraZeneca.Count < 75)
            {
                int id = random.Next(1, 501);
                // Evitar duplicados con Pfizer (una persona no puede tener dos vacunas diferentes)
                if (!vacunadosPfizer.Contains(id))
                {
                    vacunadosAstraZeneca.Add(id);
                }
            }

            // 4. Mostrar información básica
            Console.WriteLine($"Total de ciudadanos: {todosCiudadanos.Count}");
            Console.WriteLine($"Vacunados Pfizer: {vacunadosPfizer.Count}");
            Console.WriteLine($"Vacunados AstraZeneca: {vacunadosAstraZeneca.Count}");
            Console.WriteLine("\n--- LISTADOS SOLICITADOS ---\n");

            // 5. Aplicar operaciones de conjuntos

            // Ciudadanos que NO se han vacunado (todos - (Pfizer ∪ AstraZeneca))
            HashSet<int> vacunadosTotales = new HashSet<int>(vacunadosPfizer);
            vacunadosTotales.UnionWith(vacunadosAstraZeneca);
            HashSet<int> noVacunados = new HashSet<int>(todosCiudadanos);
            noVacunados.ExceptWith(vacunadosTotales);

            Console.WriteLine($"Ciudadanos NO vacunados: {noVacunados.Count}");
            Console.WriteLine("IDs (primeros 20): " + string.Join(", ", noVacunados.Take(20)) + "...\n");

            // Ciudadanos con AMBAS DOSIS (intersección - en este caso es vacío porque nadie tiene dos vacunas diferentes)
            HashSet<int> ambasDosis = new HashSet<int>(vacunadosPfizer);
            ambasDosis.IntersectWith(vacunadosAstraZeneca);
            Console.WriteLine($"Ciudadanos con ambas dosis (misma persona con dos vacunas diferentes): {ambasDosis.Count}");
            Console.WriteLine("(En este conjunto ficticio, nadie tiene dos vacunas diferentes)\n");

            // Para efectos del ejercicio, consideraremos "ambas dosis" como los vacunados que tienen esquema completo
            // Como en este caso cada persona tiene UNA SOLA vacuna, no hay personas con ambas dosis de diferentes marcas

            // Ciudadanos que SOLO tienen Pfizer (Pfizer - AstraZeneca)
            HashSet<int> soloPfizer = new HashSet<int>(vacunadosPfizer);
            soloPfizer.ExceptWith(vacunadosAstraZeneca);
            Console.WriteLine($"Ciudadanos con SOLO Pfizer: {soloPfizer.Count}");
            Console.WriteLine("IDs (primeros 20): " + string.Join(", ", soloPfizer.Take(20)) + "...\n");

            // Ciudadanos que SOLO tienen AstraZeneca (AstraZeneca - Pfizer)
            HashSet<int> soloAstraZeneca = new HashSet<int>(vacunadosAstraZeneca);
            soloAstraZeneca.ExceptWith(vacunadosPfizer);
            Console.WriteLine($"Ciudadanos con SOLO AstraZeneca: {soloAstraZeneca.Count}");
            Console.WriteLine("IDs (primeros 20): " + string.Join(", ", soloAstraZeneca.Take(20)) + "...\n");

            // Verificación de que no hay solapamiento (opcional)
            Console.WriteLine("\n--- VERIFICACIÓN DE CONJUNTOS DISJUNTOS ---");
            Console.WriteLine($"¿Pfizer y AstraZeneca son disjuntos? {!vacunadosPfizer.Intersect(vacunadosAstraZeneca).Any()}");
        }
    }
}