using System;
using System.Collections.Generic;

public class ParkingLot
{
    private static int numberOfSlots=30;
    private Vehicle vehicle;
    private BillingService billingService;
    public ParkingLot() { 
        vehicle=new Vehicle();
        billingService=new BillingService();
    }

    HashSet<string> vehicleNumbersSet=new HashSet<string>();
    public int NumberOfSlots {  get { return numberOfSlots; } }

    public bool Park()
    {
        if (numberOfSlots <= 0)
        {
            Console.WriteLine("No parking slot available, visit later");
            return false;
            //Environment.Exit(0);
        }
        else if(vehicleNumbersSet.Contains(vehicle.VehicleNumber))
        {
            Console.WriteLine("Your vehicle is already parked");
            return false;
        }

        vehicleNumbersSet.Add(vehicle.VehicleNumber);
        numberOfSlots--;
        Console.WriteLine("Your vehicle is parked");
        return true;
    }

    public void DriveAway(Car car)
    {
        if(!vehicleNumbersSet.Contains(car.VehicleNumber))
        {
            Console.WriteLine("Your car is not parked here");
            return;
        }
        numberOfSlots++;
        vehicleNumbersSet.Remove(car.VehicleNumber);        
        billingService.GenerateBillInfo(car);

    }

    public void DriveAway(Bike bike)
    {
        if (!vehicleNumbersSet.Contains(bike.VehicleNumber))
        {
            Console.WriteLine("Your car is not parked here");
            return;
        }

        numberOfSlots++;
        billingService.GenerateBillInfo(bike);

    }


}