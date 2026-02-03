using System;

public class Program
{
    public static void Main()
    {
        Vehicle vehicle = new Vehicle();
        Car car = new Car();
        Bike bike = new Bike();
        ParkingLot parkingLot = new ParkingLot();

        //Manually setting Exit time
        vehicle.DateTimeExit = vehicle.DateTimeParked.AddHours(2);


        Console.WriteLine("Enter vehicle number");
        vehicle.VehicleNumber=System.Console.ReadLine();

        Console.WriteLine("Enter Your name");
        vehicle.OwnerName = System.Console.ReadLine();

        Console.WriteLine("Parking a Car or Bike?");
        string vehType=System.Console.ReadLine();
        vehType=vehType.ToLower();

        if(vehType == "car")
        {
            Console.WriteLine("Choose your car type : ");
            Console.WriteLine(" Press 1 for Hatchback \n Press 2 for Sedan \n Press 3 for SUV");
            string carType=System.Console.ReadLine();
            switch (carType)
            {
                case "1": car.Type = "hatchback";break;
                case "2": car.Type = "sedan";break;
                case "3": car.Type = "suv"; break;
                default:break;

            }
        }

        parkingLot.Park();

        if (vehType == "car")
        {
            parkingLot.DriveAway(car);
        }
        else parkingLot.DriveAway(bike);
    }
}