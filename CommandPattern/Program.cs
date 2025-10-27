using CommandPattern.Classes;
using CommandPattern.Classes.Commands;
using CommandPattern.Interfaces;

namespace CommandPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RemoteControl remoteControl = new RemoteControl();

            /* Define and instantiate the following Vendor classes
             * Kitchen Light : Light
             * Livingroom Light : Light
             * Livingroom ceiling fan : CeilingFan
             * Garage door: Garagedoor
             * Stereo : Stereo
             */
            Light kitchenLight = new Light("Kitchen");
            Light livingRoomLight = new Light("Living Room");
            CeilingFan livingroomceiling = new CeilingFan("Livingroom");
            GarageDoor garageDoor = new GarageDoor(new Light("Garage light"));
            Stereo stereo = new Stereo();



            // Define and instantiate an Off and On command for each Vendor class

            /* Set the On and Off commands to the appropriate slot:
             * 
             * 1: Living Room light
             * 2: Kitchen light
             * 3: Livingroom ceiling fan
             * 4: Garage door
             * 5: Stereo
             */

            LightOnCommand lightOnCommandLivingRoom = new LightOnCommand(livingRoomLight);
            LightOffCommand lightOffCommandLivingRoom = new LightOffCommand(livingRoomLight);

            LightOnCommand lightOnCommandKitchen = new LightOnCommand(kitchenLight);
            LightOffCommand lightOffCommandKitchen = new LightOffCommand(kitchenLight);

            CeilingFanLowCommand ceilingFanLow = new CeilingFanLowCommand(livingroomceiling);
            CeilingFanOffCommand ceilingFanOff = new CeilingFanOffCommand(livingroomceiling);

            GarageDoorUpCommand garageDoorUp = new GarageDoorUpCommand(garageDoor);
            GarageDoorDownCommand garageDoorDown = new GarageDoorDownCommand(garageDoor);

            StereoOnWithCdCommand stereoOnWithCd = new StereoOnWithCdCommand(stereo);
            StereoOffCommand stereoOff = new StereoOffCommand(stereo);



            remoteControl.SetCommand(0, lightOnCommandLivingRoom, lightOffCommandLivingRoom);
            remoteControl.SetCommand(1, lightOnCommandKitchen, lightOffCommandKitchen);
            remoteControl.SetCommand(2, ceilingFanLow, ceilingFanOff);
            remoteControl.SetCommand(3, garageDoorUp, garageDoorDown);
            remoteControl.SetCommand(4, stereoOnWithCd, stereoOff);


            remoteControl.OnButtonWasPushed(0);
            remoteControl.OffButtonWasPushed(0);

            remoteControl.OnButtonWasPushed(1);
            remoteControl.OffButtonWasPushed(1);

            remoteControl.OnButtonWasPushed(2);
            remoteControl.OffButtonWasPushed(2);

            remoteControl.OnButtonWasPushed(3);
            remoteControl.OffButtonWasPushed(3);

            remoteControl.OnButtonWasPushed(4);
            remoteControl.OffButtonWasPushed(4);


            remoteControl.UndoButtonWasPushed();
            remoteControl.UndoButtonWasPushed();
            remoteControl.UndoButtonWasPushed();
            remoteControl.UndoButtonWasPushed();
            remoteControl.UndoButtonWasPushed();

            Console.WriteLine(remoteControl);

            // Test the pressing of Buttons here. Don't forget to test the Undo button


        }
    }
}