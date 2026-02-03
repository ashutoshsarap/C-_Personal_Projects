using System;
using System.Collections.Generic;

public class Car : Vehicle
{
    private string type;
    HashSet<string> typesOfCar=new HashSet<string>() { "hatchback", "sedan", "suv"};
    public Car()
    {
        base.hourlyRate = 30;
        
        //VehicleNumber = base.VehicleNumber;
    }
    public string Type { get { return type; } 
        set { if (!typesOfCar.Contains(value)) { 
                Console.WriteLine("Invalid car type");
                Environment.Exit(0);
            } 
            else type = value;  } 
    }

    public override string OwnerName
    {
        set
        {
            base.OwnerName = value;
        }
    }

    public override string VehicleNumber
    {
        set
        {
            base.VehicleNumber = value; 
        }
    }
}