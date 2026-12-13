
//a)** Assigning one object variable to another copies the reference value. Both variables then refer to the same object.
//**b)** No. Assignment does not create a new object; it creates another reference to the existing object.
//**c)** Copying an object creates a separate object. Copying its reference creates another variable that points to the same object.

//## Q2.
//**a)** A shallow copy creates a new top- level object and copies each field value as-is.
//**b)** A deep copy creates a new top- level object and also creates independent copies of referenced objects.
//**c)** In a shallow copy, reference-type fields still point to the same nested objects as the original.
//**d)** In a deep copy, nested reference-type objects are copied too, so changes to them do not affect the original.
//**e)** Deep copy is safer when the copied object and the original must be changed independently, such as when editing a shipment's delivery address.

//## Q3.
//**a)** A static field belongs to the class itself and is shared by all instances. An instance field belongs to each individual object.
//**b)** A static method belongs to the class. It can access static members directly, but it cannot directly access instance members because it has no particular object (`this`).
//**c)** A static constructor initializes static data.The runtime runs it automatically once, before the type is first used; it cannot be called manually.
//**d)** A static class can contain only static members and cannot be instantiated.

//## Q4.
//**a)** An extension method adds callable method syntax to an existing type without modifying that type or creating a derived type.
//**b)** Its first parameter must use the `this` keyword to identify the type being extended.
//**c)** It must be declared in a non-nested, non-generic static class, and the method itself must be static.
//**d)**No.An extension method cannot access private members of the type it extends; it can use only accessible members.

//## Q5.
//**a)** A partial class is one class declaration split across multiple source files. The compiler combines the parts into one type.
//**b)** Splitting a class can keep responsibilities organized, make large types easier to maintain, and let multiple developers work on separate parts.
//**c)** A partial method is a method declared in one part of a partial type and optionally implemented in another part of the same type.
//**d)** For the modern `private void` partial - method form used here, the declaration must have an implementation. Older optional partial methods without implementations are removed by the compiler, including their calls.

using System;
using Assignment_4;

DeliveryUtilities.PrintSeparator();
DeliveryUtilities.PrintSystemTitle();
DeliveryUtilities.PrintSeparator();

var address1 = new DeliveryAddress("Cairo");
var address2 = new DeliveryAddress("Giza");

Console.WriteLine("Creating Shipments...");
var shipment1 = new Shipment("SH001", "Standard", 3, address1, "In Transit");
var shipment2 = new Shipment("SH002", "Express", 2, new DeliveryAddress("Alexandria"), "Out For Delivery");
var shipment3 = new Shipment("SH003", "International", 8, new DeliveryAddress("London"), "Delivered");
Console.WriteLine("Standard Shipment Created");
Console.WriteLine("Express Shipment Created");
Console.WriteLine("International Shipment Created");
Console.WriteLine();
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Object Copying");
DeliveryUtilities.PrintSeparator();
var assignedShipment = shipment1;
Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, assignedShipment)}");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Shallow Copy");
DeliveryUtilities.PrintSeparator();
var shallowCopy = shipment1.ShallowCopy();
Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
Console.WriteLine($"Copied Shipment Address   : {shallowCopy.DeliveryAddress.City}");
Console.WriteLine("Changing copied shipment address...");
shallowCopy.DeliveryAddress.City = "Giza";
Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
Console.WriteLine($"Copied Shipment Address   : {shallowCopy.DeliveryAddress.City}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.DeliveryAddress, shallowCopy.DeliveryAddress)}");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Deep Copy");
DeliveryUtilities.PrintSeparator();
// Start both objects at Cairo for a clear independent-copy demonstration.
shipment1.DeliveryAddress.City = "Cairo";
var deepCopy = shipment1.DeepCopy();
Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
Console.WriteLine($"Copied Shipment Address   : {deepCopy.DeliveryAddress.City}");
Console.WriteLine("Changing copied shipment address...");
deepCopy.DeliveryAddress.City = "Giza";
Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
Console.WriteLine($"Copied Shipment Address   : {deepCopy.DeliveryAddress.City}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.DeliveryAddress, deepCopy.DeliveryAddress)}");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Extension Methods");
DeliveryUtilities.PrintSeparator();
Console.WriteLine(shipment1.GetSummary());
Console.WriteLine(shipment2.GetSummary());
Console.WriteLine(shipment3.GetSummary());
Console.WriteLine($"{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");
Console.WriteLine($"{shipment3.TrackingCode} Is Delivered : {shipment3.IsDelivered()}");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Tracking Status");
DeliveryUtilities.PrintSeparator();
shipment2.UpdateTrackingStatus("Out For Delivery");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Static Utilities");
DeliveryUtilities.PrintSeparator();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Delivery Center");
DeliveryUtilities.PrintSeparator();
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

Console.WriteLine();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Partial Method");
DeliveryUtilities.PrintSeparator();
shipment3.UpdateTrackingStatus("Delivered");
Console.WriteLine();
Console.WriteLine("Assignment Completed");
DeliveryUtilities.PrintSeparator();

