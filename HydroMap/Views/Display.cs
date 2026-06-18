using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using HydroMap.Controllers;
using HydroMap.Data.Models;

namespace HydroMap.Views
{
    public class Display
    {
        private RiverController riverController;
        private DamController damController;
        private LakeController lakeController;
        public Display() 
        { Input(); }
        private void ShowMenu()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string('-', 18)+"MENU"+ new string('-', 18));
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("1. List all rivers");
            Console.WriteLine("2. Add new river");
            Console.WriteLine("3. Update river");
            Console.WriteLine("4. Fetch river by ID");
            Console.WriteLine("5. Delete river by ID");
            Console.WriteLine("6. List all dams");
            Console.WriteLine("7. Add new dam");
            Console.WriteLine("8. Update dam");
            Console.WriteLine("9. Fetch dam by ID");
            Console.WriteLine("10. Delete dam by ID");
            Console.WriteLine("11. List all lakes");
            Console.WriteLine("12. Add new lake");
            Console.WriteLine("13. Update lake");
            Console.WriteLine("14. Fetch lake by ID");
            Console.WriteLine("15. Delete lake by ID");
            Console.WriteLine("16. Exit");
        }
        private int closeOperationId = 16;
        private void Input()
        {
            var operation = -1;
            do
            {
                ShowMenu();
                operation = int.Parse(Console.ReadLine());
                switch (operation)
                {
                    case 1:
                        ListAllRivers();
                        break;
                    case 2:
                        AddRiver();
                        break;
                    case 3:
                        UpdateRiver();
                        break;
                    case 4:
                        FetchRiver();
                        break;
                    case 5:
                        DeleteRiver();
                        break;
                    case 6:
                        ListAllDams();
                        break;
                    case 7:
                        AddDam();
                        break;
                    case 8:
                        UpdateDam();
                        break;
                    case 9:
                        FetchDam();
                        break;
                    case 10:
                        DeleteDam();
                        break;
                    case 11:
                        ListAllLakes();
                        break;
                    case 12:
                        AddLake();
                        break;
                    case 13:
                        UpdateLake();
                        break;
                    case 14:
                        FetchLake();
                        break;
                    case 15:
                        DeleteLake();
                        break;
                    default:
                        break;
                }
            } while (operation != closeOperationId);
        }
        private void AddRiver()
        {
            River river=new River();
            Console.WriteLine("Enter name: ");
            river.Name = Console.ReadLine();
            Console.WriteLine("Enter length: ");
            river.RiverLength = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter flow: ");
            river.Flow = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter high water season: ");
            river.HighWaterSeason = Console.ReadLine();
        }
        private void AddDam()
        {
            Dam dam = new Dam();
            Console.WriteLine("Enter name: ");
            dam.Name = Console.ReadLine();
            Console.WriteLine("Enter depth: ");
            dam.Depth = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter area: ");
            dam.Area = double.Parse(Console.ReadLine());
        }
        private void AddLake()
        {
            Lake lake =new Lake();
            Console.WriteLine("Enter name: ");
            lake.Name = Console.ReadLine();
            Console.WriteLine("Enter depth: ");
            lake.Depth = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter area: ");
            lake.Area = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter origin: ");
            lake.Origin = Console.ReadLine();
        }
        private void ListAllRivers()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string('-', 17) + "RIVERS" + new string('-', 17));
            Console.WriteLine(new string('-', 40));
            var rivers = riverController.GetAll();
            foreach (var river in rivers)
            {
                Console.WriteLine($"{river.Id} {river.Name} {river.RiverLength} {river.Flow} {river.HighWaterSeason}");
            }
        }
        private void ListAllDams()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string('-', 18) + "DAMS" + new string('-', 18));
            Console.WriteLine(new string('-', 40));
            var dams = damController.GetAll();
            foreach (var dam in dams)
            {
                Console.WriteLine($"{dam.Id} {dam.Name} {dam.Depth} {dam.Area}");
            }
        }
        private void ListAllLakes()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string('-', 18) + "LAKES" + new string('-', 17));
            Console.WriteLine(new string('-', 40));
            var lakes = lakeController.GetAll();
            foreach (var lake in lakes)
            {
                Console.WriteLine($"{lake.Id} {lake.Name} {lake.Depth} {lake.Area} {lake.Origin}");
            }
        }
        private void UpdateRiver()
        {
            Console.WriteLine("Enter ID to update: ");
            int id = int.Parse(Console.ReadLine());
            River river = riverController.GetById(id);
            if (river != null)
            {
                Console.WriteLine("Enter name: ");
                river.Name = Console.ReadLine();
                Console.WriteLine("Enter length: ");
                river.RiverLength = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter flow: ");
                river.Flow = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter high water season: ");
                river.HighWaterSeason = Console.ReadLine();
                riverController.Update(river);
            }
            else 
            { Console.WriteLine("River not found!"); }
        }
        private void UpdateDam()
        {
            Console.WriteLine("Enter ID to update: ");
            int id = int.Parse(Console.ReadLine());
            Dam dam = damController.GetById(id);
            if (dam != null)
            {
                Console.WriteLine("Enter name: ");
                dam.Name = Console.ReadLine();
                Console.WriteLine("Enter depth: ");
                dam.Depth = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter area: ");
                dam.Area = double.Parse(Console.ReadLine());
            }
            else
            { Console.WriteLine("Dam not found!"); }
        }
        private void UpdateLake()
        {
            Console.WriteLine("Enter ID to update: ");
            int id = int.Parse(Console.ReadLine());
            Lake lake = lakeController.GetById(id);
            if (lake != null)
            {
                Console.WriteLine("Enter name: ");
                lake.Name = Console.ReadLine();
                Console.WriteLine("Enter depth: ");
                lake.Depth = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter area: ");
                lake.Area = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter origin: ");
                lake.Origin = Console.ReadLine();
            }
            else
            { Console.WriteLine("Lake not found!"); }
        }
        private void FetchRiver()
        {
            Console.WriteLine("Enter ID to fetch:");
            int id = int.Parse(Console.ReadLine());
            River river=riverController.GetById(id);
            if (river != null) 
            {
                Console.WriteLine(new string('-', 40));
                Console.WriteLine("ID: " + river.Id);
                Console.WriteLine("Name: " + river.Name);
                Console.WriteLine("Length: " + river.RiverLength);
                Console.WriteLine("Flow: " + river.Flow);
                Console.WriteLine("High water season: " + river.HighWaterSeason);
                Console.WriteLine("Dams: " + string.Join(" ", river.Dams));
                Console.WriteLine("Lakes: " + string.Join(" ", river.Lakes));
                Console.WriteLine(new string('-', 40));
            }
        }
        private void FetchDam()
        {
            Console.WriteLine("Enter ID to fetch:");
            int id = int.Parse(Console.ReadLine());
            Dam dam = damController.GetById(id);
            if (dam != null)
            {
                Console.WriteLine(new string('-', 40));
                Console.WriteLine("ID: " + dam.Id);
                Console.WriteLine("Name: " + dam.Name);
                Console.WriteLine("Depth: " + dam.Depth);
                Console.WriteLine("Area: " + dam.Area);
                Console.WriteLine("River: " + dam.River);
                Console.WriteLine(new string('-', 40));
            }
        }
        private void FetchLake()
        {
            Console.WriteLine("Enter ID to fetch:");
            int id = int.Parse(Console.ReadLine());
            Lake lake = lakeController.GetById(id);
            if (lake != null)
            {
                Console.WriteLine(new string('-', 40));
                Console.WriteLine("ID: " + lake.Id);
                Console.WriteLine("Name: " + lake.Name);
                Console.WriteLine("Depth: " + lake.Depth);
                Console.WriteLine("Area: " + lake.Area);
                Console.WriteLine("Origin: " + lake.Origin);
                Console.WriteLine("River: " + lake.River);
                Console.WriteLine(new string('-', 40));
            }
        }
        private void DeleteRiver()
        {
            Console.WriteLine("Enter ID to delete:");
            int id = int.Parse(Console.ReadLine());
            riverController.Delete(id);
            Console.WriteLine("Done.");
        }
        private void DeleteDam()
        {
            Console.WriteLine("Enter ID to delete:");
            int id = int.Parse(Console.ReadLine());
            damController.Delete(id);
            Console.WriteLine("Done.");
        }
        private void DeleteLake()
        {
            Console.WriteLine("Enter ID to delete:");
            int id = int.Parse(Console.ReadLine());
            lakeController.Delete(id);
            Console.WriteLine("Done.");
        }
    }
}
