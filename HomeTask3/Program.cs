public class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}


public class Calculate
{
    public double CalculateTotalPrice(Order order)
    {
        return order.Quantity * order.Price * 0.9;
    }
}
public class Payment
{
    public void ProcessPayment(Order paymentDetails)
    {
        Console.WriteLine("Payment processed using: " + paymentDetails);

    }
}
public class Email
{
    public void SendConfirmationEmail(Order email)
    {
        Console.WriteLine("Confirmation email sent to: " + email);

    }
}

//#2
//using System.Security.Cryptography.X509Certificates;

//public class Employee

//{

//    public string Name { get; set; }

//    public double BaseSalary { get; set; }

//    public string EmployeeType { get; set; } // "Permanent", "Contract", "Intern"

//}

//public interface Isalary
//{
//    double Calculate(double salary);
//}

//public class SalaryPermanent: Isalary
//{
//    public double Calculate(double salary)
//    {
//        return salary * 1.2;
//    }
//}
//public class ContractSalary: Isalary
//{
//    public double Calculate(double salary)
//    {
//       return salary * 1.1;
//    }
//}
//public class Internsalary
//{
//    public double Calculate(double salary)
//    {
//        return salary * 0.8;
//    }
//}
//public class NotSupported
//{
//    public void NotSupportedException()
//    {
//        Console.WriteLine("Employee type not supported");
//    }
//}
//#3 

//using System.Security.Cryptography.X509Certificates;

//public interface IPrint
//{
//    void Print(string content);
//}

//public interface IScanPrinter
//{
//    void Scan(string content);
//}
//public interface  IFaxPrinter
//{
//    void Fax(string content);
//}
//public class BasicPrinter: IPrint
//{
//    public void Print(string content)
//    {
//        Console.WriteLine("Printing: " + content);
//    }
//}
//public class ScanPrint: IScanPrinter
//{
//    public void Scan(string content)
//    {
//        Console.WriteLine("Printing: " + content);
//    }
//}
//public class FaxPrint : IFaxPrinter
//{
//    public void Fax(string content)
//    {
//        Console.WriteLine("Faxing: " + content);
//    }
//}

//#4 
//public interface IEmailSender
//{
//    void SendEmail(string message);
//}
//public interface ISmsSender
//{
//    void SendSms(string message);
//}
//public class EmailSender : IEmailSender
//{
//    public void SendEmail(string message)
//    {
//        Console.WriteLine(message);
//    }
//}
//public class SmsSender : ISmsSender
//{
//    public void SendSms(string message)
//    {
//        Console.WriteLine(message);
//    }
//}