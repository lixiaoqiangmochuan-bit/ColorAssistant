
using Rhino;
using Rhino.Commands;
using Rhino.UI;

namespace ColorAssistant
{
    public class ColorAssistantCommand : Command
    {
        public override string EnglishName => "ShowColorAssistant";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            Panels.OpenPanel(typeof(ColorAssistantPanel));

            RhinoApp.WriteLine("Color Assistant 面板已打开！");

            return Result.Success;
        }
    }
}
