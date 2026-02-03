public class Bike : Vehicle
{

    public Bike()
    {
        base.hourlyRate = 20;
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