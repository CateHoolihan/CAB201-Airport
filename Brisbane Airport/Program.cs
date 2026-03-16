using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading;
using System.Xml.Linq;
using static Brisbane_Airport.BookedFlight;
using static Brisbane_Airport.User;
using static Brisbane_Airport.Flight;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Brisbane_Airport
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //welcome
            Console.WriteLine("==========================================");
            Console.WriteLine("=  Welcome to Brisbane Domestic Airport  =");
            Console.WriteLine("==========================================");

            //used throughout code
            const string choiceInstruction = "Please enter a choice between 1 and 3:";
            const string exitApplication = "Thank you. Safe travels.";

            //start sequence written constants
            const string startPrompt = "Please make a choice from the menu below:";
            const string startOption1 = "1. Login as a registered user.";
            const string startOption2 = "2. Register as a new user.";
            const string startOption3 = "3. Exit.";
            //start sequence input constants
            const string start_LOGIN = "1";
            const string start_REGISTER = "2";
            const string start_EXIT = "3";

            //new user type selection written constants
            const string newUserPrompt = "Which user type would you like to register?";
            const string newUserOption1 = "1. A standard traveller.";
            const string newUserOption2 = "2. A frequent flyer.";
            const string newUserOption3 = "3. A flight manager.";
            const string registerTravellerConfirmation = "Registering as a traveller.";
            const string registerFrequentFlyerConfirmation = "Registering as a frequent flyer.";
            const string registerFlightManagerConfirmation = "Registering as a flight manager.";
            //new user type selection input constants
            const string newUser_TRAVELLER = "1";
            const string userType1 = "Traveller";
            const string newUser_FREQUENTFLYER = "2";
            const string userType2 = "FrequentFlyer";
            const string newUser_FLIGHTMANAGER = "3";
            const string userType3 = "FlightManager";

            //user details input prompts
            const string namePrompt = "Please enter in your name:";
            const string agePrompt = "Please enter in your age between 0 and 99:";
            const string mobilePrompt = "Please enter in your mobile number:";
            const string emailPrompt = "Please enter in your email:";
            const string passwordPrompt = "Please enter in your password:\nYour password must:\n-be at least 8 characters long \n-contain a number\n-contain a lowercase letter\n-contain an uppercase letter";
            const string ffNumberPrompt = "Please enter in your frequent flyer number between 100000 and 999999:";
            const string ffPointsPrompt = "Please enter in your current frequent flyer points between 0 and 1000000:";
            const string staffIDPrompt = "Please enter in your staff id between 1000 and 9000:";

            //login menu written constants
            const string loginMenu = "Login Menu.";
            const string enterEmail = "Please enter in your email:";
            const string enterPassword = "Please enter in your password:";

            //traveller menu written constants
            const string travellerMenu = "Traveller Menu.";
            const string travellerPrompt = "Please make a choice from the menu below:";
            const string travellerOption1 = "1. See my details.";
            const string travellerOption2 = "2. Change password.";
            const string travellerOption3 = "3. Book an arrival flight.";
            const string travellerOption4 = "4. Book a departure flight.";
            const string travellerOption5 = "5. See flight details.";
            const string travellerOption6 = "6. Logout.";
            const string travellerInstruction = "Please enter a choice between 1 and 6:";
            //traveller menu input constants
            const string travellerMenu_ACCOUNTDETAILS = "1";
            const string travellerMenu_CHANGEPASSWORD = "2";
            const string travellerMenu_BOOKARRIVAL = "3";
            const string travellerMenu_BOOKDEPARTURE = "4";
            const string travellerMenu_FLIGHTDETAILS = "5";
            const string travellerMenu_LOGOUT = "6";

            //frequent flyer menu written constants
            const string frequentFlyerMenu = "Frequent Flyer Menu.";
            const string frequentFlyerPrompt = "Please make a choice from the menu below:";
            const string frequentFlyerOption1 = "1. See my details.";
            const string frequentFlyerOption2 = "2. Change password.";
            const string frequentFlyerOption3 = "3. Book an arrival flight.";
            const string frequentFlyerOption4 = "4. Book a departure flight.";
            const string frequentFlyerOption5 = "5. See flight details.";
            const string frequentFlyerOption6 = "6. See frequent flyer points.";
            const string frequentFlyerOption7 = "7. Logout.";
            const string frequentFlyerInstruction = "Please enter a choice between 1 and 7:";
            //frequent flyer menu input constants
            const string frequentFlyerMenu_ACCOUNTDETAILS = "1";
            const string frequentFlyerMenu_CHANGEPASSWORD = "2";
            const string frequentFlyerMenu_BOOKARRIVAL = "3";
            const string frequentFlyerMenu_BOOKDEPARTURE = "4";
            const string frequentFlyerMenu_FLIGHTDETAILS = "5";
            const string frequentFlyerMenu_POINTS = "6";
            const string frequentFlyerMenu_LOGOUT = "7";

            //flight mananger menu written constants
            const string flightManagerMenu = "Flight Manager Menu.";
            const string flightManagerPrompt = "Please make a choice from the menu below:";
            const string flightManagerOption1 = "1. See my details.";
            const string flightManagerOption2 = "2. Change password.";
            const string flightManagerOption3 = "3. Create an arrival flight.";
            const string flightManagerOption4 = "4. Create a departure flight.";
            const string flightManagerOption5 = "5. Delay an arrival flight.";
            const string flightManagerOption6 = "6. Delay a departure flight.";
            const string flightManagerOption7 = "7. See the details of all flights.";
            const string flightManagerOption8 = "8. Logout.";
            const string flightManagerInstruction = "Please enter a choice between 1 and 8:";
            //flight manager menu input constants
            const string flightManagerMenu_ACCOUNTDETAILS = "1";
            const string flightManagerMenu_CHANGEPASSWORD = "2";
            const string flightManagerMenu_CREATEARRIVAL = "3";
            const string flightManagerMenu_CREATEDEPARTURE = "4";
            const string flightManagerMenu_DELAYARRIVAL = "5";
            const string flightManagerMenu_DELAYDEPARTURE = "6";
            const string flightManagerMenu_SEEFLIGHTS = "7";
            const string flightManagerMenu_LOGOUT = "8";

            //airline menu written constants
            const string airlinePrompt = "Please enter the airline:";
            const int numberOfAirlines = 5;
            const string airline1 = "Jetstar";
            const string airlineCode1 = "JST";
            const string airline2 = "Qantas";
            const string airlineCode2 = "QFA";
            const string airline3 = "Regional Express";
            const string airlineCode3 = "RXA";
            const string airline4 = "Virgin";
            const string airlineCode4 = "VOZ";
            const string airline5 = "Fly Pelican";
            const string airlineCode5 = "FRE";
            //edit list when adding or substracting airlines
            List<string> airlineList = [airline1, airline2, airline3, airline4, airline5];
            //airline menu input caonstants
            const string airlineMenu_JETSTAR = "1";
            const string airlineMenu_QANTAS = "2";
            const string airlineMenu_REGIONALEXPRESS = "3";
            const string airlineMenu_VIRGIN = "4";
            const string airlineMenu_FLYPELICAN = "5";

            //city menu written constants (using for both)
            const string departingCityPrompt = "Please enter the departing city:";
            const string arrivingCityPrompt = "Please enter the arrival city:";
            const int numberOfCities = 5;
            const string city1 = "Sydney";
            const string city2 = "Melbourne";
            const string city3 = "Rockhampton";
            const string city4 = "Adelaide";
            const string city5 = "Perth";
            //edit list when adding or substracting cities
            List<string> cityList = [city1, city2, city3, city4, city5];
            //departing city menu input caonstants
            const string cityMenu_SYDNEY = "1";
            const string cityMenu_MELBOURNE = "2";
            const string cityMenu_ROCKHAMPTON = "3";
            const string cityMenu_ADELAIDE = "4";
            const string cityMenu_PERTH = "5";

            //creating flights written constants
            const string flightIDPrompt = "Please enter in your flight id between 100 and 900:";
            const string planeIDPrompt = "Please enter in your plane id between 0 and 9:";
            const string arrivalDateTimePrompt = "Please enter in the arrival date and time in the format HH:mm dd/MM/yyyy:";
            const string departureDateTimePrompt = "Please enter in the departure date and time in the format HH:mm dd/MM/yyyy:";
            const string flightStatus1 = "A";
            const string flightStatus2 = "D";

            //displaying flights written constants
            const string listingArrivalFlights = "Arrival Flights:";
            const string listingDepartureFlights = "Departure Flights:";
            const string enterArrivalFlightPrompt = "Please enter the arrival flight:";
            const string enterDepartureFlightPrompt = "Please enter the departure flight:";
            const string noArrivalFlights = "There are no arrival flights.";
            const string noDepartureFlights = "There are no departure flights.";

            //delaying flights written constants
            const string noArrivalFLightAtAirport = "The airport does not have any arrival flights.";
            const string noDepartureFLightAtAirport = "The airport does not have any departure flights.";
            const string enterMinutesDelayed = "Please enter in your minutes delayed:";

            //change password written constants
            const string changePassowrdPrompt = "Please enter your current password.";
            const string newPasswordPrompt = "Please enter your new password.";

            //required error messages
            const string errorInvalidPassword = "#####\n# Error - Supplied password is invalid.\n# Please try again.\n#####";
            const string errorInvalidName = "#####\n# Error - Supplied name is invalid.\n# Please try again.\n#####";
            const string errorInvalidValue = "#####\n# Error - Supplied value is invalid.\n# Please try again.\n#####";
            const string errorInvalidAge = "#####\n# Error - Supplied age is invalid.\n# Please try again.\n#####";
            const string errorInvalidMobile = "#####\n# Error - Supplied mobile number is invalid.\n# Please try again.\n#####";
            const string errorInvalidEmail = "#####\n# Error - Supplied email is invalid.\n# Please try again.\n#####";
            const string errorEmailInUse = "#####\n# Error - Email already registered.\n# Please try again.\n#####";
            const string errorNoUsers = "#####\n# Error - There are no people registered.\n#####";
            const string errorEmailDoesNotExist = "#####\n# Error - Email is not registered.\n#####";
            const string errorPasswordDoesNotMatchEmail = "#####\n# Error - Incorrect Password.\n#####";
            const string errorPasswordDOesNotMatchPassword = "#####\n# Error - Entered password does not match existing password.\n# Please try again.\n#####";
            const string errorFFNumberInvalid = "#####\n# Error - Supplied frequent flyer number is invalid.\n# Please try again.\n#####";
            const string errorFFPointsInvalid = "#####\n# Error - Supplied current frequent flyer points is invalid.\n# Please try again.\n#####";
            const string errorStaffIDInvalid = "#####\n# Error - Supplied staff id is invalid.\n# Please try again.\n#####";
            const string errorPlaneIDExistingArrival = "#####\n# Error - Plane JST8A has already been assigned to an arrival flight.\n#####";
            const string errorPlaneIDExistingDeparture = "#####\n# Error - Plane QFA7D has already been assigned to a departure flight.\n#####";
            const string errorSeatOutOfRange = "#####\n# Error - Supplied value is out of range.\n# Please try again.\n#####";
            const string errorSeatRowInvalid = "#####\n# Error - Supplied seat row is invalid.\n# Please try again.\n#####";
            const string errorSeatColumnInvalid = "#####\n# Error - Supplied seat column is invalid.\n# Please try again.\n#####";
            const string errorArrivalFlightBooked = "#####\n# Error - You already have an arrival flight. You can not book another.\n#####";
            const string errorDepartureFlightBooked = "#####\n# Error - You already have a departure flight. You can not book another.\n#####";
            const string errorDepartureMustBeAfterArrival = "#####\n# Error - The departure time must be after the arrival time.\n# Please try again.\n#####";
            const string errorArrivalMustBeAfterDepartrue = "#####\n# Error - The arrival time must be before the departure time.\n# Please try again.\n#####";
            const string errorSeatOccupied = "#####\n# Error - Seat is already occupied.\n# Please try again.\n#####";

            //extra error messages for consistency and troubleshooting (different format for identification)
            const string errorAirlineInvalid = "Invalid airline: Please try again.";
            const string errorDepartingCityInvalid = "Invalid departing city: Please try again.";
            const string errorArrivingCityInvalid = "Invalid arriving city: Please try again.";
            const string errorFlightIDInvalid = "Invalid flight ID: Please try again.";
            const string errorPlaneIDInvalid = "Invalid plane ID: Please try again.";
            const string errorDateTimeInvalid = "Invalid date and time: Please try again.";

            //dynamic messages
            string travellerRegistered = "Congratulations {0}. You have registered as a traveller.";
            string welcomeBack = "Welcome back {0}.";
            string frequentFlyerRegistered = "Congratulations {0}. You have registered as a frequent flyer.";
            string flightManagerRegistered = "Congratulations {0}. You have registered as a flight manager.";
            string flightAddedToSystem = "Flight {0} on plane {1} has been added to the system.";
            string numberedListFormat = "{0}. {1}";
            string arrivingFlightInformation = "Flight {0} operated by {1} arriving at {2} {3} from {4} on plane {5}.";
            string departingFlightInformation = "Flight {0} operated by {1} departing at {2} {3} to {4} on plane {5}.";
            string enterChoiceBetween1Andi = "Please enter a choice between 1 and {0}:";
            string showCurrentPoints = "Your current points are: {0}.";
            string newPointsFromArrival = "Your points from your arrival flight will be : {0}.";
            string newPointsFromDeparture = "Your points from your departure flight will be: {0}.";
            string newPointsAmount1 = "After completing your flight your new points will be: {0}.";
            string newPointsAmount2 = "After completing your flights your new points will be: {0}.";
            string enterRowBetween1Andi = "Please enter in your seat row between 1 and {0}:";
            string enterColumnBetweenAAndi = "Please enter in your seat column between A and {0}:";
            string bookedArrivingFlight = "Congratulations. You have booked flight {0} from {1} arriving at {2} {3} and are seated in {4}.";
            string bookedDepartingFlight = "Congratulations. You have booked flight {0} to {1} departing at {2} {3} and are seated in {4}.";
            string showBFDetailsHeading = "Showing flight details for {0}:";
            string showArrivalFlight = "Arrival Flight: Flight {0} from {1} arriving at {2} {3} in seat {4}.";
            string showDepartureFlight = "Departure Flight: Flight {0} to {1} departing at {2} {3} in seat {4}.";

            //plane seating array
            //only edit maxNumberOfRows and maxNumberOfColumns
            int maxNumberOfRows = 10;
            int maxNumberOfColumns = 4;
            int rowNumber = 0;
            int columnNumber = 0;
            string[,] seatingArray = new string[maxNumberOfRows, maxNumberOfColumns];
            for (int arrayRowNumber = 0; arrayRowNumber < maxNumberOfRows; arrayRowNumber++)
            {
                rowNumber = arrayRowNumber + 1;
                for (int arrayColumnNumber = 0; arrayColumnNumber < maxNumberOfColumns; arrayColumnNumber++)
                {
                    columnNumber = arrayColumnNumber + 1;
                    char columnNumberAsLetter = ((char)((int)'A' + columnNumber - 1));
                    seatingArray[arrayRowNumber, arrayColumnNumber] = rowNumber + ":" + columnNumberAsLetter.ToString();
                }
            }

            //initialisation (for functions)
            var userDictionary = new Dictionary<string, List<object>>();
            var flightDictionary = new Dictionary<string, List<object>>();
            var arrivingFlightsDictionary = new Dictionary<string, int>();
            var departingFlightsDictionary = new Dictionary<string, int>();
            var bookedFlightsDictionary = new Dictionary<string, List<object>>();
            string userInput = "";
            string tempInput = "";
            int tempInputInt = 0;
            string name = "";
            int age = 0;
            string mobile = "";
            string email = "";
            string password = "";
            string enteredEmail = "";
            int ffnumber = 0;
            int ffpoints = 0;
            int staffid = 0;
            User user = null;
            Flight flight = null;
            BookedFlight bookedFlight = null;
            string userType = "";
            string airline = "";
            string airlineCode = "";
            string flightStatus = "";
            string departingCity = "";
            string arrivingCity = "";
            string flightID = "";
            string planeID = "";
            int newTime = 0;
            string flightArrivalTime = "";
            string flightArrivalDate = "";
            string flightDepartureTime = "";
            string flightDepartureDate = "";
            int numberOfDepartureFlights = 0;
            int numberOfDepartureFlightsAvailable = 0;
            int numberOfArrivalFlights = 0;
            int numberOfArrivalFlightsAvailable = 0;
            string seat = "";
            int seatRow = 0;
            string seatColumn = "";
            string emailAndFlightID = "";
            int cityPoints = 0;
            int newPoints = 0;
            int userBookedFlight = 0;
            string currentSeatOccupantEmail = "";
            string currentSeatOccupantEmailAndFlightID = "";

            //start menu
            //1.login, 2.register, 3.exit
            //requires user input
            void startSequence()
            {
                Console.WriteLine();
                Console.WriteLine(startPrompt);
                Console.WriteLine(startOption1); //1. login
                Console.WriteLine(startOption2); //2. register
                Console.WriteLine(startOption3); //3. exit application
                Console.WriteLine(choiceInstruction);
                userInput = Console.ReadLine();
            }
            //user register menu
            //1.traveller, 2.frequent flyer, 3.flight manager
            //requires user input
            void newUserTypeSelection()
            {
                Console.WriteLine(newUserPrompt);
                Console.WriteLine(newUserOption1); //regular traveller
                Console.WriteLine(newUserOption2); //frequent flyer
                Console.WriteLine(newUserOption3); //flight manager
                Console.WriteLine(choiceInstruction);
                userInput = Console.ReadLine();
            }
            //account menu for a traveller (only once login is verified)
            //1.see details, 2.change password, 3.book arriving flight, 4.book departing flight, 5.see booked flight details, 6.logout
            //requires user input
            void travellerMenuSelection()
            {
                Console.WriteLine();
                Console.WriteLine(travellerMenu);
                Console.WriteLine(travellerPrompt);
                Console.WriteLine(travellerOption1); //see details
                Console.WriteLine(travellerOption2); //change password
                Console.WriteLine(travellerOption3); //book arriving flight
                Console.WriteLine(travellerOption4); //book departing flight
                Console.WriteLine(travellerOption5); //see flight details
                Console.WriteLine(travellerOption6); //logout
                Console.WriteLine(travellerInstruction);
                userInput = Console.ReadLine();
            }
            //frequent flyer menu
            //1.see details, 2.change password, 3.book arriving flight, 4.book departing flight, 5.see booked flight details, 6.see frequent flyer points, 7.logout
            //requires user input
            void frequentFlyerMenuSelection() 
            {
                Console.WriteLine();
                Console.WriteLine(frequentFlyerMenu);
                Console.WriteLine(frequentFlyerPrompt);
                Console.WriteLine(frequentFlyerOption1); //see details
                Console.WriteLine(frequentFlyerOption2); //change password
                Console.WriteLine(frequentFlyerOption3); //book arriving flight
                Console.WriteLine(frequentFlyerOption4); //book departing flight
                Console.WriteLine(frequentFlyerOption5); //see flight details
                Console.WriteLine(frequentFlyerOption6); //see frequent flyer points
                Console.WriteLine(frequentFlyerOption7); //logout
                Console.WriteLine(frequentFlyerInstruction);
                userInput = Console.ReadLine();
            }
            //flight manager menu
            //1.see details, 2.change password, 3.create arriving flight, 4.create departing flight, 5.delay arriving flight, 6. delay departing flight, 7.see all flights and details, 8.logout
            //requires user input
            void flightManagerMenuSelection() 
            {
                Console.WriteLine();
                Console.WriteLine(flightManagerMenu);
                Console.WriteLine(flightManagerPrompt);
                Console.WriteLine(flightManagerOption1); //see details
                Console.WriteLine(flightManagerOption2); //change password
                Console.WriteLine(flightManagerOption3); //create arriving flight
                Console.WriteLine(flightManagerOption4); //create departing flight
                Console.WriteLine(flightManagerOption5); //delay arrival flight
                Console.WriteLine(flightManagerOption6); //delay departure flight
                Console.WriteLine(flightManagerOption7); //see all flights
                Console.WriteLine(flightManagerOption8); //logout
                Console.WriteLine(flightManagerInstruction);
                userInput = Console.ReadLine();
            }
            //airline selection menu
            //loops through based on the number of airlines, indexes through the airline list
            void airlineMenuSelection()
            {
                Console.WriteLine(airlinePrompt);
                for (int i = 0; i < numberOfAirlines; i++)
                {
                    Console.WriteLine(numberedListFormat, i + 1, airlineList[i]);
                }
                Console.WriteLine(enterChoiceBetween1Andi, numberOfAirlines);
            }
            //city selection menu
            //loops through based on the number of cities, indexes through the city list
            void cityMenuSelection(string prompt)
            {
                Console.WriteLine(prompt);
                for (int i = 0; i < numberOfCities; i++)
                {
                    Console.WriteLine(numberedListFormat, i + 1, cityList[i]);
                }
                Console.WriteLine(enterChoiceBetween1Andi, numberOfCities);
            }
            //sets the frequent flyer points based on city
            //modify when modifying cities
            void ffPointsPerCity(string input)
            {
                switch (input)
                {
                    case city1:
                        cityPoints = 1200;
                        break;
                    case city2:
                        cityPoints = 1750;
                        break;
                    case city3:
                        cityPoints = 1400;
                        break;
                    case city4:
                        cityPoints = 1950;
                        break;
                    case city5:
                        cityPoints = 3375;
                        break;
                    default:
                        break;
                }
            }
            //asks the user to input information to create a new travellr account, adds user to a dictionary to use later
            void registerTraveller()
            {
                //user is a traveller
                userType = userType1;
                Console.WriteLine(registerTravellerConfirmation);
                //get and check information
                inputName();
                inputAge();
                inputMobile();
                inputEmail();
                inputPassword();
                Console.WriteLine(travellerRegistered, name);
                //add a new user to the user dictionary
                userDictionary.Add(email, [userType, name, age, mobile, password, email]);
            }
            //asks the user to input information to create a new frequent flyer account, adds user to a dictionary to use later
            void registerFrequentFlyer()
            {
                //user is a traveller
                userType = userType2;
                Console.WriteLine(registerFrequentFlyerConfirmation);
                //get and check information
                inputName();
                inputAge();
                inputMobile();
                inputEmail();
                inputPassword();
                inputFFNumber();
                inputFFPoints();
                Console.WriteLine(frequentFlyerRegistered, name);
                //add a new user to the user dictionary
                userDictionary.Add(email, [userType, name, age, mobile, password, email, ffnumber, ffpoints]);
            }
            //asks the user to input information to create a new flight manager account, adds user to a dictionary to use later
            void registerFlightManager()
            {
                //user is a traveller
                userType = userType3;
                Console.WriteLine(registerFlightManagerConfirmation);
                //get and check information
                inputName();
                inputAge();
                inputMobile();
                inputEmail();
                inputPassword();
                inputStaffID();
                Console.WriteLine(flightManagerRegistered, name);
                //to make sure you don't confuse ffnumber or ffpoints with staffid because of positioning in the list ig
                ffnumber = 0;
                ffpoints = 0;
                //add a new user to the user dictionary
                userDictionary.Add(email, [userType, name, age, mobile, password, email, ffnumber, ffpoints, staffid]);
            }
            //checks the name inputed fits parameters
            bool checkName(string input) 
            {
                bool goodName = false;
                //does string contain a letter?
                if (input.Any(char.IsLetter))
                {
                    //are all characters are letters?
                    if (input.All(char.IsLetter)) 
                    {
                        goodName = true;
                    }
                    else
                    {
                        foreach (char c in input)
                        {
                            //check every character in string is a letter, space, apostrophe or hyphen
                            if (c == ' ' || c == '-' || c == '\'' || char.IsLetter(c)) 
                            {
                                goodName = true;
                            }
                            //if any character does not match, it fails the whole string
                            else
                            {
                                goodName = false;
                                break;
                            }
                        }
                    }
                }
                return goodName;
            }
            //asks for user to input a name and checks name with checkName()
            void inputName()
            {
                Console.WriteLine(namePrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (checkName(tempInput) == false) 
                {
                    Console.WriteLine(errorInvalidName);
                    inputName();
                }
                else
                {
                    name = tempInput;
                }
            }
            //check if the given string is actually a number and therefore is safe to convert into an int
            bool isNumber(string input)
            {
                bool isNum = false;
                //checks that there is no letters
                if (input.Any(char.IsLetter) == true) 
                {
                    isNum = false;
                }
                //string can be safely converted to int
                else
                {
                    isNum = true; 
                }
                return isNum;
            }
            //checks the given age fits the range requirements
            bool checkAge(int tempInputInt)
            {
                bool goodAge = false;
                //number is between 18 and 99 inclusive
                if (tempInputInt >= 18 && tempInputInt <= 99) 
                {
                    goodAge = true;
                }
                return goodAge;
            }
            //asks user to input an age and checks input is valid using isNumber() and checkAge()
            void inputAge()
            {
                Console.WriteLine(agePrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (isNumber(tempInput) == false)
                {
                    Console.WriteLine(errorInvalidValue);
                    inputAge();
                }
                else
                {
                    //convert string to int properly
                    tempInputInt = int.Parse(tempInput);
                    //if check returns false, repeat function
                    if (checkAge(tempInputInt) == false)
                    {
                        Console.WriteLine(errorInvalidAge);
                        inputAge();
                    }
                    else
                    {

                        age = tempInputInt;
                    }
                }

            }
            //checks string is all numbers, 10 in length and starts with 0
            bool checkMobile(string input)
            {
                bool goodMobile = false;
                if (input.Length == 10 && input.StartsWith("0") && input.All(char.IsDigit)) 
                {
                    goodMobile = true;
                }
                return goodMobile;
            }
            //asks user to input a mobile number and checks input is valid using checkMobile()
            //keep as string because mobile should not be used as an int in this application
            void inputMobile()
            {
                Console.WriteLine(mobilePrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (checkMobile(tempInput) == false)
                {
                    Console.WriteLine(errorInvalidMobile);
                    inputMobile();
                }
                else
                {
                    if (checkMobile(tempInput) == true)
                    {
                        mobile = tempInput;
                    }
                }
            }
            //checks the email is not in use already
            bool checkEmailIsUnique(string input)
            {
                bool isUnique = false;
                if (userDictionary.ContainsKey(input)) 
                {
                    isUnique = false;
                } 
                else
                {
                    isUnique = true;
                }
                return isUnique;
            }
            //check input is within email requirements
            bool checkEmail(string input)
            {
                bool goodEmail = false;
                //must contain @
                if (input.Contains("@")) 
                {
                    //if the @ is at the beginning or the end, then there is no character on either side and is invalid
                    if (input.StartsWith("@") || input.EndsWith("@")) 
                    {
                        goodEmail = false;
                    } 
                    else
                    {
                        //secondary check
                        //split the string into 2 on either side of the @
                        string[] emailChecking = input.Split('@');
                        //both these strings cannot be null
                        if (emailChecking[0] != null && emailChecking[1] != null) 
                        {
                            goodEmail = true;
                        }
                        else
                        {
                            goodEmail = false;
                        }
                    }
                } 
                else
                {
                    goodEmail = false;
                }
                return goodEmail;
            }
            //asks user to input an email, checks using checkEmailIsUnique() and checkEmail()
            void inputEmail()
            {
                Console.WriteLine(emailPrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (checkEmailIsUnique(tempInput) == false)
                {
                    Console.WriteLine(errorEmailInUse);
                    inputEmail();
                }
                else
                {
                    //if check returns false, repeat function
                    if (checkEmail(tempInput) == false)
                    {
                        Console.WriteLine(errorInvalidEmail);
                        inputEmail();
                    }
                    else
                    {
                        email = tempInput;
                    }
                }
            }
            //check password meets the requirements
            bool checkPassword(string input)
            {
                bool goodPassword = false;
                //length is at least 8 and contain a upper case and lower case letter and a number
                if (input.Length >= 8 && input.Any(char.IsUpper) && input.Any(char.IsLower) && input.Any(char.IsDigit)) 
                {
                    goodPassword = true;
                }
                return goodPassword;
            }
            //asks user for a password and checks input is valid using checkPassword()
            void inputPassword()
            {
                Console.WriteLine(passwordPrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (checkPassword(tempInput) == false) 
                {
                    Console.WriteLine(errorInvalidPassword);
                    inputPassword();
                }
                else
                {
                    password = tempInput;
                }
            }
            //asks user to input their email, checks input is valid using checkEmail(), then checks the email is registered in the system (userDictionary)
            void askAndFindEmail()
            {
                Console.WriteLine(enterEmail);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (checkEmail(tempInput) == false) 
                {
                    Console.WriteLine(errorInvalidEmail);
                    askAndFindEmail();
                }
                else
                {
                    enteredEmail = tempInput;
                    //checks input against dictionary keys and if check returns false, repeat function
                    if (userDictionary.ContainsKey(enteredEmail) == false) 
                    {
                        Console.WriteLine(errorEmailDoesNotExist);
                        askAndFindEmail();
                    }
                }
            }
            //asks user to input their password, checks password is valid using checkPassword(), then checks the password matches the password stored with the current email (userDictionary)
            void passwordMatchesEmail(string prompt, string error)
            {
                Console.WriteLine(prompt);
                string enteredPassword = Console.ReadLine();
                //converts object to string
                string correctPassword = userDictionary[enteredEmail][4].ToString();
                //if check returns false, repeat function
                if (checkPassword(enteredPassword) == false) 
                {
                    Console.WriteLine(errorInvalidPassword);
                    passwordMatchesEmail(prompt, error);
                }
                else
                {
                    //checks passwords match, if check returns false, repeat function
                    if (enteredPassword != correctPassword) 
                    {
                        Console.WriteLine(error);
                        passwordMatchesEmail(prompt, error);
                    }
                }
            }
            //method that verifies and logs in/sets the user
            void verifyUser()
            {
                //get email and then checks email
                askAndFindEmail();
                //get password, checks password and matches against recorded password for the given email
                passwordMatchesEmail(enterPassword, errorPasswordDoesNotMatchEmail);
                if (userDictionary[enteredEmail][0].ToString() == userType1)
                {
                    user = new Traveller(userDictionary[enteredEmail][1].ToString(), (int)userDictionary[enteredEmail][2], userDictionary[enteredEmail][5].ToString(), userDictionary[enteredEmail][3].ToString(), userDictionary[enteredEmail][4].ToString());
                }
                else if (userDictionary[enteredEmail][0].ToString() == userType2)
                {
                    user = new FrequentFlyer(userDictionary[enteredEmail][1].ToString(), (int)userDictionary[enteredEmail][2], userDictionary[enteredEmail][5].ToString(), userDictionary[enteredEmail][3].ToString(), userDictionary[enteredEmail][4].ToString(), (int)userDictionary[enteredEmail][6], (int)userDictionary[enteredEmail][7]);
                }
                else if (userDictionary[enteredEmail][0].ToString() == userType3)
                {
                    user = new FlightManager(userDictionary[enteredEmail][1].ToString(), (int)userDictionary[enteredEmail][2], userDictionary[enteredEmail][5].ToString(), userDictionary[enteredEmail][3].ToString(), userDictionary[enteredEmail][4].ToString(), (int)userDictionary[enteredEmail][8]);
                }
                else
                {
                    user = new ();
                    Console.WriteLine("error");
                }
                Console.WriteLine(welcomeBack, user.GetName());
            }
            //log out, make the current email and password null
            void resetUser()
            {
                if (userInput == travellerMenu_LOGOUT || userInput == frequentFlyerMenu_LOGOUT || userInput == flightManagerMenu_LOGOUT)
                {
                    enteredEmail = "";
                    user = null;
                    flight = null;
                }
            }
            void retrieveAccountDetails()
            {
                Console.WriteLine("Your details.");
                Console.WriteLine("Name: " + user.GetName());
                Console.WriteLine("Age: " + user.GetAge());
                Console.WriteLine("Mobile phone number: " + user.GetMobile());
                Console.WriteLine("Email: " + user.GetEmail());
                if (user is FrequentFlyer)
                {
                    Console.WriteLine("Frequent flyer number: " + user.GetFrequentFlyerNumber());
                    Console.WriteLine("Frequent flyer points: " + user.GetFrequentFlyerPoints());
                }
                if (user is FlightManager)
                {
                    Console.WriteLine("Staff ID: " + user.GetStaffID());
                }
            }
            void changePassword()
            {
                //confirm current password
                passwordMatchesEmail(changePassowrdPrompt, errorPasswordDOesNotMatchPassword);
                //ask for new password
                Console.WriteLine(newPasswordPrompt);
                tempInput = Console.ReadLine();
                //check new password is valid
                checkPassword(tempInput);
                string newPassword = tempInput;
                //sets current password as the new password
                user.UserPassword = newPassword;
                userDictionary[enteredEmail][4] = newPassword;
            }
            //asks user to input their frequent flyer number, checks input is valid using isNumber(), converts to int, then checks the input is within range
            void inputFFNumber()
            {
                Console.WriteLine(ffNumberPrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (isNumber(tempInput) == false)
                {
                    Console.WriteLine(errorInvalidValue);
                    inputFFNumber();
                }
                else
                {
                    //convert string to int
                    tempInputInt = int.Parse(tempInput);
                    //number is between 100000 and 999999 inclusive, repeat until true
                    if (tempInputInt >= 100000 && tempInputInt <= 999999)
                    {
                        ffnumber = tempInputInt;
                    }
                    else
                    {
                        Console.WriteLine(errorFFNumberInvalid);
                        inputFFNumber();
                    }
                }
            }
            //asks user to input their frequent flyer points, checks input is valid using isNumber(), converts to int, then checks the input is within range
            void inputFFPoints()
            {
                Console.WriteLine(ffPointsPrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (isNumber(tempInput) == false)
                {
                    Console.WriteLine(errorInvalidValue);
                    inputFFPoints();
                }
                else
                {
                    //convert string to int
                    tempInputInt = int.Parse(tempInput);
                    //number is between 100000 and 999999 inclusive, repeat until true
                    if (tempInputInt >= 0 && tempInputInt <= 1000000)
                    {
                        ffpoints = tempInputInt;
                    }
                    else
                    {
                        Console.WriteLine(errorFFPointsInvalid);
                        inputFFPoints();
                    }
                }
            }
            //asks user to input their staffID, checks input is valid using isNumber(), converts to int, then checks the input is within range
            void inputStaffID()
            {
                Console.WriteLine(staffIDPrompt);
                tempInput = Console.ReadLine();
                //if check returns false, repeat function
                if (isNumber(tempInput) == false)
                {
                    Console.WriteLine(errorStaffIDInvalid);
                    inputStaffID();
                }
                else
                {
                    //convert string to int
                    tempInputInt = int.Parse(tempInput);
                    //number is between 100000 and 999999 inclusive, repeat until true
                    if (tempInputInt >= 1000 && tempInputInt <= 9000)
                    {
                        staffid = tempInputInt;
                    }
                    else
                    {
                        Console.WriteLine(errorStaffIDInvalid);
                        inputStaffID();
                    }
                }
            }
            //displays airline menu, then asks user to choose one, sets airline and airline code
            //modify if adding or subtracting airlines
            void inputAirline()
            {
                airlineMenuSelection();
                tempInput = Console.ReadLine();
                switch (tempInput)
                {
                    case airlineMenu_JETSTAR:
                        airline = airline1;
                        airlineCode = airlineCode1;
                        break;
                    case airlineMenu_QANTAS:
                        airline = airline2;
                        airlineCode = airlineCode2;
                        break;
                    case airlineMenu_REGIONALEXPRESS:
                        airline = airline3;
                        airlineCode = airlineCode3;
                        break;
                    case airlineMenu_VIRGIN:
                        airline = airline4;
                        airlineCode = airlineCode4;
                        break;
                    case airlineMenu_FLYPELICAN:
                        airline = airline5;
                        airlineCode = airlineCode5;
                        break;
                    default:
                        Console.WriteLine(errorAirlineInvalid);
                        inputAirline();
                        break;
                }
            }
            //displays city menu, then asks user to choose one, sets departing city
            //modify if adding or subtracting cities
            void inputDepartingCity()
            {
                flightStatus = flightStatus1;
                cityMenuSelection(departingCityPrompt);
                tempInput = Console.ReadLine();
                switch (tempInput)
                {
                    case cityMenu_SYDNEY:
                        departingCity = city1;
                        break;
                    case cityMenu_MELBOURNE:
                        departingCity = city2;
                        break;
                    case cityMenu_ROCKHAMPTON:
                        departingCity = city3;
                        break;
                    case cityMenu_ADELAIDE:
                        departingCity = city4;
                        break;
                    case cityMenu_PERTH:
                        departingCity = city5;
                        break;
                    default:
                        Console.WriteLine(errorDepartingCityInvalid);
                        inputDepartingCity();
                        break;
                }
            }
            //displays city menu, then asks user to choose one, sets arriving city
            //modify if adding or subtracting cities
            void inputArrivingCity()
            {
                flightStatus = flightStatus2;
                cityMenuSelection(arrivingCityPrompt);
                tempInput = Console.ReadLine();
                switch (tempInput)
                {
                    case cityMenu_SYDNEY:
                        arrivingCity = city1;
                        break;
                    case cityMenu_MELBOURNE:
                        arrivingCity = city2;
                        break;
                    case cityMenu_ROCKHAMPTON:
                        arrivingCity = city3;
                        break;
                    case cityMenu_ADELAIDE:
                        arrivingCity = city4;
                        break;
                    case cityMenu_PERTH:
                        arrivingCity = city5;
                        break;
                    default:
                        Console.WriteLine(errorArrivingCityInvalid);
                        inputArrivingCity();
                        break;
                }
            }
            //asks user to input flightID, checks valid input using isNumber() and then checks input is within range
            void inputFlightID()
            {
                Console.WriteLine(flightIDPrompt);
                tempInput = Console.ReadLine();
                if (isNumber(tempInput) == true)
                {
                    tempInputInt = int.Parse(tempInput);
                    if (tempInputInt >= 100 && tempInputInt <= 900)
                    {
                        flightID = airlineCode + tempInput;
                    }
                    //if false, repeat function
                    else
                    {
                        Console.WriteLine(errorFlightIDInvalid);
                        inputFlightID();
                    }
                }
                else
                {
                    Console.WriteLine(errorFlightIDInvalid);
                    inputFlightID();
                }
            }
            //asks user for planeID, checks using isNumber(), converts to int, checks input is within range, then check planeID is unique
            void inputPlaneID()
            {
                tempInput = "";
                tempInputInt = 0;
                Console.WriteLine(planeIDPrompt);
                tempInput = Console.ReadLine();
                if (isNumber(tempInput) == true)
                {
                    tempInputInt = int.Parse(tempInput);
                    if (tempInputInt >= 0 && tempInputInt <= 9)
                    {
                        string tempPlaneID = airlineCode + tempInputInt + flightStatus;

                        //if (flightDictionary.ContainsKey(tempPlaneID))
                        //{
                        //    //repeat until valid
                        //    Console.WriteLine(errorPlaneIDInvalid);
                        //    inputPlaneID();
                        //}
                        //else
                        //{
                            planeID = tempPlaneID;
                        //}
                    }
                    else
                    {
                        //repeat until valid
                        Console.WriteLine(errorPlaneIDInvalid);
                        inputPlaneID();
                    }
                }
                else
                {
                    //repeat until valid
                    Console.WriteLine(errorPlaneIDInvalid);
                    inputPlaneID();
                }
            }
            //check input is in correct format and valid range
            bool isTime(string input)
            {
                string[] flightTimeArray = input.Split(':');
                int timeHour = int.Parse(flightTimeArray[0]);
                int timeMinute = int.Parse(flightTimeArray[1]);
                if (timeHour >= 0 && timeHour <= 23)
                {
                    if (timeMinute >= 0 && timeMinute <= 59)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            //checks date is in correct format and valid range
            bool isDate(string input)
            {
                string[] flightDateArray = input.Split('/');
                int dateDay = int.Parse(flightDateArray[0]);
                int dateMonth = int.Parse(flightDateArray[1]);
                int dateYear = int.Parse(flightDateArray[2]);
                if (dateYear >= 2025 && dateYear <= 9999)
                {
                    if (dateMonth >= 1 && dateMonth <= 12)
                    {
                        //does not need to deal with which month it is or if it is a leap year (but set up to do so if required)
                        if (dateDay >= 1 && dateDay <= 31)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            //asks user to input the date and time for the arrival flight, checks using isTime() and isDate()
            void inputArrivalDateTime()
            {
                Console.WriteLine(arrivalDateTimePrompt);
                tempInput = Console.ReadLine();
                string[] dateTimeArray = tempInput.Split(' ');
                flightArrivalTime = dateTimeArray[0];
                if (isTime(flightArrivalTime) == false)
                {
                    //repeat until valid
                    Console.WriteLine(errorDateTimeInvalid);
                    inputDepartingDateTime();
                }
                flightArrivalDate = dateTimeArray[1];
                if (isDate(flightArrivalDate) == false)
                {
                    //repeat until valid
                    Console.WriteLine(errorDateTimeInvalid);
                    inputDepartingDateTime();
                }
            }
            //asks user to input the date and time for the departure flight, checks using isTime() and isDate()
            void inputDepartingDateTime()
            {
                Console.WriteLine(departureDateTimePrompt);
                tempInput = Console.ReadLine();
                string[] dateTimeArray = tempInput.Split(' ');
                flightDepartureTime = dateTimeArray[0];
                if (isTime(flightDepartureTime) == false)
                {
                    Console.WriteLine(errorDateTimeInvalid);
                    inputDepartingDateTime();
                }
                flightDepartureDate = dateTimeArray[1];
                if (isDate(flightDepartureDate) == false)
                {
                    Console.WriteLine(errorDateTimeInvalid);
                    inputDepartingDateTime();
                }

            }
            //shows all arrival flights
            void retrieveArrivalFlights(string prompt)
            {
                Console.WriteLine(prompt);
                //clears all rows in the arrivingFlightsDictionary (new flights may have been added since)
                foreach (var key in arrivingFlightsDictionary)
                {
                    arrivingFlightsDictionary.Remove(key.Key);
                }
                //creates new rows for arrivingFlightsDictionary using date and time, and counts number
                foreach (var flight in flightDictionary)
                {
                    flightID = flight.Key;
                    if (flightDictionary[flightID][0].ToString() == flightStatus1)
                    {
                        string time = flightDictionary[flightID][4].ToString();
                        string[] flightTimeArray = time.Split(':');
                        int timeHourMinute = int.Parse(flightTimeArray[0] + flightTimeArray[1]);
                        arrivingFlightsDictionary.Add(flightDictionary[flightID][6].ToString(), timeHourMinute);
                        numberOfArrivalFlights++;
                    }
                }
                //if no arriving flights
                if (numberOfArrivalFlights == 0)
                {
                    Console.WriteLine(noArrivalFlights);
                }
                //if there is arriving flights
                else
                {
                    //order arrivingFlightsDictionary in an ordered list by value (date and time)
                    var arrivingFlightsDictionarySorted = arrivingFlightsDictionary.OrderBy(x => x.Value);
                    //print out all arrivingFlightsDictionarySorted
                    foreach (var element in arrivingFlightsDictionarySorted)
                    {
                        planeID = element.Key;
                        Console.WriteLine(arrivingFlightInformation, flightDictionary[planeID][3], flightDictionary[planeID][1], flightDictionary[planeID][4], flightDictionary[planeID][5], flightDictionary[planeID][2], flightDictionary[planeID][6]);
                    }
                }
            }
            //shows all departure flights
            void retrieveDepartureFlights(string prompt)
            {
                Console.WriteLine(prompt);
                //clears all rows in the departingFlightsDictionary (new flights may have been added since)
                foreach (var key in departingFlightsDictionary)
                {
                    departingFlightsDictionary.Remove(key.Key);
                }
                //creates new rows for departingFlightsDictionary using date and time, and counts number
                foreach (var flight in flightDictionary)
                {
                    flightID = flight.Key;
                    if (flightDictionary[flightID][0].ToString() == flightStatus2)
                    {
                        string time = flightDictionary[flightID][4].ToString();
                        string[] flightTimeArray = time.Split(':');
                        int timeHourMinute = int.Parse(flightTimeArray[0] + flightTimeArray[1]);
                        departingFlightsDictionary.Add(flightDictionary[flightID][6].ToString(), timeHourMinute);
                        numberOfDepartureFlights++;
                    }
                }
                //if no departing flights
                if (numberOfDepartureFlights == 0)
                {
                    Console.WriteLine(noDepartureFlights);
                }
                //if there is departing flights
                else
                {
                    //order departingFlightsDictionary in an ordered list by value (date and time)
                    var departingFlightsDictionarySorted = departingFlightsDictionary.OrderBy(x => x.Value);
                    //print out all departingFlightsDictionarySorted
                    foreach (var element in departingFlightsDictionarySorted)
                    {
                        planeID = element.Key;
                        Console.WriteLine(departingFlightInformation, flightDictionary[planeID][3], flightDictionary[planeID][1], flightDictionary[planeID][4], flightDictionary[planeID][5], flightDictionary[planeID][2], flightDictionary[planeID][6]);
                    }
                }
            }
            void displayArrivalFlights()
            {
                Console.WriteLine(enterArrivalFlightPrompt);
                //reset each time, used to increment printed list
                numberOfArrivalFlightsAvailable = 0;
                //to make sure arrivingFlightsDictionary is sorted
                var arrivingFlightsDictionarySorted = arrivingFlightsDictionary.OrderBy(x => x.Value);
                //print all elements in arrivingFlightsDictionarySorted
                foreach (var element in arrivingFlightsDictionarySorted)
                {
                    numberOfArrivalFlightsAvailable++;
                    planeID = element.Key;
                    Console.WriteLine(numberOfArrivalFlightsAvailable + ". " + arrivingFlightInformation, flightDictionary[planeID][3], flightDictionary[planeID][1], flightDictionary[planeID][4], flightDictionary[planeID][5], flightDictionary[planeID][2], flightDictionary[planeID][6]);
                }
            }
            bool checkArrivalIsAfterDeparture(string input)
            {
                string arrivalDateTime = "";
                string departureDateTime = "";
                bool arrivalIsAfterDeparture = true;
                //if no departure flights, then nothing to compare to
                if (checkForDepartureFlightBooked() == true)
                {
                    //loop through bookedFlightsDictionary, find the departure flight of the current user, get departure time
                    foreach (var flight in bookedFlightsDictionary)
                    {
                        emailAndFlightID = flight.Key;
                        if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == flightStatus2)
                        {
                            departureDateTime = bookedFlightsDictionary[emailAndFlightID][4].ToString();
                        }
                    }
                    //convert departing date and time into int
                    string[] departureDateTimeArray = departureDateTime.Split(':');
                    int departureTimeHour = int.Parse(departureDateTimeArray[0]);
                    int departureTimeMinute = int.Parse(departureDateTimeArray[1]);
                    //convert arriving date and time into int
                    arrivalDateTime = flightDictionary[input][4].ToString();
                    string[] arrivalDateTimeArray = arrivalDateTime.Split(":");
                    int arrivalTimeHour = int.Parse(arrivalDateTimeArray[0]);
                    int arrivalTimeMinute = int.Parse(arrivalDateTimeArray[1]);
                    //compare dates and time
                    if (departureTimeHour <= arrivalTimeHour) 
                    {
                        if (departureTimeMinute <= arrivalTimeMinute)
                        {
                            arrivalIsAfterDeparture = false;
                        }
                    }
                }
                return arrivalIsAfterDeparture;
            }
            //asks user to choose an arrival flight to be used after displaying flights (separate methods because this method needs to be repeated without displaying flights again)
            void chooseAvailableArrivalFlight()
            {
                Console.WriteLine(enterChoiceBetween1Andi, numberOfArrivalFlightsAvailable);
                tempInput = Console.ReadLine();
                //checks input is number
                if (isNumber(tempInput) == true)
                {
                    //convert to int
                    tempInputInt = int.Parse(tempInput);
                    //check input is within given range
                    if (tempInputInt >= 1 && tempInputInt <= numberOfArrivalFlightsAvailable)
                    {
                        int i = 0;
                        //loop through arrivingFlightsDictionary to find where the number correlates to planeID
                        foreach (var element in arrivingFlightsDictionary)
                        {
                            i++;
                            if (i == tempInputInt)
                            {
                                planeID = element.Key;
                                //checks this flight is a valid choice and is not before departure flight
                                if (checkArrivalIsAfterDeparture(planeID) == false)
                                {
                                    Console.WriteLine(errorArrivalMustBeAfterDepartrue);
                                    displayArrivalFlights();
                                    chooseAvailableArrivalFlight();
                                }
                            }
                        }
                    }
                    else
                    {
                        //repeat until valid
                        Console.WriteLine(errorSeatOutOfRange);
                        chooseAvailableArrivalFlight();
                    }
                }
                else
                {
                    //repeat until valid
                    Console.WriteLine(errorSeatOutOfRange);
                    chooseAvailableArrivalFlight();
                }
            }
            
            void displayDepartureFlights()
            {
                Console.WriteLine(enterDepartureFlightPrompt);
                //reset each time, used to increment printed list
                numberOfDepartureFlightsAvailable = 0;
                //to make sure departingFlightsDictionary is sorted
                var departingFlightsDictionarySorted = departingFlightsDictionary.OrderBy(x => x.Value);
                //print all elements in departingFlightsDictionarySorted
                foreach (var element in departingFlightsDictionarySorted)
                {
                    numberOfDepartureFlightsAvailable++;
                    planeID = element.Key;
                    Console.WriteLine(numberOfDepartureFlightsAvailable + ". " + departingFlightInformation, flightDictionary[planeID][3], flightDictionary[planeID][1], flightDictionary[planeID][4], flightDictionary[planeID][5], flightDictionary[planeID][2], flightDictionary[planeID][6]);
                }
            }
            bool checkDepartureIsAfterArrival(string input)
            {
                string arrivalDateTime = "";
                string departureDateTime = "";
                bool departureIsAfterArrival = true;
                //if no arrival flights, then nothing to compare to
                if (checkForArrivalFlightBooked() == true)
                {
                    //loop through bookedFlightsDictionary, find the arrival flight of the current user, get arrival time
                    foreach (var flight in bookedFlightsDictionary)
                    {
                        emailAndFlightID = flight.Key;
                        if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == flightStatus1)
                        {
                            arrivalDateTime = bookedFlightsDictionary[emailAndFlightID][4].ToString();
                        }
                    }
                    //convert arriving date and time into int
                    string[] arrivalDateTimeArray = arrivalDateTime.Split(':');
                    int arrivalTimeHour = int.Parse(arrivalDateTimeArray[0]);
                    int arrivalTimeMinute = int.Parse(arrivalDateTimeArray[1]);
                    //convert departing date and time into int
                    departureDateTime = flightDictionary[input][4].ToString();
                    string[] departureDateTimeArray = departureDateTime.Split(":");
                    int departureTimeHour = int.Parse(departureDateTimeArray[0]);
                    int departureTimeMinute = int.Parse(departureDateTimeArray[1]);
                    //compare dates and time
                    if (departureTimeHour <= arrivalTimeHour)
                    {
                        if (departureTimeMinute <= arrivalTimeMinute)
                        {
                            departureIsAfterArrival = false;
                        }
                    }
                }
                return departureIsAfterArrival;
            }
            //asks user to choose an departure flight to be used after displaying flights (separate methods because this method needs to be repeated without displaying flights again)
            void chooseAvailableDepartureFlight()
            {
                Console.WriteLine(enterChoiceBetween1Andi, numberOfDepartureFlightsAvailable);
                tempInput = Console.ReadLine();
                //checks input is number
                if (isNumber(tempInput) == true)
                {
                    //convert to int
                    tempInputInt = int.Parse(tempInput);
                    //check input is within given range
                    if (tempInputInt >= 1 && tempInputInt <= numberOfDepartureFlightsAvailable)
                    {
                        int i = 0;
                        //loop through departingFlightsDictionary to find where the number correlates to planeID
                        foreach (var element in departingFlightsDictionary)
                        {
                            i++;
                            if (i == tempInputInt)
                            {
                                planeID = element.Key;
                                //checks this flight is a valid choice and is not before arrival flight
                                if (checkDepartureIsAfterArrival(planeID) == false)
                                {
                                    Console.WriteLine(errorDepartureMustBeAfterArrival);
                                    displayDepartureFlights();
                                    chooseAvailableDepartureFlight();
                                }
                            }
                        }
                    }
                    else
                    {
                        //repeat until valid
                        Console.WriteLine(errorSeatOutOfRange);
                        chooseAvailableDepartureFlight();
                    }
                }
                else
                {
                    //repeat until valid
                    Console.WriteLine(errorSeatOutOfRange);
                    chooseAvailableDepartureFlight();
                }
            }
            //asks user for a seat row only, checks for valid format and range
            void chooseSeatRow()
            {
                Console.WriteLine(enterRowBetween1Andi, maxNumberOfRows); 
                tempInput = Console.ReadLine();
                if (isNumber(tempInput) == true)
                {
                    tempInputInt = int.Parse(tempInput);
                    if (tempInputInt >= 1 && tempInputInt <= 10)
                    {
                        seatRow = tempInputInt;
                    }
                    else
                    {
                        //repeat until valid
                        Console.WriteLine(errorSeatRowInvalid);
                        chooseSeatRow();
                    }
                }
                else
                {
                    //repeat until valid
                    Console.WriteLine(errorSeatRowInvalid);
                    chooseSeatRow();
                }
            }
            //asks user for seat column only, checks for valid format and range
            void chooseSeatColumn()
            {
                Console.WriteLine(enterColumnBetweenAAndi, (char)((int)'A' + maxNumberOfColumns - 1)); 
                tempInput = Console.ReadLine();
                if (tempInput.Length == 1)
                {
                    if (tempInput == "A" || tempInput == "B" || tempInput == "C" || tempInput == "D")
                    {
                        seatColumn = tempInput;
                    }
                    else
                    {
                        //repeat until valid
                        Console.WriteLine(errorSeatColumnInvalid);
                        chooseSeatColumn();
                    }
                }
                else
                {
                    //repeat until valid
                    Console.WriteLine(errorSeatColumnInvalid);
                    chooseSeatColumn();
                }
            }
            //checks the current is seat is available or not
            bool isSeatOccupied()
            {
                bool seatOccupied = false;
                string emailAndFlightIDSeatOccCheck = "";
                //loop though the booked flights
                foreach (var flight in bookedFlightsDictionary)
                {
                    emailAndFlightIDSeatOccCheck = flight.Key;
                    //if this booked flight is the same flight and the same seat 
                    if (flightDictionary[planeID][3] == bookedFlightsDictionary[emailAndFlightIDSeatOccCheck][2] && flightDictionary[planeID][0] == bookedFlightsDictionary[emailAndFlightIDSeatOccCheck][1] && seat == bookedFlightsDictionary[emailAndFlightIDSeatOccCheck][6].ToString())
                    {
                        seatOccupied = true;
                        currentSeatOccupantEmailAndFlightID = emailAndFlightIDSeatOccCheck;
                        int tempInt = emailAndFlightIDSeatOccCheck.Length - 7;
                        currentSeatOccupantEmail = emailAndFlightIDSeatOccCheck[..tempInt];
                        break;
                    }
                }
                return seatOccupied;
            }
            //asks user to choose seat, using chooseSeatRow() and chooseSeatColumn(), checks seat is valid (isSeatOccupied()) based if the current occupant is a traveller or frequent flyer
            void chooseSeating()
            {
                chooseSeatRow();
                chooseSeatColumn();
                //seat to be checked
                seat = seatRow + ":" + seatColumn;
                //check if current user is a traveller
                if (userDictionary[enteredEmail][0].ToString() == userType1)
                {
                    //if seat occupied, repeat function until chosen seat is available
                    if (isSeatOccupied() == true)
                    {
                        Console.WriteLine(errorSeatOccupied);
                        chooseSeating();
                    }
                }
                //check if current user is a frequent flyer
                if (userDictionary[enteredEmail][0].ToString() == userType2)
                {
                    if (isSeatOccupied() == true)
                    {
                        //if current occupant is a traveller
                        if (userDictionary[currentSeatOccupantEmail][0].ToString() == userType1)
                        {
                            //find the seat row
                            for (int i = 0; i < seatingArray.GetLength(0); i++)
                            {
                                //find the seat column
                                for (int j = 0; j < seatingArray.GetLength(1); j++)
                                {
                                    //once the seat is found
                                    if (seatingArray[i, j].ToString() == seat)
                                    {
                                        string newSeat = "";
                                        //if the occupied seat is at the very end of the array, go to the start of the array
                                        if (seat == seatingArray[seatingArray.GetLength(0) - 1, seatingArray.GetLength(1) - 1].ToString())
                                        {
                                            newSeat = seatingArray[0, 0];
                                        }
                                        //if not the increment along
                                        else
                                        {
                                            //if seat is on the end, add a row and set coumn to 0
                                            if (j == 3)
                                            {
                                                newSeat = seatingArray[i + 1, 0];
                                            }
                                            //otherwise, move seat one over by column
                                            else
                                            {
                                                newSeat = seatingArray[i, j + 1];
                                            }
                                        }
                                        //set current user's seat to the new placement
                                        bookedFlightsDictionary[currentSeatOccupantEmailAndFlightID][6] = newSeat;
                                    }
                                }
                            }
                        }
                        //if current seat occupant is also frequent flyer, repeat function until available seat is found
                        if (bookedFlightsDictionary[currentSeatOccupantEmailAndFlightID][1].ToString() == userType2)
                        {
                            Console.WriteLine(errorSeatOccupied);
                            chooseSeating();
                        }
                    }
                }
            }
            //checks that the current user does not have an arrival flight booked
            bool checkForArrivalFlightBooked()
            {
                bool arrivalFlightExists = false;
                //loop through all booked flights
                foreach (var flight in bookedFlightsDictionary)
                {
                    emailAndFlightID = flight.Key;
                    //if the current user has a flight booked and that flight is registered as an arrival flight
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == flightStatus1)
                    {
                        arrivalFlightExists = true;
                    }
                }
                return arrivalFlightExists;
            }
            //checks that the current user does not have an departure flight booked
            bool checkForDepartureFlightBooked()
            {
                bool departureFlightExists = false;
                //loop through all booked flights
                foreach (var flight in bookedFlightsDictionary)
                {
                    emailAndFlightID = flight.Key;
                    //if the current user has a flight booked and that flight is registered as a departure flight
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail)
                    {
                        if (bookedFlightsDictionary[emailAndFlightID][1].ToString() == flightStatus2)
                        {
                            departureFlightExists = true;
                        }
                    }
                }
                return departureFlightExists;
            }
            void delayTime(string DTplaneID, int DTtempInputInt)
            {
                string newHourString = "";
                string newMinuteString = "";
                string newTime = "";
                int newHour = 0;
                int newMinute = 0;
                string currentTimeString = flightDictionary[DTplaneID][4].ToString();
                string[] currentTimeArray = currentTimeString.Split(":");
                int currentTimeHour = int.Parse(currentTimeArray[0]);
                int currentTimeMinute = int.Parse(currentTimeArray[1]);
                newHour = currentTimeHour;
                newMinute = currentTimeMinute + DTtempInputInt;
                //if new minute exceeds 60 minutes increment by an hour
                if (newMinute >= 60)
                {
                    while (newMinute >= 60)
                    {
                        newMinute -= 60;
                        newHour++;
                    }
                }
                //formating: add a 0 to the string if less than 10
                if (newHour < 10)
                {
                    newHourString = "0" + newHour.ToString();
                }
                else
                {
                    newHourString = newHour.ToString();
                }
                //formating: add a 0 to the string if less than 10
                if (newMinute < 10)
                {
                    newMinuteString = "0" + newMinute.ToString();
                }
                else
                {
                    newMinuteString = newMinute.ToString();
                }
                //finally new time
                newTime = newHourString + ":" + newMinuteString;
                //set time to new time
                flightDictionary[DTplaneID][4] = newTime;
                foreach (var flight in bookedFlightsDictionary)
                {
                    emailAndFlightID = flight.Key;
                    if (bookedFlightsDictionary[emailAndFlightID][6].ToString() == DTplaneID)
                    {
                        bookedFlightsDictionary[emailAndFlightID][4] = newTime;
                        break;
                    }
                }
            }
            //uses delayFlight() to delay arrival flight
            void delayArrivalFlight()
            {
                //no arrival flights, can't continue
                if (arrivingFlightsDictionary.Count == 0)
                {
                    Console.WriteLine(noArrivalFLightAtAirport);
                }
                else
                {
                    //show all arrival flights and get user input
                    displayArrivalFlights();
                    Console.WriteLine(enterChoiceBetween1Andi, numberOfArrivalFlightsAvailable);
                    tempInput = Console.ReadLine();
                    //select the correct planeID
                    if (isNumber(tempInput) == true)
                    {
                        tempInputInt = int.Parse(tempInput);
                        if (tempInputInt >= 1 && tempInputInt <= numberOfArrivalFlightsAvailable)
                        {
                            int i = 0;
                            foreach (var element in flightDictionary)
                            {
                                i++;
                                if (tempInputInt == i)
                                {
                                    planeID = element.Key;
                                    break;
                                }
                            }
                        }
                    }
                    //ask user to input delay minutes
                    Console.WriteLine(enterMinutesDelayed);
                    tempInput = Console.ReadLine();
                    if (isNumber(tempInput) == true)
                    {
                        tempInputInt = int.Parse(tempInput);
                        delayTime(planeID, tempInputInt);
                    }
                    //if there is a delayed arrival flight, delay corresponding departure flight

                    string correspondingDeparturePlaneID = planeID[..4] + "D";
                    if (flightDictionary.ContainsKey(correspondingDeparturePlaneID))
                    {
                        delayTime(correspondingDeparturePlaneID, tempInputInt);
                    }
                }
            }
            //uses delayFlight() to delay departure flight
            void delayDepartureFlight()
            {
                //no departure flights, can't continue
                if (departingFlightsDictionary.Count == 0)
                {
                    Console.WriteLine(noDepartureFLightAtAirport);
                }
                else
                {
                    //show all arrival flights and get user input
                    displayDepartureFlights();
                    Console.WriteLine(enterChoiceBetween1Andi, numberOfDepartureFlightsAvailable);
                    tempInput = Console.ReadLine();
                    //select the correct planeID
                    if (isNumber(tempInput) == true)
                    {
                        tempInputInt = int.Parse(tempInput);
                        if (tempInputInt >= 1 && tempInputInt <= numberOfDepartureFlightsAvailable)
                        {
                            int i = 0;
                            foreach (var element in flightDictionary)
                            {
                                i++;
                                if (tempInputInt == i)
                                {
                                    planeID = element.Key;
                                    break;
                                }
                            }
                        }
                    }
                    //ask user to input delay minutes
                    Console.WriteLine(enterMinutesDelayed);
                    tempInput = Console.ReadLine();
                    if (isNumber(tempInput) == true)
                    {
                        tempInputInt = int.Parse(tempInput);
                        delayTime(planeID, tempInputInt);
                    }
                }
            }
            //full process of booking an arrival flight
            void bookArrivalFlight()
            {
                //make sure the user does not already have an arrival flight booked
                if (checkForArrivalFlightBooked() == false)
                {
                    displayArrivalFlights();
                    chooseAvailableArrivalFlight();
                    if (flightDictionary[planeID][0].ToString() == flightStatus1)
                    {
                        flight = new ArrivingFlight(flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString());
                    }
                    else if (flightDictionary[planeID][0].ToString() == flightStatus2)
                    {
                        flight = new DepartingFlight(flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString());
                    }
                    else
                    {
                        flight = new DepartingFlight("", "", "", "", "", "");
                    }
                    chooseSeating();
                    emailAndFlightID = enteredEmail + flightDictionary[planeID][3] + flightDictionary[planeID][0];
                    if (flightDictionary[planeID][0].ToString() == flightStatus1)
                    {
                        bookedFlight = new BookedArrivingFlight(emailAndFlightID, enteredEmail, flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString(), seat);
                    }
                    else if (flightDictionary[planeID][0].ToString() == flightStatus2)
                    {
                        bookedFlight = new BookedDepartingFlight(emailAndFlightID, enteredEmail, flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString(), seat);
                    }
                    else
                    {
                        bookedFlight = new BookedDepartingFlight(emailAndFlightID, enteredEmail, "", "", "", "", "", "", "");
                    }
                    //add to dictionary for searching and referencing
                    bookedFlightsDictionary.Add(emailAndFlightID, [enteredEmail, flightDictionary[planeID][0], flight.GetFlightID(), flight.GetCity(), flight.GetTime(), flight.GetDate(), seat, flight.GetPlaneID()]);
                    Console.WriteLine(bookedArrivingFlight, bookedFlight.GetFlightID(), bookedFlight.GetCity(), bookedFlight.GetTime(), bookedFlight.GetDate(), bookedFlight.GetSeat());
                }
                else
                {
                    Console.WriteLine(errorArrivalFlightBooked);
                }
            }
            //full process of booking a departure flight
            void bookDepartureFlight()
            {
                //make sure the user does not already have a departure flight booked
                if (checkForDepartureFlightBooked() == false)
                {
                    displayDepartureFlights();
                    chooseAvailableDepartureFlight();
                    if (flightDictionary[planeID][0].ToString() == flightStatus1)
                    {
                        flight = new ArrivingFlight(flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString());
                    }
                    else if (flightDictionary[planeID][0].ToString() == flightStatus2)
                    {
                        flight = new DepartingFlight(flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString());
                    }
                    else
                    {
                        flight = new DepartingFlight("", "", "", "", "", "");
                    }
                    chooseSeating();
                    emailAndFlightID = enteredEmail + flightDictionary[planeID][3] + flightDictionary[planeID][0];
                    if (flightDictionary[planeID][0].ToString() == flightStatus1)
                    {
                        bookedFlight = new BookedArrivingFlight(emailAndFlightID, enteredEmail, flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString(), seat);
                    }
                    else if (flightDictionary[planeID][0].ToString() == flightStatus2)
                    {
                        bookedFlight = new BookedDepartingFlight(emailAndFlightID, enteredEmail, flightDictionary[planeID][6].ToString(), flightDictionary[planeID][1].ToString(), flightDictionary[planeID][2].ToString(), flightDictionary[planeID][3].ToString(), flightDictionary[planeID][4].ToString(), flightDictionary[planeID][5].ToString(), seat);
                    }
                    else
                    {
                        bookedFlight = new BookedDepartingFlight(emailAndFlightID, enteredEmail, "", "", "", "", "", "", "");
                    }
                    //add to dictionary for searching and referencing
                    bookedFlightsDictionary.Add(emailAndFlightID, [enteredEmail, flightDictionary[planeID][0], flight.GetFlightID(), flight.GetCity(), flight.GetTime(), flight.GetDate(), seat, flight.GetPlaneID()]);
                    Console.WriteLine(bookedDepartingFlight, bookedFlight.GetFlightID(), bookedFlight.GetCity(), bookedFlight.GetTime(), bookedFlight.GetDate(), bookedFlight.GetSeat());
                }
                else
                {
                    Console.WriteLine(errorDepartureFlightBooked);
                }
            }
            //print the booked flights for the current user
            void showBookedFlightDetails()
            {
                Console.WriteLine(showBFDetailsHeading, userDictionary[enteredEmail][1]);
                //find and print if the booked flight matches current email and flightStatus A
                foreach (var element in bookedFlightsDictionary)
                {
                    emailAndFlightID = element.Key;
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == "A")
                    {
                        Console.WriteLine(showArrivalFlight, bookedFlightsDictionary[emailAndFlightID][2], bookedFlightsDictionary[emailAndFlightID][3], bookedFlightsDictionary[emailAndFlightID][4], bookedFlightsDictionary[emailAndFlightID][5], bookedFlightsDictionary[emailAndFlightID][6]);
                    }
                }
                //find and print if the booked flight matches current email and flightStatus D
                foreach (var element in bookedFlightsDictionary)
                {
                    emailAndFlightID = element.Key;
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == "D")
                    {
                        Console.WriteLine(showDepartureFlight, bookedFlightsDictionary[emailAndFlightID][2], bookedFlightsDictionary[emailAndFlightID][3], bookedFlightsDictionary[emailAndFlightID][4], bookedFlightsDictionary[emailAndFlightID][5], bookedFlightsDictionary[emailAndFlightID][6]);
                    }
                }
            }
            void showFrequentFlyerPoints()
            {
                Console.WriteLine(showCurrentPoints, ffpoints.ToString("N0"));
                newPoints = ffpoints;
                userBookedFlight = 0;
                //if the booked flight matches current email and flightStatus A, add city points to total
                foreach (var element in bookedFlightsDictionary)
                {
                    emailAndFlightID = element.Key;
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == "A")
                    {
                        ffPointsPerCity(bookedFlightsDictionary[emailAndFlightID][3].ToString());
                        newPoints += cityPoints;
                        userBookedFlight++;
                        Console.WriteLine(newPointsFromArrival, cityPoints.ToString("N0"));
                    }
                }
                //if the booked flight matches current email and flightStatus D, add city points to total
                foreach (var element in bookedFlightsDictionary)
                {
                    emailAndFlightID = element.Key;
                    if (bookedFlightsDictionary[emailAndFlightID][0].ToString() == enteredEmail && bookedFlightsDictionary[emailAndFlightID][1].ToString() == "D")
                    {
                        ffPointsPerCity(bookedFlightsDictionary[emailAndFlightID][3].ToString());
                        newPoints += cityPoints;
                        userBookedFlight++;
                        Console.WriteLine(newPointsFromDeparture, cityPoints.ToString("N0"));
                    }
                }
                //two flights, plural
                if (userBookedFlight == 2)
                {
                    Console.WriteLine(newPointsAmount2, newPoints.ToString("N0"));
                }
                //one flight, singular
                if (userBookedFlight == 1)
                {
                    Console.WriteLine(newPointsAmount1, newPoints.ToString("N0"));
                }
            }
            void showAllFlights()
            {
                Console.WriteLine();
                retrieveArrivalFlights(listingArrivalFlights);
                retrieveDepartureFlights(listingDepartureFlights);
            }
            //full process of creating an arrival flight
            void createArrivalFlight()
            {
                inputAirline();
                inputDepartingCity();
                inputFlightID();
                inputPlaneID();
                inputArrivalDateTime();
                //checks the email is not being used
                if (flightDictionary.ContainsKey(planeID)) 
                {
                    Console.WriteLine(errorPlaneIDExistingArrival);
                }
                else
                {
                    Console.WriteLine(flightAddedToSystem, flightID, planeID);
                    //add to dictionary for searching and referencing
                    flightDictionary.Add(planeID, [flightStatus, airline, departingCity, flightID, flightArrivalTime, flightArrivalDate, planeID]);
                }
            }
            //full process of creating a departure flight
            void createDepartureFlight()
            {
                inputAirline();
                inputArrivingCity();
                inputFlightID();
                inputPlaneID();
                inputDepartingDateTime();
                //checks the email is not being used
                if (flightDictionary.ContainsKey(planeID)) 
                {
                    Console.WriteLine(errorPlaneIDExistingDeparture);
                }
                else
                {
                    Console.WriteLine(flightAddedToSystem, flightID, planeID);
                    //add to dictionary for searching and referencing
                    flightDictionary.Add(planeID, [flightStatus, airline, arrivingCity, flightID, flightDepartureTime, flightDepartureDate, planeID]);
                }
            }
            


            //start main code
            startSequence();
            while (userInput != start_EXIT)
            {
                //log in
                if (userInput == start_LOGIN) 
                {
                    Console.WriteLine(loginMenu);
                    //makes sure there is currently users
                    if (userDictionary.Count == 0)
                    {
                        Console.WriteLine(errorNoUsers);
                    }
                    else if (userDictionary.Count != 0)
                    {
                        verifyUser();
                        switch (userDictionary[enteredEmail][0])
                        {
                            //log in traveller
                            case userType1:
                                while (userInput != travellerMenu_LOGOUT)
                                {
                                    travellerMenuSelection();
                                    switch (userInput)
                                    {
                                        case travellerMenu_ACCOUNTDETAILS:
                                            retrieveAccountDetails();
                                            break;
                                        case travellerMenu_CHANGEPASSWORD:
                                            changePassword();
                                            break;
                                        case travellerMenu_BOOKARRIVAL:
                                            bookArrivalFlight();
                                            break;
                                        case travellerMenu_BOOKDEPARTURE:
                                            bookDepartureFlight();
                                            break;
                                        case travellerMenu_FLIGHTDETAILS:
                                            showBookedFlightDetails();
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                break;
                            //log in frequent flyer
                            case userType2:
                                while (userInput != frequentFlyerMenu_LOGOUT)
                                {
                                    frequentFlyerMenuSelection();
                                    switch (userInput)
                                    {
                                        case frequentFlyerMenu_ACCOUNTDETAILS:
                                            retrieveAccountDetails();
                                            break;
                                        case frequentFlyerMenu_CHANGEPASSWORD:
                                            changePassword();
                                            break;
                                        case frequentFlyerMenu_BOOKARRIVAL:
                                            bookArrivalFlight();
                                            break;
                                        case frequentFlyerMenu_BOOKDEPARTURE:
                                            bookDepartureFlight();
                                            break;
                                        case frequentFlyerMenu_FLIGHTDETAILS:
                                            showBookedFlightDetails();
                                            break;
                                        case frequentFlyerMenu_POINTS:
                                            showFrequentFlyerPoints();
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                break;
                            //log in flight manager
                            case userType3:
                                while (userInput != flightManagerMenu_LOGOUT)
                                {
                                    flightManagerMenuSelection();
                                    switch (userInput)
                                    {
                                        case flightManagerMenu_ACCOUNTDETAILS:
                                            retrieveAccountDetails();
                                            break;
                                        case flightManagerMenu_CHANGEPASSWORD:
                                            changePassword();
                                            break;
                                        case flightManagerMenu_CREATEARRIVAL:
                                            createArrivalFlight();
                                            break;
                                        case flightManagerMenu_CREATEDEPARTURE:
                                            createDepartureFlight();
                                            break;
                                        case flightManagerMenu_DELAYARRIVAL:
                                            delayArrivalFlight();
                                            break;
                                        case flightManagerMenu_DELAYDEPARTURE:
                                            delayDepartureFlight();
                                            break;
                                        case flightManagerMenu_SEEFLIGHTS:
                                            showAllFlights();
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                break;
                            default: 
                                break;
                        }
                        //log out
                        resetUser();
                    }
                }
                //register
                else if (userInput == start_REGISTER) 
                {
                    newUserTypeSelection();
                    //register traveller
                    if (userInput == newUser_TRAVELLER) 
                    {
                        registerTraveller();
                    }
                    //register frequent flyer
                    else if (userInput == newUser_FREQUENTFLYER)
                    {
                        registerFrequentFlyer();
                    }
                    //register flight manager
                    else if (userInput == newUser_FLIGHTMANAGER)
                    {
                        registerFlightManager();
                    }
                }
                //if pathways end and the input is not start_EXIT, code will fall to here and 
                if (tempInput != start_EXIT)
                {
                    startSequence();
                }
            }
            //if input at start sequence is start_EXIT, end program
            if (userInput == start_EXIT) 
            {
                Console.WriteLine(exitApplication);
            }
        }
    }
}
