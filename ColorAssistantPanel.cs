
using System;
using System.Runtime.InteropServices;
using Eto.Forms;
using Eto.Drawing;
using Rhino;
using Rhino.DocObjects;

using EtoColor = Eto.Drawing.Color;
using DrawingColor = System.Drawing.Color;

namespace ColorAssistant
{
    [Guid("A7B9C2D1-4E6F-48A3-9B52-123456789ABC")]
    public class ColorAssistantPanel : Panel
    {
        // 15种默认颜色
        private readonly EtoColor[] colors =
        {
            Colors.Red,
            Colors.Orange,
            Colors.Yellow,
            Colors.Lime,
            Colors.Green,
            Colors.Cyan,
            Colors.SkyBlue,
            Colors.Blue,
            Colors.Purple,
            Colors.Magenta,
            Colors.HotPink,
            Colors.Brown,
            Colors.Gray,
            Colors.White,
            Colors.Black
        };

        private bool? isHorizontal;

        public ColorAssistantPanel()
        {
            SizeChanged += (sender, e) =>
            {
                UpdateLayout();
            };

            UpdateLayout();
        }

        // 根据面板宽度切换排列方向
        private void UpdateLayout()
        {
            bool horizontal = Width >= 480;

            if (isHorizontal == horizontal)
                return;

            isHorizontal = horizontal;

            var colorRow = new StackLayout
            {
                Orientation = horizontal
                    ? Orientation.Horizontal
                    : Orientation.Vertical,

                Spacing = 3,
                Padding = 5
            };

            // 创建15个颜色按钮
            for (int i = 0; i < colors.Length; i++)
            {
                colorRow.Items.Add(CreateColorButton(i));
            }

            Content = new Scrollable
            {
                Content = colorRow,
                Border = BorderType.None,
                ExpandContentWidth = false,
                ExpandContentHeight = false
            };
        }

        // 创建颜色按钮
        private Button CreateColorButton(int index)
        {
            var button = new Button
            {
                Text = "",
                BackgroundColor = colors[index],
                Width = 22,
                Height = 22,
                MinimumSize = new Size(22, 22)
            };

            // 左键点击：给选中的物体上色
            button.Click += (sender, e) =>
            {
                ApplyColorToSelectedObjects(colors[index]);
            };

            // 右键点击：打开颜色选择器
            button.MouseDown += (sender, e) =>
            {
                if (e.Buttons == MouseButtons.Alternate)
                {
                    var dialog = new ColorDialog
                    {
                        Color = colors[index]
                    };

                    if (dialog.ShowDialog(this) == DialogResult.Ok)
                    {
                        // 更新对应色块的颜色
                        colors[index] = dialog.Color;

                        // 更新按钮显示
                        button.BackgroundColor = colors[index];
                    }
                }
            };

            return button;
        }

        // 将颜色应用到当前选中的物体
        private void ApplyColorToSelectedObjects(EtoColor color)
        {
            RhinoDoc doc = RhinoDoc.ActiveDoc;

            if (doc == null)
                return;

            var selectedObjects =
                doc.Objects.GetSelectedObjects(false, false);

            int successCount = 0;

            // Eto颜色转换为System.Drawing颜色
            DrawingColor objectColor = DrawingColor.FromArgb(
                (int)(color.A * 255),
                (int)(color.R * 255),
                (int)(color.G * 255),
                (int)(color.B * 255)
            );

            foreach (RhinoObject obj in selectedObjects)
            {
                // 复制物体原有属性
                var attributes = obj.Attributes.Duplicate();

                // 设置为物体自身颜色
                attributes.ColorSource =
                    ObjectColorSource.ColorFromObject;

                attributes.ObjectColor = objectColor;

                // 修改物体属性
                bool result = doc.Objects.ModifyAttributes(
                    obj,
                    attributes,
                    true
                );

                if (result)
                {
                    successCount++;
                }
            }

            // 更新视图
            doc.Views.Redraw();

            if (successCount > 0)
            {
                RhinoApp.WriteLine(
                    "Color Assistant：成功修改了 " +
                    successCount + " 个物体的颜色。"
                );
            }
            else
            {
                RhinoApp.WriteLine(
                    "Color Assistant：请先选择 Rhino 中的物体。"
                );
            }
        }
    }
}
