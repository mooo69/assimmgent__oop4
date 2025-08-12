#region Q1
//b) To define a blueprint for a class
#endregion

#region Q2
//a) private
#endregion

#region Q3
//b) No
#endregion

#region Q4
//b) Yes, interfaces can inherit from multiple interfaces
#endregion

#region Q5
// d) implements
#endregion

#region Q6
//a) Yes
#endregion

#region Q7
//b) No, all members are implicitly public
#endregion

#region Q8
//a) To hide the interface members from outside access
#endregion

#region Q9
// b) No, interfaces cannot have constructors

#endregion

#region Q10
//c) By separating interface names with commas
#endregion

//===================================
using System;

namespace InterfaceAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            IShape circle = new Circle(5);
            IShape rectangle = new Rectangle(4, 6);

            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();
            #endregion

            #region Question 02
            IAuthenticationService authService = new BasicAuthenticationService();

            bool isAuthenticated = authService.AuthenticateUser("admin", "1234");
            Console.WriteLine("Authenticated: " + isAuthenticated);

            bool isAuthorized = authService.AuthorizeUser("admin", "Admin");
            Console.WriteLine("Authorized: " + isAuthorized);
            #endregion

            #region Question 03
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("user@example.com", "Hello via Email!");
            smsService.SendNotification("01012345678", "Hello via SMS!");
            pushService.SendNotification("User123", "Hello via Push Notification!");
            #endregion
        }
    }

    #region Question 01 Classes
    public interface IShape
    {
        double Area { get; }
        void DisplayShapeInfo();
    }

    public interface ICircle : IShape { }
    public interface IRectangle : IShape { }

    public class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area => Math.PI * Radius * Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle with radius {Radius}, Area = {Area:F2}");
        }
    }

    public class Rectangle : IRectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Area => Width * Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle {Width}x{Height}, Area = {Area:F2}");
        }
    }
    #endregion

    #region Question 02 Classes
    public interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }

    public class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "admin";
        private string storedPassword = "1234";
        private string storedRole = "Admin";

        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }
    }
    #endregion

    #region Question 03 Classes
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Sending Email to {recipient}: {message}");
        }
    }

    public class SmsNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Sending SMS to {recipient}: {message}");
        }
    }

    public class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Sending Push Notification to {recipient}: {message}");
        }
    }
    #endregion
}
