using System.Data.SqlClient;
using SCAIS.SCAISDataSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;

namespace SCAIS
{
    public partial class ManageUsersForm : Form
    {
        public ManageUsersForm()
        {
            AuthenticatedUserContext.RequireRole(UserRole.Administrator);
            admin = AuthenticatedUserContext.CurrentUserId;
            InitializeComponent();
            Round(btnDashboard, 6);
            Round(btnCatalog, 6);
            Round(btnOfferings, 6);
            Round(btnSpecializations, 6);
            Round(btnUsers, 6);
            Round(btnSignOut, 7);
            Round(pnlSearch, 7);
            Round(pnlTable, 9);
            Round(btnAdd, 7);
            Round(btnAssign, 7);
            Round(btnPrevious, 7);
            Round(btnNext, 7);
            Round(pnlDetails, 9);
            Round(pnlName, 7);
            Round(pnlEmail, 7);
            Round(pnlRole, 7);
            Round(pnlStatus, 7);
            Round(pnlId, 7);
            Round(pnlMajor, 7);
            Round(pnlPassword, 7);
            Round(pnlConfirm, 7);
            Round(btnRemove, 7);
            Round(btnSaveDetails, 7);
            Round(btnCancelDetails, 7);
            Round(pnlChoice, 9);
            Round(pnlStudent, 7);
            Round(pnlAdviser, 7);
            Round(btnSaveChoice, 7);
            Round(btnCancelChoice, 7);
            StartPosition=FormStartPosition.CenterScreen;
            lblBreadcrumb.UseMnemonic=btnUsers.UseMnemonic=false;
            pnlContent.Enabled=false;
            cmbRole.Items.AddRange(new object[]{UserRole.Student,UserRole.Adviser});
            cmbStatus.Items.AddRange(new object[]{"Active","Inactive"});
            txtName.MaxLength=160;
            txtEmail.MaxLength=254;
            txtPassword.UseSystemPasswordChar=txtConfirm.UseSystemPasswordChar=true;
            txtPassword.MaxLength=txtConfirm.MaxLength=256;
            if (!AuthenticatedUserContext.IsDesignTime)
                Shown+=delegate { Reload(); };
            txtSearch.TextChanged+=delegate { page=0; Render(); };
            cmbRole.SelectedIndexChanged+=delegate {
                bool student=UserRole.Student.Equals(cmbRole.SelectedItem);
                lblId.Text=student?"Student ID":"Adviser ID";
                lblMajor.Visible=pnlMajor.Visible=student;
            };
            cmbStudent.SelectedIndexChanged+=delegate { Current(); };
            lblSubtitle.Text="Open this page from an authenticated administrator session.";
        }

        private sealed class Account
        {
            internal int Id;
            internal string Name, Email;
            internal bool Active, Student;
            internal int? Major, Adviser;
            internal string Role { get { return (Student ? UserRole.Student : UserRole.Adviser).ToString(); } }
            internal string Display { get { return Name + (Student ? " · BIT-" : " · ") + Id; } }
            public override string ToString() { return Display; }
        }
            private readonly int admin;
        private List<Account> users = new List<Account>();
        private Dictionary<int,string> majors = new Dictionary<int,string>();

        // Each operation gets a fresh, short-lived DataSet. Changes are discarded on rollback.
        private void WithAccounts(Action<SCAISDataSet,UserTableAdapter,StudentTableAdapter,AdviserTableAdapter> work,
                                  int? editingId = null)
        {
            using (var scope = new System.Transactions.TransactionScope(
                System.Transactions.TransactionScopeOption.RequiresNew,
                new System.Transactions.TransactionOptions {
                    IsolationLevel = System.Transactions.IsolationLevel.Serializable,
                    Timeout = TimeSpan.FromSeconds(45) }))
            using (var data = new SCAISDataSet())
            using (var usersTA = new UserTableAdapter())
            using (var studentsTA = new StudentTableAdapter())
            using (var advisersTA = new AdviserTableAdapter())
            using (var specializationsTA = new SpecializationTableAdapter())
            using (var connection = usersTA.Connection)
            {
                if (!new System.Data.SqlClient.SqlConnectionStringBuilder(connection.ConnectionString).Enlist)
                    throw new InvalidOperationException("Enable transaction enlistment on the DataSet connection.");
                studentsTA.Connection = advisersTA.Connection = specializationsTA.Connection = connection;
                connection.Open();
                // Only a subset of the full application DataSet is populated.
                data.EnforceConstraints = false;
                usersTA.FillManagedAccounts(data.User,admin,editingId);
                studentsTA.Fill(data.Student);
                advisersTA.Fill(data.Adviser);
                specializationsTA.Fill(data.Specialization);
                work(data,usersTA,studentsTA,advisersTA);
                scope.Complete();
            }
        }

