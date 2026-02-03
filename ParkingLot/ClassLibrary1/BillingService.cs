using System;

public class BillingService
{
    
    private double hourlyRateOfVehicle;
    private string vehicleOwnerName;
    private string vehicleNumberPlate;

    private TimeSpan totalTimeElapsed;
    private double totalBill;
    public double CalculateHourlyRate(Car car)
    {
        switch (car.Type)
        {
            case "sedan": hourlyRateOfVehicle = car.hourlyRate * 2;break;
            case "suv": hourlyRateOfVehicle= car.hourlyRate * 3;break;
            default: hourlyRateOfVehicle=car.hourlyRate;break;
        }

        return hourlyRateOfVehicle;
    }

    public double CalculateHourlyRate(Bike bike)
    {
        hourlyRateOfVehicle = bike.hourlyRate;
        return hourlyRateOfVehicle;
    }

    public void GenerateBillInfo(Vehicle vehicle)
    {
        vehicleOwnerName = vehicle.OwnerName;
        totalTimeElapsed = (vehicle.DateTimeParked - vehicle.DateTimeExit);
        double totalTimeElapsedInHours = totalTimeElapsed.Hours;
        
        totalBill = totalTimeElapsedInHours * hourlyRateOfVehicle;
        vehicleNumberPlate = vehicle.VehicleNumber;
        PrintBill();
    }

    public void PrintBill()
    {
        Console.WriteLine("-----------------HERE IS YOUR BILL-----------------");
        Console.WriteLine();
        Console.WriteLine(" Vehicle Owner Name : {0} ", vehicleOwnerName);
        Console.WriteLine(" Vehicle number : {0}", vehicleNumberPlate);
        Console.WriteLine(" Total time parked : {0}", totalTimeElapsed);
        Console.WriteLine(" Hourly rate for your vehicle : {0}", hourlyRateOfVehicle);
        Console.WriteLine(" Total bill : {0}", totalBill);
        Console.WriteLine();
        Console.WriteLine("----------------THANK YOU VISIT AGAIN---------------");
    }


}