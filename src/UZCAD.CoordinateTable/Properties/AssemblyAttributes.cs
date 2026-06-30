using Autodesk.AutoCAD.Runtime;
using UZCAD.CoordinateTable;
using UZCAD.CoordinateTable.Commands;

// AutoCAD plaginning kirish nuqtasi (yuklanganda Initialize chaqiriladi).
[assembly: ExtensionApplication(typeof(PluginEntry))]

// Buyruq (CommandMethod) atributlari joylashgan klasslar.
[assembly: CommandClass(typeof(CoordinateTableCommands))]
