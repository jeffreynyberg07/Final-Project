// Final Project: "Be a Pet Sitter!" game.
// Jeffrey Nyberg

using System;

class PetGame
{
    public static void Main()
    {
        // Starting lists that are essential
        string[] Pet_Species = ["Dog", "Cat", "Bunny", "Rat", "Guinea Pig", "Bird", "Fish"];
        
        string[] Pet_Art = ["""
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⠤⠶⣶⣶⣶⡒⠶⣄⡀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⠀⢠⡞⠁⠀⠀⠘⡿⠛⠻⣆⠹⡏⢱⡄⠀⠀
        ⠀⠀⠀⠀⠀⠀⢀⣠⣿⣷⣤⠀⠀⠀⠀⢠⡶⣮⠀⡇⢸⠃⠀⠀
        ⠀⠀⠀⠀⠀⠀⡏⣄⢻⡏⠁⣀⣄⠀⠀⠘⠉⠙⢧⡇⣿⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⣧⢻⣄⠱⡈⣿⠟⠀⢠⣶⣶⠀⠀⢹⣾⡧⠀⠀
        ⠀⠀⠀⠀⠀⠀⢻⡄⠉⠙⠻⡇⡆⠀⠀⠙⢿⠴⣲⡏⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⠀⠉⠉⢙⣶⣤⡗⠒⠀⠚⠓⠊⠹⣷⠀⠀⠀⠀
        ⠀⢀⣀⠀⠀⠀⠀⣠⡞⠉⠟⠀⠀⠀⠀⠀⠀⠀⠀⢿⡇⠀⠀⠀
        ⣴⡷⢋⣴⠆⢀⣾⢻⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⠀⠀⠀
        ⠈⢀⣾⠁⢠⠟⠁⠈⢿⣆⠀⠀⠀⢀⣀⠀⠀⠀⠀⢈⢻⠀⠀⠀
        ⠀⢸⣿⢀⡟⠀⠀⠀⢸⣿⣦⠀⠀⠈⡟⠀⠀⠀⣠⡿⠀⢇⠀⠀
        ⠀⠘⣿⣼⡇⠀⠀⠀⣼⣿⣿⠀⠀⠀⣧⣀⣤⣾⣿⠀⠀⢸⡀⠀
        ⠀⠀⠹⣿⣧⣠⣶⣶⣿⣿⣿⠆⠀⢀⣼⡿⠟⠉⡼⠀⠠⠾⢧⡀
        ⠀⠀⠀⠈⠻⡉⢀⠀⣄⢈⡇⠀⠛⠋⢁⢣⠀⠀⠱⣤⡀⣳⢱⣹
        ⠀⠀⠀⠀⠀⠉⠉⠁⠉⠁⠙⠲⠤⠼⠼⠟⠀⠀⠀⠀⠉⠉⠉⠀
        """, """
                   ／＞　 フ
                   | 　_　_| 
                 ／` ミ＿xノ 
                /　　　　 |
               /　 ヽ　　 ﾉ
              │　　|　|　|
         ／￣|　　 |　|　|
         (￣ヽ＿_ヽ_)__)
         ＼二)
        """, """
        ⠀⠀⠀⠀⠀⠀⢀⡴⢲⡄⠀⠀⠀⢀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⢀⡞⠀⠀⡇⠀⢀⡴⠋⠁⢸⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⣸⠁⠀⠀⡇⣠⠟⠀⠀⠀⣼⣠⣤⣤⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⣿⠀⢠⢤⡿⠃⣀⠀⢀⡞⠉⠁⠀⠀⠈⠙⠶⡄⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⣻⣰⡏⣼⢁⡴⠋⣰⠋⠀⠀⠀⠀⠀⠀⠀⠀⠹⡄⣀⡀⠀⠀⠀⠀
        ⠀⠀⠀⢀⡾⠋⠉⠁⠀⠙⠁⠞⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⡈⢷⠀⠀⠀⠀
        ⠀⠀⠀⣼⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠄⠀⠀⠀⠀⠀⠀⠀⢀⣧⡾⠁⠀⠀⠀
        ⠀⠀⠀⡏⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠄⠀⠀⠀⠀⠀⠀⠀⣾⠃⠀⠀⠀⠀⠀
        ⠀⠀⠀⣹⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⠁⠀⠀⡀⠀⠀⢰⡾⠋⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⢻⡇⣀⡀⠀⠺⣿⠇⠀⣀⣤⣄⣀⣠⣬⣥⣤⠾⠛⠁⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠉⠛⠓⠂⠤⠤⠖⠊⠉⠉⠉⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        """, """
        
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣏⡦⠤⣤⠽⠤⡄
        ⡴⠋⠙⢦⠀⠀⠀⠀⠀⣀⡤⠤⠣⢈⠇⠀⠁⣠⡿⡄
        ⠀⠀⣠⠏⠀⠀⡠⠂⠉⠀⠀⠀⠀⠀⢀⡀⠈⠀⠀⠈
        ⡴⠋⠀⠀⠀⡔⠀⠀⠀⠀⠀⡀⠀⡰⣯⡀⠀⠀⠀⠀
        ⡇⠀⠀⠀⢰⠁⠀⠀⠀⠀⠀⡹⠂⢽⠎⠁⠀⠀⠀⠀
        ⢳⠀⠀⠀⠃⣴⠀⠀⢀⡠⠊⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠙⢦⣤⣤⣬⡷⣣⠌⣁⠐⠋⠂⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⠀⠀⠉⠈⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        """, """
        
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⣰⣴⣦⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⣠⣖⠶⣤⣴⠚⠛⠍⡠⢌⠉⠙⠳⣦⡤⠖⣲⣄⠀⠀⠀
        ⠀⢀⣤⡿⢉⣹⣌⠈⠀⢀⠌⠀⠀⠡⡀⠀⠁⣠⣟⡉⢿⣤⡀⠀
        ⠀⠸⣇⡀⠘⢩⠊⢀⡀⢸⠀⠀⠀⠀⡧⢀⡀⠑⢜⠃⢀⣨⠇⠀
        ⠀⠀⢠⠏⠑⠁⠀⣿⡟⡘⠀⠀⠀⠀⢣⢻⣿⠀⠈⠪⡹⡇⠀⠀
        ⠀⢠⡿⠁⠀⠀⠀⢀⠜⠀⠀⠀⠀⠀⠀⠡⡀⠀⠀⠀⠈⢹⡄⠀
        ⠀⣾⣇⠀⠀⣀⠔⠁⠀⠀⢠⣌⣩⡆⠀⠀⠈⠢⣀⠀⠀⢸⢷⠀
        ⢠⡇⢳⡉⠁⠀⠀⠀⠀⠀⣀⣹⣏⣀⠀⠀⠀⠀⠀⠈⢁⡾⢸⡆
        ⢸⢡⠀⠑⢤⡀⠀⠀⠀⠀⠀⠉⠉⠀⠀⠀⠀⠀⢀⡠⠚⠀⡌⡇
        ⢸⡄⢣⠀⠀⠈⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠁⠀⠀⡘⢀⡇
        ⠈⣯⢦⣷⣶⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣶⢾⣔⣽⠁
        ⠀⠈⠿⣮⠀⢓⠢⣂⡀⢩⡀⠐⠂⢈⡼⢀⣀⡴⡺⠁⣰⡿⠁⠀
        ⠀⠀⠀⠈⠓⠛⠉⠹⠿⠿⠛⠛⠛⠛⠿⠷⠏⠉⠛⠚⠁⠀⠀⠀

        """, """
        ⠀⠀⠀⠀⢀⣠⠤⢤⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⡴⠋⠀⠀⠀⠹⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⣰⢟⣭⡗⡆⠀⠀⠀⢀⡧⢶⡖⠦⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠙⢼⣛⡧⠟⠀⠀⠀⠘⢆⣿⣟⣠⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⣸⠁⠀⠀⡠⠖⢦⡀⠀⠠⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⡇⠀⠀⠈⡇⠀⣰⠃⠀⠈⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⢳⠀⠀⠀⠹⡤⠇⠀⠀⠀⠱⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⢸⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⣸⠀⠀⠀⠀⠀⢀⠄⠀⠀⠀⠘⢦⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⡇⠀⠀⠀⠀⠀⢸⠀⠀⠀⠀⠀⠀⠙⠦⣄⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⢳⠀⠀⠀⠀⠀⠈⠢⣄⠀⠀⠀⠀⠀⠀⠀⠉⠓⠆⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠈⣇⠀⠀⠀⠀⠀⠀⠀⠉⠒⠤⠤⠤⠴⠂⠀⣀⡀⠉⠉⠓⠒⠒⠒⠋⠙⠒⠒⠒⠒⠒⡆
        ⠀⠀⠀⠙⢆⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡀⠈⠉⠉⠉⠉⠑⠒⠤⣄⣀⣀⡀⠀⠀⡇
        ⠀⣠⣴⣶⣶⣗⠒⠲⠤⠴⠒⠦⣄⣀⣀⣠⠴⠊⠉⠉⠉⠉⠓⠒⠒⠦⠤⣀⣀⡀⠉⠁⠀⡇
        ⠀⠙⠋⠉⠀⠀⠀⠀⠀⣰⡶⠟⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠉⠉⠚⠁
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⡀⠀⠀⠀⠀⠀⠀

        """, """
        ⠀⠀⢀⣠⣤⣤⣀⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
        ⢀⡼⠋⠁⣠⣄⡀⠈⢹⡗⢦⣤⠶⠛⢳⡄⠀⠀⠀⠀⠀⠀
        ⢸⠁⠀⠘⣧⣨⠇⠀⣸⠁⠀⠈⠳⣄⠀⠹⡆⠀⠀⠀⠀⠀
        ⢸⡓⠶⠆⠀⠀⠀⣰⠋⠀⢀⡿⠀⠘⢧⡀⠹⣆⠀⠀⠀⠀
        ⠘⣧⣀⣀⣠⡴⠞⠁⠀⠙⠉⠀⠀⡆⠈⢧⠀⢙⡆⠀⠀⠀
        ⠀⠘⣏⠁⠀⠀⢀⡿⠀⠀⠀⠒⠚⠁⠀⢸⡟⠋⠀⠀⠀⠀
        ⠀⠀⠙⣦⠀⠐⠚⠃⠀⢰⡆⠀⠀⣴⠀⠈⣧⣀⠀⠀⠀⠀
        ⠀⠀⠀⠈⠳⢦⣀⠐⠛⠋⠀⠐⠒⠋⠀⢀⡀⠉⠙⠓⢲⡄
        ⠀⠀⠀⠀⠀⠀⠉⠓⠶⠤⣤⣤⡀⠀⢤⠈⠙⠓⠀⠀⣠⡇
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⡄⠈⠓⠀⣠⠖⠋⠁⠀
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣧⠀⠀⣰⠏⠀⠀⠀⠀
        ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠛⠚⠁⠀⠀⠀⠀⠀
        """];
        // Pet Art came from: https://emojicombos.com/
        // Pet_Species and Pet_Art share similar indexes, where 0 has "Dog" and the dog picture, ect.

        // File stuff
        string path = "Pet_Records.txt";




        // Main Menu
        string MenuChoice = "";
        while (MenuChoice != "d")
        {
            
        
        Console.WriteLine("""
          ∧,,,∧
         (• ⩊ •)
        |￣U U￣￣￣￣￣￣￣￣￣￣|
        |    Be a Pet Sitter!     |   
        ￣￣￣￣￣￣￣￣￣￣￣￣￣￣
        """);
        Console.WriteLine("""
        
        (a) Start Game
        (b) View Pet Daycare Records
        (c) Pet Encyclopedia
        (d) Quit

        """);
        MenuChoice = Console.ReadLine().ToLower();
        
        if (MenuChoice == "a")
            {
            sendSaveToFile(gameLoop(Pet_Species, Pet_Art), path);
            // Saves the results of the game loop into the save files so they may be viewed later.
            }
        else if (MenuChoice == "b")
            {
            Console.WriteLine("== Pet Sitting Records ==\n");
            view_Records(path);
            }
        else if (MenuChoice == "c")
            {
                Console.WriteLine("==Pet Encyclopedia==\n");
                Pet_Encyclopidia(path, Pet_Species, Pet_Art);
            }
        else if (MenuChoice == "d")
            {
                Console.WriteLine("Goodbye!");
                continue;
            }
        }

        
        // Main Menu will loop until the user exits.

    }
    

