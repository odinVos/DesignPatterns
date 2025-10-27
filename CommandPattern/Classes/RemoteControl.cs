using CommandPattern.Classes.Commands;
using CommandPattern.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Classes
{
    internal class RemoteControl
    {
        Command[] onCommands = new Command[7];
        Command[] offCommands = new Command[7];
        Stack <Command> undoCommands = new Stack <Command>();
        public RemoteControl()
        {
            Command noCommand = new NoCommand();
            for (int i = 0; i < onCommands.Length; i++)
            {
                onCommands[i] = new NoCommand();
                offCommands[i] = new NoCommand();
            }

        }

        // This method must set the On and Off command to the slot provided
        public void SetCommand(int slot, Command onCommand, Command offCommand)
        {
            onCommands[slot] = onCommand;
            offCommands[slot] = offCommand;
        }

        // This method must call the OnCommand.Execute() method of the slot provided
        public void OnButtonWasPushed(int slot)
        {

            int gekozenRij = slot;
            Command gekozenCommand = onCommands[gekozenRij];

            gekozenCommand.Execute();
            undoCommands.Push(gekozenCommand);
        }

        // This method must call the OffCommand.Execute() method of the slot provided
        public void OffButtonWasPushed(int slot)
        {

            int gekozenRij = slot;
            Command gekozenCommand = offCommands[gekozenRij];

            gekozenCommand.Execute();
            undoCommands.Push(gekozenCommand);



        }

        public void UndoButtonWasPushed()
        {
            if (undoCommands.Count == 0)
            {
                Console.WriteLine("Geen vorgaande acties gevonden.");
            }
            else
            {
            Command command = undoCommands.Pop();
            command.Undo();
            }
        }

        // Overwritten ToString() to print out each slot and its corresponding command.
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\n----- Remote Control ----- \n");
            for(int i = 0;i < onCommands.Length;i++)
            {
                sb.Append("[slot " + i + "] "+ onCommands[i] + " \t\t  " + offCommands[i] + "\n");
            }
            return sb.ToString();
        }
    }
}
