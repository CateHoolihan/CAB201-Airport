using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Xml.Linq;

namespace Brisbane_Airport
{
    /// <summary>
    /// User (parent class)
    /// split into three sub classes
    /// records the current user currently logged into the system
    /// </summary>
    public class User
    {
        public string UserName = "";
        public int UserAge = 0;
        public string UserEmail = "";
        public string UserMobile = "";
        public string UserPassword = "";
        public int userStaffID = 0;
        public int userFrequentFlyerNumber = 0;
        public int userFrequentFlyerPoints = 0;

        /// <summary>
        /// Fight Manager (sub class)
        /// records the current flight manager currently logged into the system
        /// </summary>
        public class FlightManager : User
        {
            /// <summary>
            /// correlates inputted information with class information for a flight manager
            /// </summary>
            /// <param name="Name"></param>
            /// <param name="Age"></param>
            /// <param name="Email"></param>
            /// <param name="Mobile"></param>
            /// <param name="Password"></param>
            /// <param name="StaffID"></param>
            public FlightManager(string Name, int Age, string Email, string Mobile, string Password, int StaffID)
            {
                UserName = Name;
                UserAge = Age;
                UserEmail = Email;
                UserMobile = Mobile;
                UserPassword = Password;
                userStaffID = StaffID;
            }
            
        }
        /// <summary>
        /// Traveller (sub class)
        /// records the current Traveller currently logged into the system
        /// </summary>
        public class Traveller : User
        {
            /// <summary>
            /// correlates inputted information with class information for a traveller
            /// </summary>
            /// <param name="Name"></param>
            /// <param name="Age"></param>
            /// <param name="Email"></param>
            /// <param name="Mobile"></param>
            /// <param name="Password"></param>
            public Traveller(string Name, int Age, string Email, string Mobile, string Password)
            {
                
                UserName = Name;
                UserAge = Age;
                UserEmail = Email;
                UserMobile = Mobile;
                UserPassword = Password;

            }
            

        }
        /// <summary>
        /// Frequent Flyer (sub class)
        /// records the current frequent flyer currently logged into the system
        /// </summary>
        public class FrequentFlyer : User
        {
            /// <summary>
            /// correlates inputted information with class information for a frequent flyer
            /// </summary>
            /// <param name="Name"></param>
            /// <param name="Age"></param>
            /// <param name="Email"></param>
            /// <param name="Mobile"></param>
            /// <param name="Password"></param>
            /// <param name="FrequentFlyerNumber"></param>
            /// <param name="FrequentFlyerPoints"></param>
            public FrequentFlyer(string Name, int Age, string Email, string Mobile, string Password, int FrequentFlyerNumber, int FrequentFlyerPoints)
            {
                UserName = Name;
                UserAge = Age;
                UserEmail = Email;
                UserMobile = Mobile;
                UserPassword = Password;
                userFrequentFlyerNumber = FrequentFlyerNumber;
                userFrequentFlyerPoints = FrequentFlyerPoints;
            }
            
        }
        /// <summary>
        /// methods to return UserName
        /// </summary>
        /// <returns>UserName</returns>
        public string GetName()
        {
            return UserName;
        }
        /// <summary>
        /// methods to return UserAge
        /// </summary>
        /// <returns>UserAge</returns>
        public int GetAge()
        {
            return UserAge;
        }
        /// <summary>
        /// methods to return UserMobile
        /// </summary>
        /// <returns>UserMobile</returns>
        public string GetMobile()
        {
            return UserMobile;
        }
        /// <summary>
        /// methods to return UserEmail
        /// </summary>
        /// <returns>UserEmail</returns>
        public string GetEmail()
        {
            return UserEmail;
        }
        /// <summary>
        /// methods to return UserPassword
        /// </summary>
        /// <returns>UserPassword</returns>
        public string GetPassword()
        {
            return UserPassword;
        }
        /// <summary>
        /// methods to return userFrequentFlyerPoints as a string
        /// </summary>
        /// <returns>string userFrequentFlyerPoints</returns>
        public string GetFrequentFlyerPoints()
        {
            return userFrequentFlyerPoints.ToString("N0");
        }
        /// <summary>
        /// methods to return userFrequentFlyerNumber
        /// </summary>
        /// <returns>userFrequentFlyerNumber</returns>
        public int GetFrequentFlyerNumber()
        {
            return userFrequentFlyerNumber;
        }
        /// <summary>
        /// methods to return userStaffID
        /// </summary>
        /// <returns>userStaffID</returns>
        public int GetStaffID()
        {
            return userStaffID;
        }
    }
}
