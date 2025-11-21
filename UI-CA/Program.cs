// See https://aka.ms/new-console-template for more information

using WorkoutManagement.BL;
using WorkoutManagement.DAL;
using WorkoutManagement.UI_CA;

var repository = new InMemoryRepository();
IManager manager = new Manager(repository);
var consoleUi = new ConsoleUi(manager);
consoleUi.Run();