using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gawayen_FinalExam_Prob1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dictionary<string, string> Aliases = new Dictionary<string, string>();
            Dictionary<string, string> Location = new Dictionary<string, string>();

            string userName = "Conan Edogawa";
            string userAliases = "Shinchi Kudo";
            string organization = "Black Organization";

            int choice = 0;

            Aliases.Add("Ano Kata", "Renya Karasuma");
            Location.Add("Ano Kata", "New york");

            Aliases.Add("Rum", "Kanenori Wakita");
            Location.Add("Rum", "London");

            Aliases.Add("Gin", "Silver Hair");
            Location.Add("Gin", "Tokyo");

            Aliases.Add("Vermouth", "Sharon Vineyard");
            Location.Add("Vermouth", "Los Angeles");

            Aliases.Add("Vodka", "Managerial Secretary");
            Location.Add("Vodka", "Tokyo");

            Aliases.Add("Chianti", "Professional Sniper");
            Location.Add("Chianti", "Kyoto");

            Aliases.Add("Korn", "Chianti's Partner");
            Location.Add("Korn", "Kyoto");

            Aliases.Add("Kir", "Rena Mizunashi");
            Location.Add("Kir", "Shanghai");

            Aliases.Add("Bourbon", "Rei Furuya");
            Location.Add("Bourbon", "Paris");

            //Aliases.Add("Tequilla", "Rei Furuya");
            //Location.Add("Tequila", "Osaka");

            Console.WriteLine($"Welcome to the {organization} Tracking System.");
            Console.WriteLine("By Doctor Hiroshi Agasa");
            Console.WriteLine($"Logged in as {userName} Alias {userAliases}");
            Console.WriteLine(" ");

            do
            {
                Console.WriteLine("\t***DATABASE***");
                Console.WriteLine("\tCODENAME\tALIAS\t\tLOCATION");

                foreach (var item in Aliases)
                {
                    string codename = item.Key;
                    string alias = item.Value.Trim();

                    string location = Location.ContainsKey(codename) ? Location[codename] : "NO LOCATION DATA";

                    Console.WriteLine($"\t{codename,-15}{alias,-20}\t{location}");
                }
                Console.WriteLine("OPTIONS:");
                Console.WriteLine("[1] Add new record.");
                Console.WriteLine("[2] Edit record.");
                Console.WriteLine("[3] Remove record.");
                Console.WriteLine("[4] Exit the system.");
                Console.WriteLine();
                Console.Write("INPUT: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("\n[Invalid input. Please enter a number.]");
                    choice = 0;
                    continue;
                }

                if (choice == 1)
                {
                    Console.Write("\nEnter the Code Name to add: ");
                    string codename = Console.ReadLine();

                    if (Aliases.ContainsKey(codename))
                    {
                        Console.WriteLine("\n[ERROR: Code Name already exists. Please try again.]");
                    }
                    else
                    {
                        Console.Write("Enter the Alias: ");
                        string alias = Console.ReadLine();
                        Console.Write("Enter the Location: ");
                        string location = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(codename) || string.IsNullOrWhiteSpace(alias) || string.IsNullOrWhiteSpace(location))
                        {
                            Console.WriteLine("\n[ERROR: Codename, Alias, or Location cannot be empty.]");
                        }
                        else
                        {
                            Aliases.Add(codename, alias);
                            Location.Add(codename, location);
                            Console.WriteLine($"\n[SUCCESS: {codename} added successfully with location {location}.]");
                        }
                    }
                }
                else if (choice == 2)
                {
                    Console.Write("\nEnter the Code Name you want to modify: ");
                    string codenameToEdit = Console.ReadLine();

                    if (Aliases.ContainsKey(codenameToEdit))
                    {
                        Console.WriteLine(" ");
                        Console.Write(" ALIAS [A] or  Location [L]? ");
                        string AorL = Console.ReadLine()?.ToUpper();

                        if (AorL == "A")
                        {
                            Console.Write($"Enter the NEW Alias for {codenameToEdit} (Current: {Aliases[codenameToEdit]}): ");
                            string newAlias = Console.ReadLine();

                            if (!string.IsNullOrWhiteSpace(newAlias))
                            {
                                Aliases[codenameToEdit] = newAlias;
                                Console.WriteLine($"\n[SUCCESS: Alias for {codenameToEdit} updated to {newAlias}.]");
                            }
                            else
                            {
                                Console.WriteLine("\n[No change made: New Alias cannot be empty.]");
                            }
                        }
                        else if (AorL == "L")
                        {
                            string currentLocation = Location.ContainsKey(codenameToEdit) ? Location[codenameToEdit] : "N/A";
                            Console.Write($"Enter the NEW Location for {codenameToEdit} (Current: {currentLocation}): ");
                            string newLocation = Console.ReadLine();

                            if (!string.IsNullOrWhiteSpace(newLocation))
                            {
                                Location[codenameToEdit] = newLocation;
                                Console.WriteLine($"\n[SUCCESS: Location for {codenameToEdit} updated to {newLocation}.]");
                            }
                            else
                            {
                                Console.WriteLine("\n[No change made: New Location cannot be empty.]");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\n[Invalid option. Please enter 'A' or 'L'.]");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"\n[ERROR: Code Name '{codenameToEdit}' not found.]");
                    }
                }

                else if (choice == 3)
                {
                    Console.Write("\nEnter Code Name to delete: ");
                    string codename = Console.ReadLine();

                    bool removedAlias = Aliases.Remove(codename);
                    Location.Remove(codename);

                    if (removedAlias)
                    {
                        Console.WriteLine($"\n[SUCCESS: {codename} successfully removed from the {organization}'s database.]");
                    }
                    else
                    {
                        Console.WriteLine($"\n[ERROR: Code Name '{codename}' not found. Cannot delete.]");
                    }
                }

                else if (choice == 4)
                {
                    Console.WriteLine("\nSystem Shutting Down.");
                }
                else
                {
                    Console.WriteLine("\n[Invalid choice]");
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 4);
        }
    }
}