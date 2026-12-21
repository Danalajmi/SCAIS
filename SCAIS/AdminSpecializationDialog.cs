using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Collects a track name and description; persistence is handled by the service.</summary>
    internal sealed class AdminSpecializationDialog : Form
    {
        private readonly TextBox nameBox;
        private readonly TextBox descriptionBox;

        internal string TrackName { get { return nameBox.Text; } }
        internal string TrackDescription { get { return descriptionBox.Text; } }

        internal AdminSpecializationDialog(Specialization specialization)
        {
            Text=specialization==null?"Add specialization":"Edit specialization";
            ClientSize=new Size(460,270);
            FormBorderStyle=FormBorderStyle.FixedDialog;
            StartPosition=FormStartPosition.CenterParent;
            MaximizeBox=false;
            MinimizeBox=false;
            AutoScaleMode=AutoScaleMode.Dpi;
            Font=new Font("Segoe UI",10F);
            BackColor=Color.White;
            Label nameLabel=new Label {Text="Specialization name",Location=new Point(20,18),AutoSize=true};
            nameBox=new TextBox {Location=new Point(20,43),Size=new Size(420,28),MaxLength=120};
            Label descriptionLabel=new Label {Text="Description",Location=new Point(20,85),AutoSize=true};
            descriptionBox=new TextBox {Location=new Point(20,110),Size=new Size(420,84),MaxLength=1500,
                Multiline=true,ScrollBars=ScrollBars.Vertical};
            Button save=new Button {Text="Save",Location=new Point(230,211),Size=new Size(100,38),
                BackColor=AdminManagementUi.Teal,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
            Button cancel=new Button {Text="Cancel",Location=new Point(340,211),Size=new Size(100,38),DialogResult=DialogResult.Cancel};
            AdminManagementUi.RoundButton(save,false);
            AcceptButton=save;
            CancelButton=cancel;
            Controls.AddRange(new Control[] {nameLabel,nameBox,descriptionLabel,descriptionBox,save,cancel});
            if (specialization!=null)
            {
                nameBox.Text=specialization.Name;
                descriptionBox.Text=specialization.Description;
            }
        }
    }
}