    // Needed parameters to put the list of pets in there :P
    static string gameLoop(string[] Pet_Species, string[] Pet_Art)
    {
        Random rand = new Random();
        // pet stats
        int age = 0;
        int happiness = 30;
        int hunger = 50;
        int cleanliness = 100;
        int maxAge = 30; // May add a 365 day challenge mode
        // user stats
        int foodBowlPercent = 100;
        int money = 0;
        // toy stats
        bool hasToy = false;
        int toyWeather = 0;
        // other
        string choice = "";
        int happinessMod = 0;
        int score = 0;
        // introduction to the game.
        Console.WriteLine("== Welcome to the pet daycare! ===\n\nYou have been tasked with taking care of a pet for a month!");
        Console.WriteLine("Would you like a tutorial? (y/n)");
        string wantsTutorial = Console.ReadLine().ToLower();
        if (wantsTutorial == "y")
        {
        Console.WriteLine("""
        Instructions:
        Each day, you will have a set of options of how you can spend your time taking care of your pet.
        
        Your options include feeding your pet, cleaing up after them, playing with them, letting time pass, and shopping.
        You can also quit the game if you need to, but you will lose your progress.
        Every day, you get $3. Money can be spent on cleaning your pet or at the shop, where you can buy a refill
        of your food bowl or a toy.
        Whenever you feed your pet, the food you have available for your pet will decrease. You will have to buy more from the shop when you run out.
        You also have the option to play with your pet, which will make them happier at the cost of their cleanliness.
        If you own a toy, your pet gets even more happiness from playing, but it will eventually wear out after continued use.
        
        If you do not want to do any of that on a particular day, you can skip time by a set amount.
        This can help you gain income quicker but it comes with risk. Your pet will lose stats like hunger during that skipped period.
        If your pet becomes too hungry or becomes completely unhappy, it's game over.
        Your goal is to keep your pet happy and healthy, and you will score points based on how happy you've made your pet throughout the whole month.
        
        """);
        }
        
        // Create a Pet!
        Console.WriteLine("Good news! The pet you will be taking care of this month has arrived!");
        string species = Pet_Species[rand.Next(0,Pet_Species.Length)];
        Console.WriteLine(Pet_Art[Pet_Species.IndexOf(species)]);
        Console.WriteLine("It's a " + species.ToLower() + "!\nWhat should its name be?");
        string name = Console.ReadLine();
        Console.WriteLine(name + " is a great name! Good luck with taking care of them!");

        while (age < maxAge && hunger > 10 && happiness > 0 && choice != "f")
        {
            // CALCULATE THE HAPPINESS MOD
            // PT1: hunger influence
            happinessMod = hunger > 100 ? happinessMod - 3 :
                hunger >= 85 ? happinessMod + 3 :
                hunger >= 70 ? happinessMod + 2 :
                hunger >= 65 ? happinessMod + 0 :
                hunger >= 40 ? happinessMod + -3 :
                hunger >= 30 ? happinessMod + -7 : happinessMod -13;
            // PT2: cleanliness influence
            if (choice != "c" && cleanliness > 0) // won't lose happiness if played with, unless cleanliness is negative
            happinessMod = cleanliness > 99 ? happinessMod + 5 :
                cleanliness >= 85 ? happinessMod + 3 :
                cleanliness >= 70 ? happinessMod + 2 :
                cleanliness >= 65 ? happinessMod + 1 :
                cleanliness >= 40 ? happinessMod + 0 :
                cleanliness >= 30 ? happinessMod + -1 :
                cleanliness >= 25 ? happinessMod + -2 :
                cleanliness >= 15 ? happinessMod + -3 : happinessMod -25;
            // After the round's happiness increase/decrease is calculated, add it to the stat
            happiness = happiness + happinessMod;
            happinessMod = 0; // reset the variable
            // Score is calculated by any happiness values above 100
            if (happiness > 100) 
            {
                score = score + (happiness - 100);
                happiness = 100; // set happiness cap
            }
            int skippedTime = 1; // by default skipped time is this value, but can change if user skips more time than this
            bool  failedCheck = false;

            // display stats at the start of every loop
            if (age != 0)
            {Console.WriteLine(Pet_Art[Pet_Species.IndexOf(species)]);}
            // Index for each species and their art are the same.
            Console.WriteLine("Day " + age + ":");
            Console.WriteLine();
            Console.WriteLine("== " + name + "'s Stats ==");
            Console.WriteLine("Happiness <3: " + happiness);
            Console.WriteLine("Hunger: " + hunger);
            Console.WriteLine("Cleanliness: " + cleanliness);
            Console.WriteLine();
            Console.WriteLine("== Inventory ==");
            Console.WriteLine("Money: $" + money);
            Console.WriteLine("Food: " + foodBowlPercent + "%");
            if (hasToy == true) {Console.WriteLine("You have a toy");}
            Console.WriteLine();

            // Ask what the player wants to do
            Console.WriteLine($"""
            What do you want to to?
            (a) Feed {name}
            (b) Clean {name} (costs $10)
            (c) Play
            (d) Let some time pass
            (e) Shop
            (f) Quit   
            
            (Type the letter of the choice you want)
            """);
            choice = Console.ReadLine().ToLower();
            
            // starting with e, quitting. Will skip the loop, which will force the loop to check choice and break the loop

            if (choice == "a")
            {
                // Food
                // Check food bowl
                if (foodBowlPercent <= 0)
                {
                    Console.WriteLine("You are out of pet food! D:");
                    failedCheck = true;
                }
                else
                {
                    foodBowlPercent = foodBowlPercent-25;
                    hunger = hunger+25;
                    Console.WriteLine(name + " has been fed!");
                }
            }
            else if (choice == "b")
            {
                // Clean
                if (money < 10)
                {
                    Console.WriteLine("Insufficient funds! D:");
                    failedCheck = true;
                }
                else
                {
                    money -= 10;
                    cleanliness = 100;
                    Console.WriteLine(name + " has been cleaned!");
                    happiness = happiness + 8;
                }

            }
            else if (choice == "c")
            {
                // Play
                if (hasToy)
                {
                    toyWeather = toyWeather - rand.Next(10,41);
                    Console.WriteLine("You played with " + name + "!");
                    happiness = happiness + rand.Next(5,13);

                    if (toyWeather <= 0)
                    {
                        Console.WriteLine(name + "'s toy broke! D:");
                        hasToy = false;
                        happiness = happiness -4;
                    }
                }
                else
                {
                    Console.WriteLine("You played with " + name + "!");
                    happiness = happiness + rand.Next(3,6);
                }
                cleanliness = cleanliness -10;

            }
            else if (choice == "d")
            {
                // Skip time
                Console.Write("How long do you want to wait (in days)? ");
                skippedTime = int.Parse(Console.ReadLine());
                while (skippedTime < 1)
                {
                    // skipped time cannot be zero or negative
                    Console.WriteLine("Invalid amount of time. Try again.");
                    Console.Write("How long do you want to wait (in days)? ");
                    skippedTime = int.Parse(Console.ReadLine());
                }
                // skipped time applied at the end of the loop
            }
            if (choice == "e")
            {
                // Shop
                string shopChoice = "";
                Console.WriteLine("== Shop ==");
                while (shopChoice != "c")
                {
                    Console.WriteLine($"""
                    (a) Fill Food Bowl: $6
                    (b) Buy a toy $15
                    (c) Quit
                    Your money: ${money}
                    
                    """);
                    shopChoice = Console.ReadLine();

                    if (shopChoice == "a")
                    {
                        if (money < 6)
                        {
                            Console.WriteLine("Insufficient Funds! D:");
                        }
                        else
                        {
                            money = money-6;
                            Console.WriteLine("You purchased pet food!");
                            foodBowlPercent = foodBowlPercent + 75;
                            Console.WriteLine("Food Bowl: " + foodBowlPercent + "%");
                            if (foodBowlPercent > 100)
                            {
                                foodBowlPercent = 100;
                            }
                            continue;
                        }
                    }
                    else if (shopChoice == "b")
                    {
                        if (money < 15)
                        {
                            Console.WriteLine("Insufficient Funds! D:");
                        }
                        if (hasToy)
                        {
                            Console.WriteLine(name + " already has a toy!");
                        }
                        else
                        {
                            Console.WriteLine("You got a toy for " + name + "!");
                            toyWeather = 100;
                            hasToy = true;
                            money = money - 15;
                            continue;
                        }
                    }
                    else if (shopChoice == "c")
                    {
                        Console.WriteLine("You left the shop.");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("That's not an option.");
                    }
                    Console.WriteLine();
                }
            }
            else if (choice == "f")
            {
                // Quit
                continue;
                // skips the loop and forces the loop to check the condition of choice, breaking the loop.
            }
            else if (choice != "a" && choice != "b" && choice != "c" && choice != "d" && choice != "e" && choice != "f")
            {
                Console.WriteLine("You accidentally confused yourself and let time slip by! D: (You may have typed a choice that wasn't a presented option)");
                failedCheck = true;
            }
            Console.WriteLine();
            // Decay protocal
            age = age + skippedTime;
            for (int i = 0; i < skippedTime; i++)
            {
                if (choice != "a" || failedCheck)
                {
                    hunger = hunger - rand.Next(5,16);
                }
                if (choice != "b" || failedCheck)
                {
                    cleanliness = cleanliness - rand.Next(4,18);
                }
                // Paycheck
                money = money + 3;
            }
            // Loops back
        }
        // When game loop ends
        if (happiness <= 0 || hunger < 10)
        // if you failed to take care of your pet
        {
            Console.WriteLine("Game Over! You failed to take care of " + name + ". :(");
            Console.WriteLine(name + " is going back home, but you will not see them again.");
        }
        else
        {
            if (choice != "f")
            {
            Console.WriteLine("Times up! It's time for " + name + " to come back home!");
            }
            Console.WriteLine("Thank you for taking care of " + name + "! We hope they'll come back someday!");
        }
        
        return new string ("Name: " + name + ", Species: " + species + ", Days Reached: " + age.ToString() + ", Score: " + score.ToString());
        // I was originally going to have it return a list or dictionary, but then I realized I was going to
        // be converting it straight into a string anyway, so returning this as a big string makes things a lot
        // less complicated.
    }

