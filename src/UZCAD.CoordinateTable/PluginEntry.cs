using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

namespace UZCAD.CoordinateTable
{
    /// <summary>
    /// Plugin entry point. AutoCAD calls <see cref="Initialize"/> when the assembly
    /// is loaded (via NETLOAD or auto-load) and <see cref="Terminate"/> on unload.
    /// </summary>
    public sealed class PluginEntry : IExtensionApplication
    {
        public void Initialize()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc != null)
            {
                doc.Editor.WriteMessage(
                    "\nUZCAD Coordinate Table Generator yuklandi." +
                    "\nBuyruqlar: KADTABLE (jadval), KADSETTINGS (sozlamalar).\n");
            }
        }

        public void Terminate()
        {
            // Hech qanday global resurs band qilinmagan.
        }
    }
}
