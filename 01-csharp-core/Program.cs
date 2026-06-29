using System;

var customerClass = new CustomerClass("George", "Kal");
var customerClassCopy = customerClass;
customerClassCopy.Name = "Changed";

Console.WriteLine(customerClass.Name); // Changed

var customerStruct = new CustomerStruct("George");
var customerStructCopy = customerStruct;
customerStructCopy.Name = "Changed";

Console.WriteLine(customerStruct.Name + customerClass.Surname); // George

var order1 = new OrderRecord(1, 99.50m);
var order2 = new OrderRecord(1, 99.50m);

Console.WriteLine(order1 == order2); // True


   

public class CustomerClass
{
    public CustomerClass(string name, string surname)
    {
        Name = name;
		Surname = surname;
    }

    public string Name { get; set; }
	public string Surname { get; set; }
}

public struct CustomerStruct
{
    public CustomerStruct(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
}

public record OrderRecord(int Id, decimal Total);
