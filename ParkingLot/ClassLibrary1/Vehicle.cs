using System;

public class Vehicle
{
    private static string vehicleNumber;
    private static string ownerName;
    public int hourlyRate;
    private DateTime dateTimeParked;
    private DateTime dateTimeExit;

    public Vehicle()
    {
        this.dateTimeParked = DateTime.Now;
    }
    public virtual string VehicleNumber
    {
        get { return vehicleNumber; }
        set 
        {
            if (value.Length > 10) Console.WriteLine("Invalid Vehicle number");
            else vehicleNumber = value;
        }
    }

    public virtual string OwnerName {  get { return ownerName; } set { ownerName = value; } }

    public DateTime DateTimeParked { get { return dateTimeParked; } }
    public DateTime DateTimeExit { get { return dateTimeExit; } set { dateTimeExit = value; } }
    
}