        private static Account MapAccount(DataRow user,DataRow student)
        {
            return new Account {
                Id=(int)user["UserID"], Name=(string)user["FullName"],
                Email=(string)user["Email"], Active=(bool)user["IsActive"],
                Student=student!=null,
                Adviser=student==null ? null : student["AdviserID"] as int?,
                Major=student==null ? null : student["SpecializationID"] as int?
            };
        }

        private void ReadAccounts()
        {
            WithAccounts((data,u,s,a)=>{
                var studentRows=data.Student.Rows.Cast<DataRow>().ToDictionary(r=>(int)r["StudentID"]);
                users = data.User.Rows.Cast<DataRow>().Select(r=>{
                    DataRow student;
                    studentRows.TryGetValue((int)r["UserID"],out student);
                    return MapAccount(r,student);
                }).OrderBy(x=>x.Name).ThenBy(x=>x.Id).ToList();
                majors = data.Specialization.Rows.Cast<DataRow>().OrderBy(r=>r["Name"].ToString())
                    .ToDictionary(r=>(int)r["SpecializationID"],r=>r["Name"].ToString());
            });
        }

        private static DataRow Find(DataTable table,string key,int id)
        {
            return table.Rows.Cast<DataRow>().SingleOrDefault(r=>(int)r[key]==id);
        }

        private static DataRow CheckOriginal(SCAISDataSet data,Account original)
        {
            DataRow row=Find(data.User,"UserID",original.Id);
            if(row!=null)
            {
                Account current=MapAccount(row,Find(data.Student,"StudentID",original.Id));
                if(current.Name==original.Name && current.Email==original.Email &&
                   current.Active==original.Active && current.Student==original.Student &&
                   current.Major==original.Major && current.Adviser==original.Adviser) return row;
            }
            throw new DBConcurrencyException("Account changed. Refresh the list before trying again.");
        }

        private static void Persist(int count)
        {
            if(count!=1) throw new DBConcurrencyException("The change could not be saved. Refresh and try again.");
        }

        private void SaveAccount(Account item,Account original,string hash)
        {
            WithAccounts((data,u,s,a)=>{
                u.CheckUniqueAccount(item.Id,item.Email,original==null);
                DataRow row = original==null ? data.User.NewRow() : CheckOriginal(data,original);
                if(original==null) row["UserID"]=item.Id;
                row["FullName"]=item.Name;
                row["Email"]=item.Email;
                row["IsActive"]=item.Active;
                if(hash!=null) row["PasswordHash"]=hash;
                if(original==null) data.User.Rows.Add(row);
                if(!item.Student && original!=null && original.Active && !item.Active &&
                    data.Student.Rows.Cast<DataRow>().Any(r=>r["AdviserID"] as int? == item.Id))
                    throw new DBConcurrencyException("Reassign the adviser's students before deactivation.");
                if(row.RowState!=DataRowState.Unchanged) Persist(u.Update(data.User));
                if(item.Student)
                {
                    if(!item.Major.HasValue || Find(data.Specialization,"SpecializationID",item.Major.Value)==null)
                        throw new DBConcurrencyException("Select an existing specialization.");
                    DataRow student = original==null ? data.Student.NewRow() : Find(data.Student,"StudentID",item.Id);
                    if(original==null)
                    {
                        student["StudentID"]=item.Id;
                        student["AdviserID"]=DBNull.Value;
                    }
                    student["SpecializationID"]=item.Major.Value;
                    if(original==null) data.Student.Rows.Add(student);
                    if(student.RowState!=DataRowState.Unchanged) Persist(s.Update(data.Student));
                }
                else if(original==null)
                {
                    DataRow adviser=data.Adviser.NewRow();
                    adviser["AdviserID"]=item.Id;
                    data.Adviser.Rows.Add(adviser);
                    Persist(a.Update(data.Adviser));
                }
            },original==null ? (int?)null : original.Id);
        }