    static void sendSaveToFile(string save, string path)
    {
        File.AppendAllText(path, save+"\n");
        Console.WriteLine("Your experience with this pet has been saved.");
    }

    // Prints out the pet records, will be an option in the menu.
    static void view_Records(string path)
    {
        if (string.IsNullOrWhiteSpace(File.ReadAllText(path))) {Console.WriteLine("There are currently no records.\n");}
        else
        {
        string[] records = File.ReadAllLines(path);
        for (int i = 0; i < records.Length; i++)
        {
            string[] record = records[i].Split(", "); 
            for (int j = 0; j < record.Length; j++)
            {
                Console.WriteLine(record[j]);
            }
            
            Console.WriteLine();
        }
        }
    }

    static void Pet_Encyclopidia(string path, string[] Pet_Species, string[] Pet_Art)
    {
        string[] records = File.ReadAllLines(path);
        string[] Known_Species = new string[Pet_Species.Length];
        bool recordsContainSpecies = false;
        bool hasAnEmpty = false;
        for (int i = 0; i<Pet_Species.Length; i++)
        {
            // finds if a species is in the records
            foreach (string record in records)
            {
                if (record.Contains("Species: " + Pet_Species[i]))
                {
                    recordsContainSpecies = true;           
                }
            }
            if (recordsContainSpecies == true)
            {
                Known_Species[i] = Pet_Species[i];
            }
            else
            {
                Known_Species[i] = "???";
                hasAnEmpty = true;
            }
        recordsContainSpecies = false;
        }

        // Print it out
        for (int i = 0; i<Known_Species.Length; i++)
        {
            Console.WriteLine(Known_Species[i] + "\n");
            if (Known_Species[i] != "???")
            {
                Console.WriteLine(Pet_Art[i] + "\n");
            }
        }
        if (hasAnEmpty == false) {Console.WriteLine("You have a complete Encyclopidia!");}
    }
}