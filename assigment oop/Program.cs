using assigment_oop;
using System;
using System.ComponentModel;
class Program
{
    static void Main()
    {
        #region 1
        //a) DeliveryAddress — Struct Copy

        //DeliveryAddress is a struct, which is a value type.

        //When one variable is copied into another variable, a new copy is created.

        //If we modify the copy, the original object will not be affected.

        //b) Customer — Class Copy

        //Customer is a class, which is a reference type.

        //When one variable is copied into another variable, both variables refer to the same object.

        //Therefore, modifying the object through one variable will also affect the other variable.
        #endregion
        #region 2
        //        ) Problems from an Encapsulation perspective

        //There are several problems:

        //        All fields are public, so they can be modified directly from outside the class.
        //There is no validation for Description.
        //There is no validation for Weight.
        //There is no validation for DeliveryFee.
        //Invalid data can easily be assigned to the object.
        //The class has no control over how its internal data is modified.
        //b)

        //We can improve encapsulation by:

        //Making fields private.
        //Using public properties.
        //Adding validation inside property setters.
        //Making properties read - only when necessary.
        //Preventing invalid values from changing the object's state.
        #endregion
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter Shipment {i + 1} Data:");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress address =
                new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );
            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (center.AddShipment(shipment))
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery center is full.");
            }
        }

        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            Shipment shipment = center[i];

            if (shipment != null)
            {
                Console.WriteLine($"\nShipment {i + 1}");
                shipment.PrintShipment();
            }
        }
        Console.Write("\nEnter tracking code to search: ");
        string searchCode = Console.ReadLine();

        Shipment foundShipment = center[searchCode];
        if (foundShipment != null)
        {
            Console.WriteLine("\nShipment found:");
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        Console.WriteLine("\n--- Struct Copy Test ---");

        DeliveryAddress original =
            new DeliveryAddress(
                "Cairo",
                "Tahrir Street",
                15
            );
        DeliveryAddress copy = original;

        copy.Street = "20 Makram Ebeid Street";
        copy.BuildingNumber = 20;

        Console.WriteLine(
            $"Original Address: {original.GetFullAddress()}"
        );

        Console.WriteLine(
            $"Copied Address: {copy.GetFullAddress()}"
        );
    }
}