        private void AssignStudent(Account student,int? adviser)
        {
            WithAccounts((data,u,s,a)=>{
                CheckOriginal(data,student);
                if(adviser.HasValue)
                {
                    var user=Find(data.User,"UserID",adviser.Value);
                    if(user==null || !(bool)user["IsActive"] || Find(data.Adviser,"AdviserID",adviser.Value)==null)
                        throw new DBConcurrencyException("Select an active adviser.");
                }
                var row=Find(data.Student,"StudentID",student.Id);
                row["AdviserID"]=(object)adviser??DBNull.Value;
                Persist(s.Update(data.Student));
            });
        }

        private void DeleteAccount(Account item)
        {
            WithAccounts((data,u,s,a)=>{
                DataRow user=CheckOriginal(data,item);
                u.CheckRemoval(item.Id,item.Student);
                if(item.Student)
                {
                    Find(data.Student,"StudentID",item.Id).Delete();
                    Persist(s.Update(data.Student));
                }
                else
                {
                    Find(data.Adviser,"AdviserID",item.Id).Delete();
                    Persist(a.Update(data.Adviser));
                }
                user.Delete();
                Persist(u.Update(data.User));
            },item.Id);
        }


        private Account editing;
        private int page;
        private const int PageSize=8;
        public string Destination {get;private set;}

        public ManageUsersForm(int administratorId) : this()
        {
            AuthenticatedUserContext.RequireUser(UserRole.Administrator, administratorId);
            admin=administratorId;
        }

        private void Reload()
        {
            try
            {
                ReadAccounts();
                pnlContent.Enabled=true;
                ListPage();
            }
            catch(Exception ex)
            {
                pnlContent.Enabled=false;
                Error(ex);
                Close();
            }
        }

