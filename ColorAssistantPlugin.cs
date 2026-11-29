using System;
using Rhino;
using Rhino.UI;
using Rhino.PlugIns;
namespace ColorAssistant
{
    ///<summary>
    /// <para>Every RhinoCommon .rhp assembly must have one and only one PlugIn-derived
    /// class. DO NOT create instances of this class yourself. It is the
    /// responsibility of Rhino to create an instance of this class.</para>
    /// <para>To complete plug-in information, please also see all PlugInDescription
    /// attributes in AssemblyInfo.cs (you might need to click "Project" ->
    /// "Show All Files" to see it in the "Solution Explorer" window).</para>
    ///</summary>
    public class ColorAssistantPlugin : Rhino.PlugIns.PlugIn
    {
        public ColorAssistantPlugin()
        {
            Instance = this;
        }

        ///<summary>Gets the only instance of the ColorAssistantPlugin plug-in.</summary>
        public static ColorAssistantPlugin Instance { get; private set; }
        protected override LoadReturnCode OnLoad(ref string errorMessage)
        {
            Panels.RegisterPanel(
                this,
                typeof(ColorAssistantPanel),
                "Color Assistant",
                null
            );

            return LoadReturnCode.Success;
        }

        // You can override methods here to change the plug-in behavior on
        // loading and shut down, add options pages to the Rhino _Option command
        // and maintain plug-in wide options in a document.
    }
}