        private void Error(Exception ex)
        {
            if(ex is DBConcurrencyException){Warn(ex.Message);return;}
            var sql=ex as System.Data.SqlClient.SqlException;
            string message="Could not access user accounts. Check the database settings and administrator key.";
            if(sql!=null)
            {
                if(sql.Number>=51000 && sql.Number<=51011) message=sql.Message;
                else if(sql.Number==547) message="Database rules prevent this change. Check linked records.";
                else if(sql.Number==2627 || sql.Number==2601) message="That account ID or email already exists.";
                else message+=" SQL error "+sql.Number+".";
            }
            MessageBox.Show(this,message,"Manage Users",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

        private void Switch(Panel panel,string title,string subtitle)
        {
            txtPassword.Clear(); txtConfirm.Clear();
            pnlList.Visible=pnlSearch.Visible=lblSearch.Visible=panel==pnlList;
            pnlAssignment.Visible=panel==pnlAssignment;
            pnlEditor.Visible=panel==pnlEditor;
            panel.BringToFront();
            lblTitle.Text = title;
            Text = "SCAIS | " + title;
            lblBreadcrumb.Text = "Administration  /  " + title;
            lblSubtitle.Text=subtitle;
        }

        private void ListPage()
        {
            Switch(pnlList,"Manage Users","Create and update student and adviser accounts and manage adviser assignments.");
            Render();
        }

        private void Render()
        {
            if(admin<=0) return;
            string query=txtSearch.Text.Trim();
            var matches=users.Where(u=>(u.Display+" "+u.Email+" "+u.Role).IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0).ToList();
            int pages=Math.Max(1,(matches.Count+PageSize-1)/PageSize);
            page=Math.Max(0,Math.Min(page,pages-1));
            lblPage.Text=(page+1)+" / "+pages;
            btnNext.Visible=btnPrevious.Visible=lblPage.Visible=pages>1;
            btnPrevious.Enabled=page>0;
            btnNext.Enabled=page+1<pages;
            var rows=matches.Skip(page*PageSize).Take(PageSize).ToList();
            pnlRows.SuspendLayout();
            try
            {
                while(pnlRows.Controls.Count>0) pnlRows.Controls[0].Dispose();
                int h=btnAdd.Height+lblHeadName.Height/4;
                pnlRows.Height=Math.Max(1,rows.Count)*h-1;
                pnlTable.Height=pnlRows.Bottom+1;
                foreach(var b in new Control[]{btnAdd,btnAssign,btnNext,btnPrevious,lblPage})
                    b.Top=pnlTable.Bottom+14;
                if(rows.Count==0) pnlRows.Controls.Add(new Label {Dock=DockStyle.Fill,
                    TextAlign=ContentAlignment.MiddleCenter,Font=lblSubtitle.Font,ForeColor=lblSubtitle.ForeColor,
                    Text=query==""?"No accounts yet.":"No accounts match your search."});
                for(int i=0;i<rows.Count;i++)
                {
                    Account user=rows[i];
                    var row=new Panel {Top=i*h, Width=pnlRows.Width,Height=h,BackColor=i%2==0?Color.White:Color.FromArgb(248,250,252)};
                    var heads=new[]{lblHeadName,lblHeadRole,lblHeadStatus};
                    string[] values={user.Display,user.Role,user.Active?"Active":"Inactive"};
                    for(int j=0;j<3;j++) row.Controls.Add(new Label {Text=values[j],UseMnemonic=false,Left=heads[j].Left,
                        Width=heads[j].Width,Height=h,TextAlign=ContentAlignment.MiddleLeft,
                        AutoEllipsis=true,ForeColor=lblTitle.ForeColor,Font=j==0?btnAssign.Font:txtSearch.Font});
                    var edit=new Button {Text="Edit account",AccessibleName="Edit "+user.Display,Font=btnAssign.Font,FlatStyle=FlatStyle.Flat,
                        Width=btnAssign.Width*145/164,Height=btnAssign.Height,Left=lblHeadAction.Left+2,Top=(h-btnAssign.Height)/2,
                        BackColor=Color.White,ForeColor=lblTitle.ForeColor,Cursor=Cursors.Hand};
                    edit.FlatAppearance.BorderSize=0;
                    edit.Tag = user;
                    edit.Click += EditAccount_Click;
                    Round(edit,7);
                    row.Controls.Add(edit);
                    pnlRows.Controls.Add(row);
                }
            }
            finally {pnlRows.ResumeLayout(true);}
        }

        private void Edit(Account user)
        {
            editing=user;
            Switch(pnlEditor,"Account Details","Manage student and adviser identities, access, and account status.");
            bool add=user==null;
            txtName.Text=add?"":user.Name;
            txtEmail.Text=add?"":user.Email;
            txtId.Text=add?"":(user.Student?"BIT-":"")+user.Id;
            txtId.ReadOnly=!add;
            cmbRole.Enabled=add;
            cmbRole.Visible=add;
            var fixedRole=pnlRole.Controls["fixedRole"];
            if(fixedRole==null){fixedRole=new Label {Name="fixedRole",Font=txtName.Font,ForeColor=lblTitle.ForeColor,Left=10,Width=pnlRole.Width-20,Height=pnlRole.Height,TextAlign=ContentAlignment.MiddleLeft};pnlRole.Controls.Add(fixedRole);}
            fixedRole.Visible=!add;
            fixedRole.Text=add?"":user.Role;
            cmbRole.SelectedItem=add||user.Student?UserRole.Student:UserRole.Adviser;
            cmbStatus.SelectedIndex=add||user.Active?0:1;
            cmbMajor.DisplayMember="Value";
            cmbMajor.ValueMember="Key";
            cmbMajor.DataSource=majors.ToList();
            cmbMajor.SelectedIndex=-1;
            if(!add && user.Major.HasValue) cmbMajor.SelectedValue=user.Major.Value;
            lblPassword.Text=add?"Password (8 characters minimum)":"New password (leave blank to keep current)";
            btnRemove.Visible=!add;
            txtName.Focus();
        }

        private void Warn(string message) { MessageBox.Show(this,message,"Manage Users"); }
        private bool Confirm(string text)
        {
            return MessageBox.Show(this,text,"Manage Users",MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }

        private async void Save()
        {
            string idText=txtId.Text.Trim();
            if(idText.StartsWith("BIT-",StringComparison.OrdinalIgnoreCase)) idText=idText.Substring(4);
            int id;
            if(!int.TryParse(idText,out id)||id<=0){Warn("Enter a positive numeric ID.");return;}
            var item=new Account {Id=id,Name=txtName.Text.Trim(),Email=txtEmail.Text.Trim(),
                Active=cmbStatus.SelectedIndex==0,Student=UserRole.Student.Equals(cmbRole.SelectedItem)};
            if(item.Name==""){Warn("Enter a display name.");return;}
            try
            {
                if(new System.Net.Mail.MailAddress(item.Email).Address!=item.Email) throw new FormatException();
            }
            catch(Exception ex) when(ex is FormatException || ex is ArgumentException)
            {Warn("Enter a valid email address.");return;}
            if(item.Student)
            {
                if(cmbMajor.SelectedIndex<0){Warn("Select a specialization.");return;}
                item.Major=(int)cmbMajor.SelectedValue;
            }
            string password=txtPassword.Text;
            if(password!=txtConfirm.Text){Warn("Passwords do not match.");return;}
            if((editing==null||password.Length>0)&&(password.Length<8||String.IsNullOrWhiteSpace(password)))
            {Warn("Enter a password of at least 8 characters.");return;}
            Enabled=false;
            try
            {
                string hash=password.Length==0?null:await System.Threading.Tasks.Task.Run(()=>PasswordHasher.Hash(password));
                if(IsDisposed)return;
                SaveAccount(item,editing,hash);
                txtSearch.Clear();
                Reload();
            }
            catch(Exception ex){if(!IsDisposed)Error(ex);}
            finally{if(!IsDisposed)Enabled=true;}
        }

        private void Remove()
        {
            if(editing==null||!Confirm("Permanently remove "+editing.Display+"? This cannot be undone."))return;
            try{DeleteAccount(editing);Reload();}catch(Exception ex){Error(ex);}
        }

        private void Choose()
        {
            Switch(pnlAssignment,"Assign Advisers","Select a student and an active adviser. Existing course plans and reports retain their original adviser.");
            cmbStudent.Items.Clear();
            cmbAdviser.Items.Clear();
            cmbAdviser.Items.Add("Unassigned");
            foreach(var u in users)
                if(u.Student)cmbStudent.Items.Add(u);
                else if(u.Active)cmbAdviser.Items.Add(u);
            cmbStudent.SelectedIndex=cmbStudent.Items.Count==0?-1:0;
            Current();
        }

        private void Current()
        {
            var s=cmbStudent.SelectedItem as Account;
            btnSaveChoice.Enabled=s!=null;
            cmbAdviser.SelectedIndex=-1;
            if(s==null){lblCurrent.Text="No students available.";return;}
            var current=users.FirstOrDefault(x=>x.Id==s.Adviser);
            lblCurrent.Text="Current adviser: "+(current!=null?current.Display:s.Adviser.HasValue?s.Adviser.ToString():"Unassigned");
            if(!s.Adviser.HasValue)cmbAdviser.SelectedIndex=0;
            else if(current!=null && current.Active)cmbAdviser.SelectedItem=current;
        }

        private void Assign()
        {
            var s=cmbStudent.SelectedItem as Account;
            var a=cmbAdviser.SelectedItem as Account;
            if(s==null||cmbAdviser.SelectedIndex<0){Warn("Select a student and adviser.");return;}
            int? next=a==null?(int?)null:a.Id;
            if(next==s.Adviser){Warn("Choose a different adviser.");return;}
            if(!Confirm("Update "+s.Display+" to "+cmbAdviser.SelectedItem+"?"))return;
            try{AssignStudent(s,next);Reload();}catch(Exception ex){Error(ex);}
        }

        private static GraphicsPath Outline(int width, int height, int radius)
        {
            int d = Math.Min(2 * radius, Math.Min(width, height));
            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(width - d, 0, d, d, 270, 90);
            path.AddArc(width - d, height - d, d, d, 0, 90);
            path.AddArc(0, height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Round(Control control, int radius)
        {
            EventHandler resize = delegate
            {
                if (control.Width < 2 || control.Height < 2) return;
                using (var path = Outline(control.Width, control.Height, radius))
                    control.Region = new Region(path);
            };
            control.SizeChanged += resize;
            resize(control, EventArgs.Empty);
            if (control is Button && control.BackColor != Color.White) return;

            control.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (control.Width < 2 || control.Height < 2) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Outline(control.Width - 1, control.Height - 1, radius))
                using (var pen = new Pen(Color.FromArgb(220, 228, 235)))
                    e.Graphics.DrawPath(pen, path);
            };
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Destination = "Dashboard";
            Close();
        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            Destination = "Catalog";
            Close();
        }

        private void btnOfferings_Click(object sender, EventArgs e)
        {
            Destination = "Offerings";
            Close();
        }

        private void btnSpecializations_Click(object sender, EventArgs e)
        {
            Destination = "Specializations";
            Close();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Destination = "SignOut";
            AdviserDashboardForm.ReturnToLogin(Owner);
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void EditAccount_Click(object sender, EventArgs e)
        {
            Edit((Account)((Button)sender).Tag);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            page--; Render();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            page++; Render();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Edit(null);
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            Choose();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if(admin>0) Reload();
        }

        private void btnCancelDetails_Click(object sender, EventArgs e)
        {
            ListPage();
        }

        private void btnCancelChoice_Click(object sender, EventArgs e)
        {
            ListPage();
        }

        private void btnSaveDetails_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void btnSaveChoice_Click(object sender, EventArgs e)
        {
            Assign();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            Remove();
        }

    }
}

// Extra queries on the generated adapter. The XSD and generated code stay unchanged.
namespace SCAIS.SCAISDataSetTableAdapters
{
    public partial class UserTableAdapter
    {
        internal void FillManagedAccounts(SCAISDataSet.UserDataTable table,int admin,int? editingId)
        {
            const string sql=@"
IF NOT EXISTS (SELECT 1 FROM dbo.Administrator a JOIN dbo.[User] u ON u.UserID=a.AdministratorID
               WHERE a.AdministratorID=@admin AND u.IsActive=1)
    THROW 51000,'An active administrator is required.',1;

SELECT u.UserID,u.FullName,u.Email,u.IsActive,
       CASE WHEN u.UserID=@editing THEN u.PasswordHash ELSE '' END AS PasswordHash
FROM dbo.[User] u LEFT JOIN dbo.Student s ON s.StudentID=u.UserID
LEFT JOIN dbo.Adviser a ON a.AdviserID=u.UserID
WHERE ((s.StudentID IS NOT NULL AND a.AdviserID IS NULL) OR
       (s.StudentID IS NULL AND a.AdviserID IS NOT NULL))
AND NOT EXISTS (SELECT 1 FROM dbo.Administrator x WHERE x.AdministratorID=u.UserID);";
            using(var cmd=new SqlCommand(sql,Connection))
            {
                cmd.Parameters.Add("@admin",SqlDbType.Int).Value=admin;
                cmd.Parameters.Add("@editing",SqlDbType.Int).Value=(object)editingId??DBNull.Value;
                using(var reader=cmd.ExecuteReader()) table.Load(reader);
            }
        }

        internal void CheckUniqueAccount(int id,string email,bool create)
        {
            using(var cmd=new SqlCommand(@"
IF EXISTS(SELECT 1 FROM dbo.[User] WITH (UPDLOCK) WHERE LOWER(Email)=LOWER(@email) AND UserID<>@id)
    THROW 51003,'That email is already registered.',1;
IF @create=1 AND EXISTS(SELECT 1 FROM dbo.[User] WITH (UPDLOCK) WHERE UserID=@id)
    THROW 51005,'That ID is already registered.',1;",Connection))
            {
                cmd.Parameters.Add("@email",SqlDbType.VarChar,254).Value=email;
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;
                cmd.Parameters.Add("@create",SqlDbType.Bit).Value=create;
                cmd.ExecuteNonQuery();
            }
        }

        internal void CheckRemoval(int id,bool student)
        {
            using(var cmd=new SqlCommand(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE referenced_object_id IN
    (OBJECT_ID('dbo.[User]'), CASE WHEN @student=1 THEN OBJECT_ID('dbo.Student') ELSE OBJECT_ID('dbo.Adviser') END)
    AND (delete_referential_action<>0 OR is_disabled=1))
    THROW 51010,'Removal blocked by database deletion rules. Set the account to Inactive instead.',1;
IF EXISTS(SELECT 1 FROM dbo.Report WHERE StudentID=@id OR AdviserID=@id)
 OR EXISTS(SELECT 1 FROM dbo.CoursePlan WHERE StudentID=@id OR AdviserID=@id)
 OR EXISTS(SELECT 1 FROM dbo.Enrollment WHERE StudentID=@id)
 OR EXISTS(SELECT 1 FROM dbo.Student WHERE AdviserID=@id)
    THROW 51011,'Account has linked records. Reassign students or set the account to Inactive.',1;
",Connection))
            {
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;
                cmd.Parameters.Add("@student",SqlDbType.Bit).Value=student;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
